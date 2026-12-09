using QuivalCardDesigner.Controls;
using QuivalLogicEngine.Cards;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

using Trigger = QuivalLogicEngine.Cards.Trigger;
using Key = QuivalLogicEngine.CardDescription.CardDescriptionKeys;

namespace QuivalCardDesigner.Views;

public partial class CardDesignView : UserControl
{
    private CardDefinitionViewModel CurrentCardDefinitionViewModel { get; set; }

    public static EventHandler CardChanged;

    public CardDesignView()
    {
        InitializeComponent();

        CardTypeComboBox.ItemsSource = Enum.GetValues<CardType>();
        CardTypeComboBox.SelectionChanged += CardTypeComboBox_SelectionChanged;

        AddTriggerButton.Click += AddTriggerButton_Click;

        TriggerTypeComboBox.DisplayMemberPath = "Name";
        PopulateTriggerTypeComboBox();

        HealthComboBox.ItemsSource = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        AttackComboBox.ItemsSource = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        CostComboBox.ItemsSource = new[]   { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        PassiveAbilityTypeComboBox.ItemsSource = Enum.GetValues<PassiveAbilityType>();
        AddPassiveAbilityButton.Click += AddPassiveAbilityButton_Click;

        TriggerControl.ChangesMade += TriggerChangesMade;
        PassiveAbilityControl.ChangesMade += TriggerChangesMade;

        GenerateDescriptionButton.Click += GenerateDescriptionButton_Click;
    }


    private void TriggerChangesMade(object? sender, EventArgs e)
    {
        GenerateCardDescription();
        CardChanged.Invoke(this, e);
    }

    public CardDesignView(string json) : this()
    {
        var cardDef = JsonSerializer.Deserialize<CardDefinition>(json);
        if (cardDef != null)
        {
            LoadCard(cardDef);
        }
    }

    public CardDesignView(CardDefinition cardDefinition) : this()
    {
        LoadCard(cardDefinition);
    }

    public void PopulateTriggerTypeComboBox(CardType cardType = CardType.Creature)
    {
        var baseType = typeof(Trigger);
        var types = AppDomain.CurrentDomain
            .GetAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => baseType.IsAssignableFrom(type) &&
                type != baseType &&
                !type.IsAbstract)
            .ToList();

        List<Trigger> triggerTypes = new();

        if (cardType == CardType.Creature)
        {
            foreach (var type in types)
            {
                var triggerType = (Trigger)Activator.CreateInstance(type)!;
                triggerTypes.Add(triggerType);
            }
        }
        else if (cardType == CardType.Spell)
        {
            triggerTypes.Add(new CastTrigger());
        }

        TriggerTypeComboBox.ItemsSource = triggerTypes;
    }

    private void GenerateDescriptionButton_Click(object sender, RoutedEventArgs e)
    {
        GenerateCardDescription();
    }

    private void GenerateCardDescription()
    {
        StringBuilder triggerString = new();
        foreach (TriggerControl triggerControl in TriggerListBox.Items)
        {
            var trigger = triggerControl.GetTrigger();

            if (CurrentCardDefinitionViewModel.CardType == CardType.Creature)
            {
                triggerString.Append("Whenever ");
                triggerString.Append(trigger.GetTriggerDescription().Replace(Key.CardName, CardNameTextBox.Text));
                triggerString.Append(", ");
            }

            List<string> abilityTexts = new();
            foreach (var ability in trigger.Abilities)
            {
                abilityTexts.Add(CardDescription.Ability(ability, trigger));
            }

            if (abilityTexts.Count > 1)
            {
                for (int i = 0; i < abilityTexts.Count; i++)
                {
                    triggerString.Append(abilityTexts[i]);

                    if (i != abilityTexts.Count - 1)
                    {
                        triggerString.Append($" {trigger.ChoiceType.ToString().ToLower()} ");
                    }
                }
            }
            else if (abilityTexts.Count > 0)
            {
                triggerString.Append(abilityTexts[0]);
            }

            triggerString.Append('.');
        }

        DescriptionTextBox.Text = triggerString.ToString();
    }

