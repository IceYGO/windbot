using System;
using System.Collections.Generic;
using System.IO;
using YGOSharp.OCGWrapper;

namespace WindBot.Game
{
    public class Deck
    {
        public IList<NamedCard> Cards { get; private set; }
        public IList<NamedCard> ExtraCards { get; private set; }
        public IList<NamedCard> SideCards { get; private set; }

        public Deck()
        {
            Cards = new List<NamedCard>();
            ExtraCards = new List<NamedCard>();
            SideCards = new List<NamedCard>();
        }

        private void AddNewCard(int cardId, bool sideDeck)
        {
            NamedCard newCard = NamedCard.Get(cardId);
            if (newCard == null)
                return;

            if (!sideDeck)
                AddCard(newCard);
            else
                SideCards.Add(newCard);
        }

        private void AddCard(NamedCard card)
        {
            if (card.IsExtraCard())
                ExtraCards.Add(card);
            else
                Cards.Add(card);
        }

        public static Deck LoadFromCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return null;

            byte[] payload;
            try
            {
                payload = Convert.FromBase64String(code);
            }
            catch (FormatException)
            {
                return null;
            }

            // The two-byte packet length also covers the UpdateDeck opcode.
            if (payload.Length < 8 || payload.Length + 1 > ushort.MaxValue)
                return null;

            using (var reader = new BinaryReader(new MemoryStream(payload)))
            {
                int mainAndExtra = reader.ReadInt32();
                int side = reader.ReadInt32();
                if (mainAndExtra < 0 || side < 0 || 8L + 4L * (mainAndExtra + (long)side) != payload.Length)
                    return null;

                var deck = new Deck();
                for (int i = 0; i < mainAndExtra + side; ++i)
                    deck.AddNewCard(reader.ReadInt32(), i >= mainAndExtra);
                return deck;
            }
        }

        public static Deck Load(string name, bool allowPath = false)
        {
            try
            {
                using (var reader = new StreamReader(Program.ReadFile("Decks", name, "ydk", allowPath)))
                {
                    Deck deck = new Deck();
                    bool side = false;
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        line = line.Trim();
                        if (line.StartsWith("#"))
                            continue;
                        if (line.Equals("!side"))
                        {
                            side = true;
                            continue;
                        }

                        int id;
                        if (int.TryParse(line, out id))
                            deck.AddNewCard(id, side);
                    }
                    return deck;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
