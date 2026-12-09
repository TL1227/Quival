namespace QuivalLogicEngine.Cards;

public enum ModifyType
{
    Health,
    Mana,
    Attack,
    Cost,
}

public enum DenialType
{
    Attacking,
    Blocking,
    Healing
}

public enum PassiveAbilityType
{
    Modify,
    Denial
}

public class PassiveAbility
{
    public PassiveAbilityType Type { get; set; }
    public Target Target { get; set; }
    public Value Value { get; set; }

    public ModifyType? Property { get; set; }
    public DenialType? DenialType { get; set; }

    public List<Conditional> Conditionals { get; set; } = new();
    public ConditionalType ConditionalType { get; set; }
}
