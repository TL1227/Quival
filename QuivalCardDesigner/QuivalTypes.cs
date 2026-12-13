using QuivalLogicEngine.Cards.Effects;
using QuivalLogicEngine.Cards;
using System.Diagnostics;

namespace QuivalCardDesigner;

public static class QuivalTypes
{
    public static List<Type> Effects {  get; set; }
    public static List<Type> Targets {  get; set; }
    public static List<Type> Values {  get; set; }
    public static List<Type> Triggers {  get; set; }
    public static List<Type> PassiveAbilities {  get; set; }
    public static List<string> PassiveAbilitiesNames { get; set; } = new();

    static QuivalTypes()
    {
        Effects = GetDerrived<Effect>();
        Targets = GetDerrived<Target>();
        Values = GetDerrived<Value>();
        Triggers = GetDerrived<Trigger>();

        PassiveAbilities = GetDerrived<PassiveAbility>();
        PassiveAbilitiesNames = PassiveAbilities.Select(x => x.Name).ToList();
    }

    public static List<Type> GetDerrived<T>()
    {
        Type baseType = typeof(T);
        var types = AppDomain.CurrentDomain
            .GetAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => baseType.IsAssignableFrom(type) &&
                type != baseType &&
                !type.IsAbstract)
            .ToList();

        return types;
    }
}
