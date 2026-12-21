using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using WindBot.Game.AI;
using YGOSharp.OCGWrapper;

namespace WindBot.Game
{
    // One worker owns this recorder. Serialize immediately so later ClientCard mutations cannot rewrite history.
    internal sealed class DuelLogger : JavaScriptConverter
    {
        private readonly Duel duel;
        private readonly Dictionary<string, string> cardNames = new Dictionary<string, string>();
        private readonly Dictionary<string, int> counts = new Dictionary<string, int>();
        private readonly JavaScriptSerializer json = new JavaScriptSerializer { MaxJsonLength = 8 * 1024 * 1024 };
        private readonly Dictionary<ClientCard, int> refs = new Dictionary<ClientCard, int>();
        private readonly Dictionary<ClientCard, int> knownIds = new Dictionary<ClientCard, int>();
        private readonly DuelLogWriter state;
        private const int ChunkSize = 4096;
        private readonly char[] lineChars = new char[ChunkSize + 2];
        private readonly byte[] lineBytes = new byte[Encoding.UTF8.GetMaxByteCount(ChunkSize + 2)];
        private readonly Encoder encoder = Encoding.UTF8.GetEncoder();
        private readonly Dictionary<CardExecutor, int> rules = new Dictionary<CardExecutor, int>();
        private readonly string id = Guid.NewGuid().ToString("N");
        private readonly DateTime start = DateTime.UtcNow;
        private readonly MemoryStream compressed = new MemoryStream();
        private readonly Stream output;
        private readonly DebugLogSaveMode saveMode = Config.DebugLogSave;
        private FileStream tempFile;
        private string path, previous;
        private int seq, nextCard, snapshot, lastResponse, lastRequest, errors;
        private bool closed;
        private bool hasWarning;
        private bool awaitingPhase;
        internal int RequestId, Rule, ChainId;
        internal string Result, Source;
        internal int CandidateIndex = -1;
        private readonly List<RuleCheck> checks = new List<RuleCheck>();
        private readonly List<RequestCandidate> candidates = new List<RequestCandidate>();
        internal readonly Dictionary<string, Queue<int>> Pending = new Dictionary<string, Queue<int>>();
        internal bool HasChecks => checks.Count != 0;

        private struct RuleCheck
        {
            internal ClientCard Card;
            internal int Desc, AiIndex, Rule;
            internal bool Result, Unconditional;
            internal string Blocked;
        }

        private struct RequestCandidate
        {
            internal bool AlreadySelected;
            internal string Group;
            internal int Index, AiIndex;
            internal ClientCard Card;
            internal object Raw;
        }

        internal DuelLogger(Duel duel)
        {
            this.duel = duel;
            state = new DuelLogWriter(json, CardRef);
            json.RegisterConverters(new[] { this });
            output = saveMode == DebugLogSaveMode.None ? Stream.Null : new GZipStream(compressed, CompressionLevel.Fastest, true);
        }

        private int Remember(int cardId)
        {
            if (cardId != 0)
            {
                string key = cardId.ToString();
                if (!cardNames.ContainsKey(key))
                {
                    string name = NamedCard.Get(cardId)?.Name;
                    if (!string.IsNullOrEmpty(name)) cardNames.Add(key, name);
                }
            }
            return cardId;
        }

        internal string Label(int cardId)
        {
            return cardId == 0 ? "?" : "{card:" + Remember(cardId) + "}";
        }

        internal void Start(GameClient game, Deck deck, Room room, int rule, Executor executor)
        {
            foreach (var entry in executor.Executors)
                rules[entry] = rules.Count + 1;
            Event("duel_start", new {
                duelId = id, utc = start.ToString("o"), instanceId = game.InstanceId,
                version = typeof(GameClient).Assembly.GetName().Version.ToString(), bot = game.Username,
                players = room.Names, room.Position, executor = game.ExecutorName, rule, duel.IsFirst,
                main = deck.Cards.Select(c => Remember(c.Id)), extra = deck.ExtraCards.Select(c => Remember(c.Id)),
                side = deck.SideCards.Select(c => Remember(c.Id)),
                rules = rules.Select(r => new { rule = r.Value, action = r.Key.Type.ToString(), r.Key.CardId, method = r.Key.Func?.Method.Name, registration = r.Key.Registration })
            }, "Start " + string.Join(" vs ", room.Names.Where(n => !string.IsNullOrEmpty(n))));
            Snapshot();
        }

        public override IEnumerable<Type> SupportedTypes { get { return new[] { typeof(ClientCard) }; } }

        public override object Deserialize(IDictionary<string, object> data, Type type, JavaScriptSerializer serializer)
        {
            throw new NotSupportedException();
        }