    private void CardTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CardTypeComboBox.SelectedItem is CardType type)
        {
            //TODO: some pop-up that will explain that changing the card type will remove all current triggers
            Visibility visibility = (type == CardType.Creature) ? Visibility.Visible : Visibility.Hidden;
            ToggleAtkDef(visibility);
            PopulateTriggerTypeComboBox(type);
            TriggerListBox.Items.Clear();

            CurrentCardDefinitionViewModel.CardType = type;

            GenerateCardDescription();
            CardChanged.Invoke(this, new EventArgs());
        }
    }

    public void LoadBlankCard()
    {
        CurrentCardDefinitionViewModel = new CardDefinitionViewModel();
        DataContext = CurrentCardDefinitionViewModel;

        CurrentCardDefinitionViewModel.PropertyChanged += CurrentCardDefinitionViewModel_PropertyChanged;

        CurrentCardPreview.CardBackground.Background = Brushes.CornflowerBlue;
    }

    private void CurrentCardDefinitionViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        GenerateCardDescription();
        CardChanged.Invoke(this, new EventArgs());
    }

    public void LoadCard(CardDefinition cardDefinition)
    {
        CurrentCardDefinitionViewModel = new CardDefinitionViewModel(cardDefinition);
        DataContext = CurrentCardDefinitionViewModel;

        CurrentCardDefinitionViewModel.PropertyChanged += CurrentCardDefinitionViewModel_PropertyChanged;

        foreach (var trigger in CurrentCardDefinitionViewModel.Triggers)
        {
            TriggerListBox.Items.Add(new TriggerControl(trigger));
        }

        CurrentCardPreview.CardBackground.Background = Brushes.CornflowerBlue;
    }

    private void ToggleAtkDef(Visibility visibility)
    {
        if (visibility == Visibility.Collapsed)
        {
            AttackComboBox.IsEnabled = false;
            HealthComboBox.IsEnabled = false;
        }

        CurrentCardPreview.AttackLabel.Visibility = visibility;
        CurrentCardPreview.Divider.Visibility = visibility;
        CurrentCardPreview.HealthLabel.Visibility = visibility;
    }

    public void SaveCard()
    {
        var currentCardDefinition = CurrentCardDefinitionViewModel.GetCardDefinition();
        currentCardDefinition.Triggers = GetTriggersFromControls();

        string directoryPath = $"{Config.CardDirectory.FullName}\\{currentCardDefinition.DesignId}";
        Directory.CreateDirectory(directoryPath);

        string timestamp = $"{DateTime.UtcNow:yyyyMMddHHmmss}";
        string fileName = $"{directoryPath}\\{currentCardDefinition.Name}_{timestamp}.json";

        JsonSerializerOptions options = new JsonSerializerOptions();
        options.WriteIndented = true;
        var json = JsonSerializer.Serialize(currentCardDefinition, options);
        File.AppendAllText(fileName, json);
    }

    private List<Trigger> GetTriggersFromControls()
    {
        List<Trigger> triggers = [];
        foreach (TriggerControl triggerControl in TriggerListBox.Items)
        {
            triggers.Add(triggerControl.GetTrigger());
        }

        return triggers;
    }

    private void AddTriggerButton_Click(object sender, RoutedEventArgs e)
    {
        if (TriggerTypeComboBox.SelectedItem is Trigger trigger)
        {
            switch (trigger)
            {
                case CastTrigger:
                    TriggerListBox.Items.Add(new TriggerControl(new CastTrigger()));
                    break;
                case SelfTrigger:
                    TriggerListBox.Items.Add(new TriggerControl(new SelfTrigger()));
                    break;
                case ListeningTrigger:
                    TriggerListBox.Items.Add(new TriggerControl(new ListeningTrigger()));
                    break;
                case PhaseTrigger:
                    TriggerListBox.Items.Add(new TriggerControl(new PhaseTrigger()));
                    break;
                default:
                    break;
            }
        }
    }

    private void AddPassiveAbilityButton_Click(object sender, RoutedEventArgs e)
    {
        if (PassiveAbilityTypeComboBox.SelectedItem is PassiveAbilityType passive)
        {
            PassiveAbility pa = new() 
            { 
                Type = (PassiveAbilityType)PassiveAbilityTypeComboBox.SelectedItem 
            };

            CurrentCardDefinitionViewModel.PassiveAbilities.Add(pa);

            PassiveAbilityListBox.Items.Add(new PassiveAbilityControl(CurrentCardDefinitionViewModel.PassiveAbilities.Last()));
        }
    }
}
