using System.Collections.Generic;
using System.Linq;
using YGOSharp.OCGWrapper.Enums;

namespace WindBot.Game.AI
{
    public class CardSelector
    {
        internal int SelectionId;
        private int SourceRequest;
        private DuelLogger Log;
        private bool Material;

        internal void Track(DuelLogger log, int position, bool material, int replaced = 0)
        {
            if (log == null) return;
            Log = log;
            SourceRequest = log.RequestId;
            Material = material;
            SelectionId = log.Register(new { position, material, replaced, kind = _type.ToString(),
                card = _card, cards = _cards, id = _id, ids = _ids, location = _location });
        }

        private enum SelectType
        {
            Card,
            Cards,
            Id,
            Ids,
            Location
        }

        private SelectType _type;
        private ClientCard _card;
        private IList<ClientCard> _cards;
        private int _id;
        private IList<int> _ids;
        private CardLocation _location;

        public CardSelector(ClientCard card)
        {
            _type = SelectType.Card;
            _card = card;
        }

        public CardSelector(IList<ClientCard> cards)
        {
            _type = SelectType.Cards;
            _cards = cards;
        }

        public CardSelector(int cardId)
        {
            _type = SelectType.Id;
            _id = cardId;
        }

        public CardSelector(IList<int> ids)
        {
            _type = SelectType.Ids;
            _ids = ids;
        }

        public CardSelector(CardLocation location)
        {
            _type = SelectType.Location;
            _location = location;
        }

        public IList<ClientCard> Select(IList<ClientCard> cards, int min, int max, int hint)
        {
            IList<ClientCard> result = new List<ClientCard>();

            switch (_type)
            {
                case SelectType.Card:
                    if (cards.Contains(_card))
                        result.Add(_card);
                    break;
                case SelectType.Cards:
                    foreach (ClientCard card in _cards)
                        if (cards.Contains(card) && !result.Contains(card))
                            result.Add(card);
                    break;
                case SelectType.Id:
                    foreach (ClientCard card in cards)
                        if (card.IsCode(_id))
                            result.Add(card);
                    break;
                case SelectType.Ids:
                    foreach (int id in _ids)
                        foreach (ClientCard card in cards)
                            if (card.IsCode(id) && !result.Contains(card))
                                result.Add(card);
                    break;
                case SelectType.Location:
                    foreach (ClientCard card in cards)
                        if (card.Location == _location)
                            result.Add(card);
                    break;
            }

            int matched = result.Count;
            Log?.Event("preselection", new { selectionId = SelectionId, stage = "match", result, min, max, retained = Material,
                relatedRequestId = SourceRequest, basis = "selectionId" });
            if (matched == 0 && min > 0)
                Log?.Event("warning", new { code = "PRESELECT_MISS", selectionId = SelectionId }, "Preselection missed");
            if (result.Count < min)
            {
                foreach (ClientCard card in GameAI.OrderFallbackCards(cards, hint))
                {
                    if (!result.Contains(card))
                        result.Add(card);
                    if (result.Count >= min)
                        break;
                }
            }

            Log?.Event("selection", new { selectionId = SelectionId, filled = result.Skip(matched), truncated = result.Skip(max),
                code = matched < result.Count ? "AUTO_FILL" : null });
            while (result.Count > max)
                result.RemoveAt(result.Count - 1);

            return result;
        }
    }
}