        public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
        {
            var c = (ClientCard)obj;
            var data = new Dictionary<string, object> {
                { "player", c.Controller }, { "zone", c.Location.ToString() }, { "slot", c.Sequence }, { "pos", c.Position }
            };
            int key = CardRef(c);
            if (key != 0)
            {
                data["cardRef"] = key;
                data["id"] = c.Id;
            }
            return data;
        }

        private int CardRef(ClientCard c)
        {
            if (c.Id == 0)
            {
                refs.Remove(c);
                knownIds.Remove(c);
                return 0;
            }
            int key;
            if (!refs.TryGetValue(c, out key) || knownIds[c] != c.Id)
            {
                refs[c] = key = ++nextCard;
                knownIds[c] = Remember(c.Id);
            }
            return key;
        }

        internal void Forget(IEnumerable<ClientCard> cards)
        {
            foreach (var card in cards)
                if (card != null)
                {
                    refs.Remove(card);
                    knownIds.Remove(card);
                }
        }

        // Write the fixed snapshot schema directly, preserving card traversal order for shared event references.
        internal void Snapshot()
        {
            if (closed) return;
            try
            {
                state.AppendNumber("{\"Turn\":", duel.Turn);
                state.AppendNumber(",\"player\":", duel.Turn == 0 ? -1 : duel.Player);
                string phase = duel.Turn == 0 ? "Start" : awaitingPhase ? "TurnStart" : duel.Phase.ToString();
                state.AppendString(",\"phase\":", phase);
                state.AppendNumber(",\"SolvingChainIndex\":", duel.SolvingChainIndex);
                state.AppendNumbers(",\"NegatedChainIndexList\":", duel.NegatedChainIndexList);
                state.Append(",\"chain\":[");
                for (int i = 0; i < duel.CurrentChainInfo.Count; i++)
                {
                    if (i > 0) state.Append(',');
                    var c = duel.CurrentChainInfo[i];
                    state.AppendNumber("{\"ActivatePlayer\":", c.ActivatePlayer);
                    state.AppendNumber(",\"ActivateId\":", c.ActivateId);
                    state.AppendNumber(",\"ActivateDescription\":", c.ActivateDescription);
                    state.AppendNumber(",\"ActivateLocation\":", (int)c.ActivateLocation);
                    state.AppendNumber(",\"ActivateSequence\":", c.ActivateSequence);
                    state.AppendCards(",\"Targets\":", c.Targets);
                    state.AppendNumbers(",\"Announces\":", c.Announces);
                    state.Append('}');
                }
                state.Append(']');
                state.AppendCards(",\"ChainTargets\":", duel.ChainTargets);
                state.AppendCards(",\"SummoningCards\":", duel.SummoningCards);
                state.AppendCards(",\"LastSummonedCards\":", duel.LastSummonedCards);
                state.Append(",\"fields\":[");
                for (int i = 0; i < duel.Fields.Length; i++)
                {
                    if (i > 0) state.Append(',');
                    var f = duel.Fields[i];
                    state.AppendNumber("{\"lp\":", f.LifePoints);
                    state.AppendNumber(",\"deck\":", f.Deck.Count);
                    state.AppendBoolean(",\"DeckTrackingActive\":", f.DeckTrackingActive);
                    state.AppendCards(",\"hand\":", f.Hand);
                    state.AppendNumber(",\"extraCount\":", f.ExtraDeck.Count);
                    state.AppendCards(",\"extra\":", f.ExtraDeck, true);
                    state.AppendCards(",\"grave\":", f.Graveyard);
                    state.AppendCards(",\"removed\":", f.Banished);
                    state.Append(",\"BattlingMonster\":");
                    state.AppendCard(f.BattlingMonster);
                    state.AppendBoolean(",\"UnderAttack\":", f.UnderAttack);
                    state.AppendNumbers(",\"HintDescriptions\":", f.HintDescriptions);
                    state.Append(",\"field\":[");
                    bool first = true;
                    state.AppendZone(f.MonsterZone, ref first);
                    state.AppendZone(f.SpellZone, ref first);
                    state.Append("]}");
                }
                state.Append("]}");
                string value = state.Finish();
                if (previous == value) return;
                previous = value;
                snapshot = seq + 1;
                Write("snapshot", value, null);
            }
            catch (Exception ex) { Fail(ex); }
        }

        internal void Candidate(string group, int index, ClientCard card, object raw)
        {
            int n;
            counts.TryGetValue(group, out n);
            if (card != null) counts[group] = n + 1;
            candidates.Add(new RequestCandidate { Group = group, Index = index, AiIndex = n, Card = card, Raw = raw });
        }

        internal void AlreadySelected(object record)
        {
            candidates.Add(new RequestCandidate { AlreadySelected = true, Raw = record });
        }

        internal void Trace(string message)
        {
            Event("executor_trace", message);
        }

