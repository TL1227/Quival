namespace QuivalLogicEngine.Cards;

public abstract class PassiveAbility
{
    public List<Conditional> Conditionals { get; set; } = new();
    public ConditionalType ConditionalType { get; set; }
}

public enum ModifyType
{
    Health,
    Mana,
    Attack,
    Cost,
}

public class Modify : PassiveAbility
{
    public ModifyType ModifyType { get; set; }
    public Value Value { get; set; }
    public Target Target { get; set; }
}

public enum DenialType
{
    Attacking,
    Blocking,
    Healing
}

public class Denial : PassiveAbility
{
    public DenialType DenialType { get; set; }
    public Target Target { get; set; }
}
