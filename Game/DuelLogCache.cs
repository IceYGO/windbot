using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;

namespace WindBot.Game
{
    // Owns only the compressed bytes or a closed spill file once the recorder hands it off.
    internal sealed class DuelLogData : IDisposable
    {
        internal static int SpillThreshold => Config.DebugLogSpillThresholdMiB * 1024 * 1024;
        private static string Root => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Config.DebugLogDirectory);
        private readonly DateTime start;
        private readonly string id;
        private string temporary;
        private FileStream spill;
        internal MemoryStream Buffer { get; private set; } = new MemoryStream();
        internal long Size { get; private set; }

        internal DuelLogData(DateTime start, string id)
        {
            this.start = start;
            this.id = id;
        }

        private FileStream CreateTemporary()
        {
            Directory.CreateDirectory(Root);
            string path = Path.Combine(Root, "windbot-" + Guid.NewGuid().ToString("N") + ".tmp");
            var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            temporary = path;
            return stream;
        }

        internal void Drain()
        {
            // Keep the gzip stream open across chunks.
            if (spill == null) spill = CreateTemporary();
            Buffer.WriteTo(spill);
            Buffer.SetLength(0);
        }

        internal void Seal()
        {
            if (spill == null && Buffer.Length < SpillThreshold)
            {
                Size = Buffer.Length;
                return;
            }
            Drain();
            Size = spill.Length;
            var file = spill;
            spill = null;
            file.Dispose();
            Buffer.Dispose();
            Buffer = null;
        }

        internal bool Save()
        {
            string path;
            try
            {
                string dir = Path.Combine(Root, start.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
                Directory.CreateDirectory(dir);
                path = Path.Combine(dir, start.ToString("yyyyMMddTHHmmssZ", CultureInfo.InvariantCulture) + "-" + id + ".jsonl.gz");
                if (temporary == null)
                {
                    try
                    {
                        using (var file = CreateTemporary())
                            Buffer.WriteTo(file);
                    }
                    catch
                    {
                        // The partial file cannot be retried. Keep the original memory buffer.
                        DeleteTemporary(temporary);
                        temporary = null;
                        throw;
                    }
                    Buffer.Dispose();
                    Buffer = null;
                }
                File.Move(temporary, path);
                temporary = null;
            }
            catch (Exception ex)
            {
                Logger.WriteErrorLine("LOG_SAVE_FAILED " + id, ex);
                return false;
            }
            if (Config.DebugPrintToConsole) Logger.WriteLine("Log saved: " + path);
            return true;
        }

        public void Dispose()
        {
            Buffer?.Dispose();
            Buffer = null;
            try { spill?.Dispose(); }
            catch (Exception ex) { Logger.WriteErrorLine("LOG_CLOSE_FAILED " + id, ex); }
            DeleteTemporary(temporary);
            temporary = null;
        }

        private static void DeleteTemporary(string path)
        {
            if (path == null) return;
            try { File.Delete(path); }
            catch (Exception ex) { Logger.WriteErrorLine("LOG_CLEANUP_FAILED " + path, ex); }
        }
    }

    internal static class DuelLogCache
    {
        private static long MaxBytes => Config.DebugLogCacheMaxMiB * 1024L * 1024;
        private static readonly Dictionary<string, Entry> Entries = new Dictionary<string, Entry>();
        private static readonly LinkedList<Entry> Finished = new LinkedList<Entry>();
        private static long bytes;
        private static Timer timer;
        private static bool stopping;

        internal enum SaveResult { Saved, AlreadySaved, Busy, Missing, GenerationFailed, SaveFailed }
        internal enum State { Pending, Ready, Saving, Saved, Failed }

        internal sealed class Entry
        {
            internal readonly string Id;
            internal State Status = State.Pending;
            internal bool Cancelled;
            internal DateTime Expires;
            internal LinkedListNode<Entry> Node;
            internal DuelLogData Data;

            internal Entry(string id) { Id = id; }

            internal void CancelStart()
            {
                lock (Entries)
                {
                    if (Status == State.Pending) Entries.Remove(Id);
                }
            }

            // The worker's finally may run after release and even after the same ID was registered again.
            internal void FailIfPending()
            {
                Complete(null, false);
            }