        internal void Request(string kind, object data, string source = null)
        {
            Snapshot();
            checks.Clear();
            Source = source;
            RequestId = seq + 1;
            try
            {
                if (closed) return;
                state.AppendString("{\"kind\":", kind);
                state.AppendNumber(",\"snapshotId\":", snapshot);
                state.Append(",\"candidates\":[");
                for (int i = 0; i < candidates.Count; i++)
                {
                    if (i > 0) state.Append(',');
                    var item = candidates[i];
                    if (item.AlreadySelected)
                    {
                        state.AppendRecord(item.Raw);
                        continue;
                    }
                    state.AppendString("{\"group\":", item.Group);
                    state.AppendNumber(",\"index\":", item.Index);
                    if (item.Card == null)
                        state.Append(",\"aiIndex\":null");
                    else
                        state.AppendNumber(",\"aiIndex\":", item.AiIndex);
                    state.Append(",\"card\":");
                    state.AppendCard(item.Card);
                    state.Append(",\"raw\":");
                    state.AppendRecord(item.Raw);
                    state.Append(item.Card == null ? ",\"skipped\":\"missing_card\"}" : ",\"skipped\":null}");
                }
                state.Append("],\"input\":");
                state.AppendRecord(data);
                state.AppendNumber(",\"chainIndex\":", duel.SolvingChainIndex > 0 ? duel.SolvingChainIndex : duel.CurrentChain.Count);
                state.Append('}');
                Write("request", state.Finish(), null);
            }
            catch (Exception ex) { Fail(ex); }
            finally
            {
                candidates.Clear();
                counts.Clear();
            }
        }

        internal int Number(CardExecutor exec)
        {
            int number;
            return rules.TryGetValue(exec, out number) ? number : 0;
        }

        internal void Check(ClientCard card, int desc, int aiIndex, int rule, bool result = false, bool unconditional = false, string blocked = null)
        {
            checks.Add(new RuleCheck { Card = card, Desc = desc, AiIndex = aiIndex, Rule = rule,
                Result = result, Unconditional = unconditional, Blocked = blocked });
        }

        internal void Decision(object value)
        {
            if (closed) return;
            try
            {
                state.Append("{\"value\":");
                if (value is int[])
                    state.AppendNumbers("", (int[])value);
                else
                    state.AppendRecord(value);
                state.AppendString(",\"source\":", Source ?? (HasChecks ? "no_executor_accepted" : "framework"));
                state.Append(",\"checks\":[");
                for (int i = 0; i < checks.Count; i++)
                {
                    if (i > 0) state.Append(',');
                    var check = checks[i];
                    state.Append("{\"card\":");
                    state.AppendCard(check.Card);
                    state.AppendNumber(",\"desc\":", check.Desc);
                    state.AppendNumber(",\"aiIndex\":", check.AiIndex);
                    state.AppendNumber(",\"rule\":", check.Rule);
                    if (check.Blocked != null)
                        state.AppendString(",\"blocked\":", check.Blocked);
                    else
                    {
                        state.AppendBoolean(",\"result\":", check.Result);
                        state.AppendBoolean(",\"unconditional\":", check.Unconditional);
                    }
                    state.Append('}');
                }
                state.Append("]}");
                Write("decision", state.Finish(), null);
            }
            catch (Exception ex) { Fail(ex); }
        }

        internal void Response(object value, string status)
        {
            lastRequest = RequestId;
            lastResponse = seq + 1;
            Event("response", new { value, status });
            RequestId = Rule = 0;
        }

        internal void AbortRequest()
        {
            candidates.Clear();
            counts.Clear();
            checks.Clear();
            Rule = RequestId = 0;
            CandidateIndex = -1;
        }

        internal void Retry()
        {
            Event("error", new { code = "RETRY", responseSeq = lastResponse, relatedRequestId = lastRequest, basis = "last_response" });
        }

        internal int Register(object preference)
        {
            int selectionId = seq + 1;
            Event("preselection", new { selectionId, stage = "create", preference });
            return selectionId;
        }

        internal void Queue(string kind, object value, bool append = false)
        {
            Queue<int> ids;
            if (!Pending.TryGetValue(kind, out ids))
                Pending[kind] = ids = new Queue<int>();
            int old = !append && ids.Count > 0 ? ids.Dequeue() : 0;
            int selectionId = seq + 1;
            ids.Enqueue(selectionId);
            Event("preselection", new { kind, selectionId, value, replaced = old, stage = "create" });
        }

        internal void Consume(string kind, string stage = "use", string reason = null)
        {
            Queue<int> ids;
            if (Pending.TryGetValue(kind, out ids) && ids.Count > 0)
            {
                Event("preselection", new { kind, stage, selectionId = ids.Dequeue(), reason });
                if (ids.Count == 0) Pending.Remove(kind);
            }
        }

