using PokerLibrary.LinkedListForControlQuPlayer;
using PokerLibrary.Data;
namespace PokerLibrary;

public class BettingRound
{
    public decimal CurrentBet { get; set; } = 0;
    private List<Player> _playersInRound
        => DbManager.GetPlayerFromDb(_table.Id, out string error);
    private readonly Table _table;
    private readonly PlayersLinkedList _playersLinkedList;
    BettingRound(Table table, PlayersLinkedList playersLinkedList)
    {
        _table = table;
        _playersLinkedList = playersLinkedList;
    }
    private decimal GetCurrentBet()
    {
        decimal maxBet = 0;
        Node? temp = _playersLinkedList.Head;
        for (int i = 0; i < _playersInRound.Count; i++)
        {
            if (Equals(_playersInRound[i], _playersLinkedList?.Current?.Value))
            {
                if (_playersInRound[i].amount > maxBet)
                    maxBet = _playersInRound[i].currentBet;
            }
        }
        return maxBet;
    }
}

