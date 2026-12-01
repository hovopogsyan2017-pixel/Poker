using PokerLibrary.Enums;
using PokerLibrary.LinkedListForControlQuPlayer;
namespace PokerLibrary;

public class PokerGame
{
    private readonly Dealer _dealer = new Dealer();
    public PlayersLinkedList Players { get; set; }
    public HandStage stage { get; private set; }
        = HandStage.Waiting;
    public decimal Pot { get; private set; }
    public BettingRound BettingRound { get; private set; } 
        = new BettingRound();

    public PokerGame(PlayersLinkedList players)
    {
        Players = players;
    }

    public bool PlayersValidation(out string? errorMessage)
    {
        errorMessage = string.Empty;
        try
        {
            if (Players.Count <= 1)
                throw new Exception("Players count must be more than 1");

            for (int i = 0; i < Players?.Count; i++)
            {
                if (Players?.Current?.Value.balance == 0)
                {
                    throw new Exception(nameof(Players.Current.Value.balance)
                        + "Player balance cannot be null");
                    if (Players.Count == 2)
                        throw new Exception("Player balance cannot be null," +
                            " and players count is 2, so the game cannot continue");
                    else
                    {
                        Players.Remove(Players.Current.Value);
                    }

                    Players.MoveNext();
                }
            }
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            return false;
        }
        return true;
    }

    public void StartHand()
    {
        if (PlayersValidation(out string? errorMessage) == false)
        {
            while (Players.Count <= 1)
                stage = HandStage.Waiting;
        }
            _dealer.Shaffle();
            _dealer.CradsForPlayer(Players);
            stage = HandStage.PreFlop;




        


    }






}