        internal void Event(string type, object data, string summary = null)
        {
            if (closed) return;
            if (type == "turn") awaitingPhase = true;
            if (type == "phase") awaitingPhase = false;
            if (type == "error" || type == "warning") Snapshot();
            try { if (!closed) Write(type, json.Serialize(data), summary); }
            catch (Exception ex) { Fail(ex); }
        }

        private void Write(string type, string data, string summary)
        {
            if (type == "error") errors++;
            if (type == "warning") hasWarning = true;
            state.AppendNumber("{\"seq\":", ++seq);
            state.Append(",\"type\":\"");
            state.Append(type);
            state.Append('"');
            if (type == "snapshot") state.AppendNumber(",\"snapshotId\":", snapshot);
            if (RequestId != 0) state.AppendNumber(",\"requestId\":", RequestId);
            if (Rule != 0) state.AppendNumber(",\"rule\":", Rule);
            if (CandidateIndex >= 0) state.AppendNumber(",\"aiIndex\":", CandidateIndex);
            if (ChainId != 0)
            {
                state.AppendNumber(",\"chainId\":", ChainId);
                state.AppendNumber(",\"solving\":", duel.SolvingChainIndex);
            }
            if (summary != null) state.AppendString(",\"summary\":", summary);
            state.Append(",\"data\":");

            // Copy the payload directly into each chunk. Reserve two characters for the JSONL terminator.
            int headerOffset = 0, dataOffset = 0;
            bool last;
            do
            {
                int count = Math.Min(ChunkSize, state.Length - headerOffset);
                if (count > 0) state.CopyTo(headerOffset, lineChars, count);
                headerOffset += count;
                int take = Math.Min(ChunkSize - count, data.Length - dataOffset);
                data.CopyTo(dataOffset, lineChars, count, take);
                dataOffset += take;
                count += take;
                last = headerOffset == state.Length && dataOffset == data.Length;
                if (last)
                {
                    lineChars[count++] = '}';
                    lineChars[count++] = '\n';
                }
                // A UTF-16 surrogate pair can straddle chunks, so flush only at the end of the line.
                int bytes = encoder.GetBytes(lineChars, 0, count, lineBytes, 0, last);
                output.Write(lineBytes, 0, bytes);
                if (compressed.Length >= 2 * 1024 * 1024)
                    WriteCompressedBuffer();
            } while (!last);
            state.Clear();
            if (Config.DebugPrintToConsole && summary != null)
            {
                if (type != "duel_start" && summary.Contains("{card:"))
                    summary = Regex.Replace(summary, @"\{card:([0-9]+)\}", match =>
                    {
                        string key = match.Groups[1].Value;
                        string name;
                        return cardNames.TryGetValue(key, out name) ? name : key;
                    });
                Logger.WriteLine("[" + id.Substring(0, 8) + " #" + seq + "] " + summary.Replace('\n', ' ').Replace('\r', ' '));
            }
        }

        private void WriteCompressedBuffer()
        {
            if (tempFile == null)
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Config.DebugLogDirectory, start.ToString("yyyyMMdd"));
                Directory.CreateDirectory(dir);
                path = Path.Combine(dir, start.ToString("yyyyMMddTHHmmssZ") + "-" + id + ".jsonl.gz");
                tempFile = new FileStream(path + ".tmp", FileMode.CreateNew, FileAccess.Write);
            }
            // Drain only the bytes already emitted, keeping one gzip stream across all chunks.
            compressed.WriteTo(tempFile);
            compressed.SetLength(0);
        }

        internal void Finish(string reason)
        {
            if (closed) return;
            if (RequestId != 0)
            {
                Event("error", new { code = "UNFINISHED_REQUEST" });
                AbortRequest();
            }
            Snapshot();
            bool complete = Result != null && Result != "Unknown" && errors == 0;
            Event("duel_end", new { reason, result = Result ?? "Unknown", duel.Turn, errors, cardNames, complete });
            if (closed) return;
            closed = true;
            try
            {
                output.Dispose();
                bool save = saveMode == DebugLogSaveMode.All
                    || (saveMode == DebugLogSaveMode.Error && !complete)
                    || (saveMode == DebugLogSaveMode.Warning && (!complete || hasWarning));
                if (!save)
                {
                    if (tempFile != null)
                    {
                        tempFile.Dispose();
                        File.Delete(path + ".tmp");
                    }
                    return;
                }
                WriteCompressedBuffer();
                tempFile.Dispose();
                File.Move(path + ".tmp", path);
                if (Config.DebugPrintToConsole) Logger.WriteLine("Log saved: " + path);
            }
            catch (Exception ex) { Fail(ex); }
        }

        private void Fail(Exception ex)
        {
            closed = true;
            try { output.Dispose(); }
            catch (Exception) { }
            try { tempFile?.Dispose(); }
            catch (Exception) { }
            Logger.WriteErrorLine("LOG_WRITE_FAILED " + id, ex);
        }
    }
}