            internal void Complete(DuelLogData data, bool saved)
            {
                bool oversized = data != null && data.Size > MaxBytes;
                if (oversized) Logger.WriteErrorLine("LOG_CACHE_TOO_LARGE " + Id, null);
                var discard = new List<DuelLogData>();
                lock (Entries)
                {
                    if (Status != State.Pending) return;
                    Status = saved ? State.Saved : State.Failed;
                    if (Cancelled || stopping)
                        Entries.Remove(Id);
                    else
                    {
                        if (data != null && !oversized)
                        {
                            Status = State.Ready;
                            Data = data;
                            bytes += data.Size;
                            data = null;
                        }
                        Expires = DateTime.UtcNow.AddSeconds(Config.DebugLogCacheLifetimeSeconds);
                        Node = Finished.AddLast(this);
                        Trim(discard);
                    }
                }
                data?.Dispose();
                foreach (var item in discard) item.Dispose();
            }
        }

        internal static void Start()
        {
            int interval = Config.DebugLogCacheCleanupIntervalSeconds * 1000;
            timer = new Timer(_ => Cleanup(false), null, interval, interval);
            AppDomain.CurrentDomain.ProcessExit += (sender, args) =>
            {
                timer.Dispose();
                Cleanup(true);
            };
        }

        private static void Cleanup(bool shutdown)
        {
            var discard = new List<DuelLogData>();
            lock (Entries)
            {
                if (shutdown) stopping = true;
                Trim(discard);
            }
            foreach (var item in discard) item.Dispose();
        }

        // All index mutations run under Entries. Close streams and delete files after leaving the lock.
        private static DuelLogData Remove(Entry entry)
        {
            Entries.Remove(entry.Id);
            Finished.Remove(entry.Node);
            var data = entry.Data;
            entry.Data = null;
            bytes -= data?.Size ?? 0;
            return data;
        }

        private static void Trim(List<DuelLogData> discard)
        {
            DateTime now = DateTime.UtcNow;
            var node = Finished.First;
            while (node != null)
            {
                var entry = node.Value;
                if (!stopping && entry.Expires > now && Finished.Count <= Config.DebugLogCacheMaxCount && bytes <= MaxBytes) break;
                node = node.Next;
                if (entry.Status == State.Saving) continue;
                var data = Remove(entry);
                if (data != null) discard.Add(data);
            }
        }

        internal static Entry Register(string id)
        {
            DuelLogData discard = null;
            Entry entry;
            lock (Entries)
            {
                if (Entries.TryGetValue(id, out entry))
                {
                    if (entry.Status == State.Pending || entry.Status == State.Saving || entry.Expires > DateTime.UtcNow)
                        return null;
                    discard = Remove(entry);
                }
                entry = new Entry(id);
                Entries.Add(id, entry);
            }
            discard?.Dispose();
            return entry;
        }

        internal static bool Release(string id)
        {
            DuelLogData discard;
            lock (Entries)
            {
                Entry entry;
                if (!Entries.TryGetValue(id, out entry)) return true;
                if (entry.Status == State.Saving) return false;
                if (entry.Status == State.Pending)
                {
                    entry.Cancelled = true;
                    return true;
                }
                discard = Remove(entry);
            }
            discard?.Dispose();
            return true;
        }

        internal static SaveResult Save(string id)
        {
            Entry entry;
            DuelLogData data;
            bool expired;
            lock (Entries)
            {
                if (!Entries.TryGetValue(id, out entry) || entry.Cancelled) return SaveResult.Missing;
                if (entry.Status == State.Pending || entry.Status == State.Saving) return SaveResult.Busy;
                expired = entry.Expires <= DateTime.UtcNow;
                if (expired)
                    data = Remove(entry);
                else if (entry.Status == State.Saved) return SaveResult.AlreadySaved;
                else if (entry.Status == State.Failed) return SaveResult.GenerationFailed;
                else
                {
                    entry.Status = State.Saving;
                    data = entry.Data;
                }
            }
            if (expired)
            {
                data?.Dispose();
                return SaveResult.Missing;
            }

            bool saved = false;
            try
            {
                saved = data.Save();
                return saved ? SaveResult.Saved : SaveResult.SaveFailed;
            }
            finally
            {
                lock (Entries)
                {
                    entry.Status = saved ? State.Saved : State.Ready;
                    if (saved)
                    {
                        bytes -= data.Size;
                        entry.Data = null;
                    }
                    else if (stopping)
                        Remove(entry);
                    else
                        data = null;
                }
                data?.Dispose();
            }
        }
    }
}
