using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Web.Script.Serialization;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game
{
    internal sealed class DuelLogWriter
    {
        private StringBuilder buffer = new StringBuilder(4096);
        private readonly char[] digits = new char[11];
        private readonly Dictionary<CardLocation, string> zones = new Dictionary<CardLocation, string>();
        private readonly Dictionary<Type, PropertyInfo[]> properties = new Dictionary<Type, PropertyInfo[]>();
        private readonly JavaScriptSerializer json;
        private readonly Func<ClientCard, int> cardRef;

        internal DuelLogWriter(JavaScriptSerializer json, Func<ClientCard, int> cardRef)
        {
            this.json = json;
            this.cardRef = cardRef;
        }

        internal void Append(string text)
        {
            buffer.Append(text);
        }

        internal void Append(char value)
        {
            buffer.Append(value);
        }

        internal int Length => buffer.Length;

        internal void CopyTo(int offset, char[] destination, int count)
        {
            buffer.CopyTo(offset, destination, 0, count);
        }

        internal void Clear()
        {
            if (buffer.Capacity > 64 * 1024)
                buffer = new StringBuilder(4096);
            else
                buffer.Clear();
        }

        internal string Finish()
        {
            if (buffer.Length > json.MaxJsonLength)
                throw new InvalidOperationException("Log data exceeds the JSON length limit.");
            string value = buffer.ToString();
            Clear();
            return value;
        }

        internal void AppendBoolean(string prefix, bool value)
        {
            buffer.Append(prefix).Append(value ? "true" : "false");
        }

        internal void AppendString(string prefix, string value)
        {
            buffer.Append(prefix);
            json.Serialize(value, buffer);
        }

        // Request inputs and raw packet fields are flat anonymous objects with message-specific properties.
        internal void AppendRecord(object record)
        {
            Type type = record.GetType();
            PropertyInfo[] fields;
            if (!properties.TryGetValue(type, out fields))
                properties[type] = fields = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
            buffer.Append('{');
            for (int i = 0; i < fields.Length; i++)
            {
                if (i > 0) buffer.Append(',');
                var field = fields[i];
                buffer.Append('"').Append(field.Name).Append("\":");
                object value = field.GetValue(record);
                if (value == null) buffer.Append("null");
                else if (value is int) AppendNumber("", (int)value);
                else if (value is CardLocation) AppendNumber("", (int)(CardLocation)value);
                else if (value is uint) buffer.Append(((uint)value).ToString(CultureInfo.InvariantCulture));
                else if (value is bool) AppendBoolean("", (bool)value);
                else if (value is ClientCard) AppendCard((ClientCard)value);
                else if (value is IList<ClientCard>) AppendCards("", (IList<ClientCard>)value);
                else if (value is IList<int>) AppendNumbers("", (IList<int>)value);
                else json.Serialize(value, buffer);
            }
            buffer.Append('}');
        }

        internal void AppendNumber(string prefix, int value)
        {
            buffer.Append(prefix);
            if (value >= 0 && value <= 9)
            {
                buffer.Append((char)('0' + value));
                return;
            }

            // StringBuilder.Append(int) on .NET Framework allocates a temporary string.
            uint magnitude = value < 0 ? (uint)-(long)value : (uint)value;
            int start = digits.Length;
            do
            {
                digits[--start] = (char)('0' + magnitude % 10);
                magnitude /= 10;
            } while (magnitude != 0);
            if (value < 0) digits[--start] = '-';
            buffer.Append(digits, start, digits.Length - start);
        }

        internal void AppendNumbers(string prefix, IEnumerable<int> values)
        {
            buffer.Append(prefix).Append('[');
            string separator = "";
            foreach (int value in values)
            {
                AppendNumber(separator, value);
                separator = ",";
            }
            buffer.Append(']');
        }

        internal void AppendCard(ClientCard c)
        {
            if (c == null)
            {
                buffer.Append("null");
                return;
            }
            string zone;
            if (!zones.TryGetValue(c.Location, out zone))
                zones[c.Location] = zone = json.Serialize(c.Location.ToString());
            AppendNumber("{\"player\":", c.Controller);
            buffer.Append(",\"zone\":").Append(zone);
            AppendNumber(",\"slot\":", c.Sequence);
            AppendNumber(",\"pos\":", c.Position);
            int key = cardRef(c);
            if (key != 0)
            {
                AppendNumber(",\"cardRef\":", key);
                AppendNumber(",\"id\":", c.RawId);
            }
            buffer.Append('}');
        }

        internal void AppendCards(string prefix, IList<ClientCard> cards, bool knownOnly = false)
        {
            buffer.Append(prefix).Append('[');
            bool first = true;
            for (int i = 0; i < cards.Count; i++)
            {
                var card = cards[i];
                if (knownOnly && card.RawId == 0) continue;
                if (!first) buffer.Append(',');
                AppendCard(card);
                first = false;
            }
            buffer.Append(']');
        }

        internal void AppendZone(ClientCard[] cards, ref bool first)
        {
            foreach (var c in cards)
            {
                if (c == null) continue;
                if (!first) buffer.Append(',');
                first = false;
                buffer.Append("{\"card\":");
                AppendCard(c);
                buffer.Append(",\"stats\":");
                if (c.RawId == 0)
                    buffer.Append("null");
                else
                {
                    AppendNumber("{\"Attack\":", c.Attack);
                    AppendNumber(",\"Defense\":", c.Defense);
                    AppendNumber(",\"Level\":", c.Level);
                    AppendNumber(",\"Rank\":", c.Rank);
                    AppendNumber(",\"Race\":", c.Race);
                    AppendNumber(",\"Attribute\":", c.Attribute);
                    AppendNumber(",\"Type\":", c.Type);
                    AppendNumber(",\"Disabled\":", c.Disabled);
                    AppendNumber(",\"LinkCount\":", c.LinkCount);
                    AppendBoolean(",\"Attacked\":", c.Attacked);
                    AppendBoolean(",\"IsSpecialSummoned\":", c.IsSpecialSummoned);
                    buffer.Append('}');
                }
                AppendNumbers(",\"Overlays\":", c.RawOverlays);
                buffer.Append(",\"EquipTarget\":");
                AppendCard(c.EquipTarget);
                AppendCards(",\"TargetCards\":", c.TargetCards);
                AppendCards(",\"OwnTargets\":", c.OwnTargets);
                buffer.Append('}');
            }
        }
    }
}
