using System.Text.Json.Serialization;

namespace QuivalLogicEngine.Cards;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "passiveability")]
[JsonDerivedType(typeof(Modify), 0)]
[JsonDerivedType(typeof(Denial), 1)]
public abstract class PassiveAbility
{
    public List<Conditional> Conditionals { get; set; } = new();
    public ConditionalType ConditionalType { get; set; }
    public Target Target { get; set; }
}

public enum ModifyType
{
    Mana, //controller
    Attack, //creatures
    Cost, // a new pool type probably?
}

public class Modify : PassiveAbility
{
    public ModifyType ModifyType { get; set; }
    public Value Value { get; set; }
}

public enum DenialType
{
    Attacking, //creatures
    Blocking,  //creatures
    Healing    //damagables
}

public class Denial : PassiveAbility
{
    public DenialType DenialType { get; set; }
}
