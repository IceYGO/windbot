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
