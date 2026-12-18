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
        private readonly Dictionary<CardExecutor, int> rules = new Dictionary<CardExecutor, int>();
        private readonly string id = Guid.NewGuid().ToString("N");
        private readonly DateTime start = DateTime.UtcNow;
        private Stream output = new MemoryStream();
        private string path, previous;
        private int seq, nextCard, snapshot, lastResponse, lastRequest, errors;
        private bool closed;
        private bool awaitingPhase;
        internal int RequestId, Rule, ChainId;
        internal string Result, Source;
        internal int CandidateIndex = -1;
        internal readonly List<object> Checks = new List<object>();
        internal readonly List<object> Candidates = new List<object>();
        internal readonly Dictionary<string, Queue<int>> Pending = new Dictionary<string, Queue<int>>();

        internal DuelLogger(Duel duel)
        {
            this.duel = duel;
            json.RegisterConverters(new[] { this });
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
            if (c.Id != 0)
            {
                int key;
                if (!refs.TryGetValue(c, out key) || knownIds[c] != c.Id)
                {
                    refs[c] = key = ++nextCard;
                    knownIds[c] = Remember(c.Id);
                }
                data["cardRef"] = key;
                data["id"] = c.Id;
            }
            else
            {
                refs.Remove(c);
                knownIds.Remove(c);
            }
            return data;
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

        internal void Snapshot()
        {
            if (closed) return;
            try
            {
                var state = new {
                    duel.Turn, player = duel.Turn == 0 ? -1 : duel.Player, phase = duel.Turn == 0 ? "Start" : awaitingPhase ? "TurnStart" : duel.Phase.ToString(), duel.SolvingChainIndex, duel.NegatedChainIndexList,
                    chain = duel.CurrentChainInfo.Select(c => new { c.ActivatePlayer, c.ActivateId, c.ActivateDescription,
                        c.ActivateLocation, c.ActivateSequence, c.Targets, c.Announces }),
                    duel.ChainTargets, duel.SummoningCards, duel.LastSummonedCards,
                    fields = duel.Fields.Select(f => new {
                        lp = f.LifePoints, deck = f.Deck.Count, f.DeckTrackingActive, hand = f.Hand, extraCount = f.ExtraDeck.Count,
                        extra = f.ExtraDeck.Where(c => c.Id != 0), grave = f.Graveyard, removed = f.Banished,
                        f.BattlingMonster, f.UnderAttack, f.HintDescriptions,
                        field = f.MonsterZone.Concat(f.SpellZone).Where(c => c != null).Select(c => new {
                            card = c, stats = c.Id == 0 ? null : new { c.Attack, c.Defense, c.Level, c.Rank, c.Race,
                                c.Attribute, c.Type, c.Disabled, c.LinkCount, c.Attacked, c.IsSpecialSummoned },
                            c.Overlays, c.EquipTarget, c.TargetCards, c.OwnTargets
                        })
                    })
                };
                string value = json.Serialize(state);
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
            Candidates.Add(new { group, index, aiIndex = card == null ? (int?)null : n, card, raw,
                skipped = card == null ? "missing_card" : null });
        }

        internal void Trace(string message)
        {
            Event(message.StartsWith("STEP") || message.StartsWith("SelectCard") ? "deck_trace" : "reason", message);
        }

        internal void Request(string kind, object data, string source = null)
        {
            Snapshot();
            Checks.Clear();
            Source = source;
            RequestId = seq + 1;
            Event("request", new { kind, snapshotId = snapshot, candidates = Candidates, input = data,
                chainIndex = duel.SolvingChainIndex > 0 ? duel.SolvingChainIndex : duel.CurrentChain.Count });
            Candidates.Clear();
            counts.Clear();
        }

        internal int Number(CardExecutor exec)
        {
            int number;
            return rules.TryGetValue(exec, out number) ? number : 0;
        }

        internal void Decision(object value)
        {
            Event("decision", new { value, source = Source ?? (Checks.Count > 0 ? "no_executor_accepted" : "framework"), checks = Checks });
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
            Candidates.Clear();
            counts.Clear();
            Checks.Clear();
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
            string line = "{\"seq\":" + (++seq) + ",\"type\":\"" + type + "\"" +
                (type == "snapshot" ? ",\"snapshotId\":" + snapshot : "") +
                (RequestId == 0 ? "" : ",\"requestId\":" + RequestId) +
                (Rule == 0 ? "" : ",\"rule\":" + Rule) +
                (CandidateIndex < 0 ? "" : ",\"aiIndex\":" + CandidateIndex) +
                (ChainId == 0 ? "" : ",\"chainId\":" + ChainId + ",\"solving\":" + duel.SolvingChainIndex) +
                (summary == null ? "" : ",\"summary\":" + json.Serialize(summary)) +
                ",\"data\":" + data + "}\n";
            byte[] bytes = Encoding.UTF8.GetBytes(line);
            if (path == null && output.Length + bytes.Length > 2 * 1024 * 1024)
                Compress();
            output.Write(bytes, 0, bytes.Length);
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

        private void Compress()
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Config.DebugLogDirectory, start.ToString("yyyyMMdd"));
            Directory.CreateDirectory(dir);
            path = Path.Combine(dir, start.ToString("yyyyMMddTHHmmssZ") + "-" + id + ".jsonl.gz");
            using (Stream buffer = output)
            {
                output = new GZipStream(new FileStream(path + ".tmp", FileMode.CreateNew, FileAccess.Write), CompressionLevel.Fastest);
                buffer.Position = 0;
                buffer.CopyTo(output);
            }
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
            Event("duel_end", new { reason, result = Result ?? "Unknown", duel.Turn, errors, cardNames,
                complete = Result != null && Result != "Unknown" && errors == 0 });
            if (closed) return;
            closed = true;
            try
            {
                if (path == null) Compress();
                output.Dispose();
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
            Logger.WriteErrorLine("LOG_WRITE_FAILED " + id, ex);
        }
    }
}
