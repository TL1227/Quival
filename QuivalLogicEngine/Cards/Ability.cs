using QuivalLogicEngine.Cards.Effects;

namespace QuivalLogicEngine.Cards;

public enum Conditional
{
    None,
    Round1,
    Round2,
    Round3,
    Round4,
    Round5,
    PlayerCreatureDiedThisTurn,
    OpponentCreatureDiedThisTurn,
    AnyCreatureDiedThisTurn
}

//NOTE: if we want to have an ability trigger multiple times for "Each" conditional met then we need to create a seperate ability.
public enum ConditionalType
{
    And,
    Or,
}

public class Ability
{
    public int Id { get; set; }

    public Target Target { get; set; } = new SelfTarget();

    public Effect Effect { get; set; }
    public Value Value { get; set; } = new Fixed();
    public List<Conditional> Conditionals { get; set; } = new();
    public ConditionalType ConditionalType { get; set; }

    public Effect? BonusEffect { get; set; }
    public Value? BonusValue { get; set; }
    public List<Conditional> BonusConditionals { get; set; } = new();
    public ConditionalType BonusConditionalType { get; set; }

    //TODO: this function should probably live in another file
    public string GetConditionalText()
    {
        string conditionalText = "";

        foreach (var conditional in Conditionals)
        {
            string text = "";

            switch (conditional)
            {
                case Conditional.Round1:
                    text = "it's round 1";
                    break;
                case Conditional.Round2:
                    text = "it's round 2";
                    break;
                case Conditional.Round3:
                    text = "it's round 3";
                    break;
                case Conditional.Round4:
                    text = "it's round 4";
                    break;
                case Conditional.Round5:
                    text = "it's round 5";
                    break;
                case Conditional.PlayerCreatureDiedThisTurn:
                    text = "a player creature died this turn";
                    break;
                case Conditional.OpponentCreatureDiedThisTurn:
                    text = "an opponent's creature died this turn";
                    break;
                case Conditional.AnyCreatureDiedThisTurn:
                    text = "a creature died this turn";
                    break;
                case Conditional.None:
                    break;
            }

            conditionalText += $"{text} _";
        }

        switch (ConditionalType)
        {
            case ConditionalType.And:
                conditionalText = conditionalText.Replace("_", "and ");
                break;
            case ConditionalType.Or:
                conditionalText = conditionalText.Replace("_", "or ");
                break;
        }

        //TODO: There is a more elegant way of doing all of this I'm sure
        conditionalText += "+";
        conditionalText = conditionalText.Replace(" and +", "").Replace(" or +", ""); 

        if (conditionalText != "+")
            conditionalText = $"if {conditionalText},";
        else
            conditionalText = "";

        return conditionalText;
    }
}


