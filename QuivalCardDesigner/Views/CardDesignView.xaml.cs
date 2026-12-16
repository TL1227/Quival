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

        PopulateTriggerTypeComboBox();

        HealthComboBox.ItemsSource = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        AttackComboBox.ItemsSource = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        CostComboBox.ItemsSource = new[]   { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        PassiveAbilityComboBox.ItemsSource = 
            QuivalTypes.PassiveAbilities.Select(x => x.Name);

        AddPassiveAbilityButton.Click += AddPassiveAbilityButton_Click;

        TriggerControl.ChangesMade += TriggerChangesMade;
        TriggerControl.DeleteMe += TriggerDeleteMe;

        PassiveAbilityControl.ChangesMade += TriggerChangesMade;
        PassiveAbilityControl.DeleteMe += TriggerDeleteMe;

        GenerateDescriptionButton.Click += GenerateDescriptionButton_Click;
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

    private void TriggerChangesMade(object? sender, EventArgs e)
    {
        GenerateCardDescription();
        CardChanged.Invoke(this, e);
    }

    private void TriggerDeleteMe(object? sender, EventArgs e)
    {
        if (sender is TriggerControl triggerControl)
        {
            CurrentCardDefinitionViewModel.Triggers.Remove(triggerControl.CurrentTrigger);
            TriggerListBox.Items.Remove(triggerControl);
        }
        else if (sender is PassiveAbilityControl passiveAbilityControl)
        {
            CurrentCardDefinitionViewModel.PassiveAbilities.Remove(passiveAbilityControl.CurrentPassiveAbility);
            PassiveAbilityListBox.Items.Remove(passiveAbilityControl);
        }

        GenerateCardDescription();
        CardChanged.Invoke(this, e);
    }

    public void PopulateTriggerTypeComboBox(CardType cardType = CardType.Creature)
    {
        if (cardType == CardType.Creature)
        {
            TriggerTypeComboBox.ItemsSource = 
                QuivalTypes.Triggers.Select(x => x.Name.Replace("Trigger", ""));
        }
        else if (cardType == CardType.Spell)
        {
            TriggerTypeComboBox.ItemsSource = "Cast";
        }
    }

    private void GenerateDescriptionButton_Click(object sender, RoutedEventArgs e)
    {
        GenerateCardDescription();
    }

    private void GenerateCardDescription()
    {
        StringBuilder triggerString = new();

        foreach (Trigger trigger in CurrentCardDefinitionViewModel.Triggers)
        {
            if (CurrentCardDefinitionViewModel.CardType == CardType.Creature)
            {
                if (trigger is not PassiveTrigger && trigger is not ActivateTrigger)
                {
                    triggerString.Append("Whenever ");

                    triggerString.Append(trigger
                            .GetTriggerDescription()
                            .Replace(Key.CardName, CardNameTextBox.Text));

                    triggerString.Append(", ");
                }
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
                        triggerString
                            .Append($" {trigger.ChoiceType.ToString().ToLower()} ");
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
        //TODO: some pop-up that will explain that changing the card type will remove all current triggers
        if (CardTypeComboBox.SelectedItem is CardType type)
        {
            ToggleAtkDef(type);
            PopulateTriggerTypeComboBox(type);

            TriggerListBox.Items.Clear();
            CurrentCardDefinitionViewModel.Triggers.Clear();

            PassiveAbilityListBox.Items.Clear();
            CurrentCardDefinitionViewModel.PassiveAbilities.Clear();

            CurrentCardDefinitionViewModel.CardType = type;

            GenerateCardDescription();
            CardChanged.Invoke(this, new EventArgs());
        }
    }

    private void CurrentCardDefinitionViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        GenerateCardDescription();
        CardChanged.Invoke(this, new EventArgs());
    }

    private void ToggleAtkDef(CardType type)
    {
        Visibility visibility = (type == CardType.Creature)
            ? Visibility.Visible 
            : Visibility.Hidden;

        if (visibility == Visibility.Collapsed)
        {
            AttackComboBox.IsEnabled = false;
            HealthComboBox.IsEnabled = false;
        }

        CurrentCardPreview.AttackLabel.Visibility = visibility;
        CurrentCardPreview.Divider.Visibility = visibility;
        CurrentCardPreview.HealthLabel.Visibility = visibility;
    }

    public void LoadBlankCard()
    {
        CurrentCardDefinitionViewModel = new CardDefinitionViewModel();
        DataContext = CurrentCardDefinitionViewModel;

        CurrentCardDefinitionViewModel.PropertyChanged 
            += CurrentCardDefinitionViewModel_PropertyChanged;

        CurrentCardPreview.CardBackground.Background = Brushes.CornflowerBlue;
    }

    public void LoadCard(CardDefinition cardDefinition)
    {
        CurrentCardDefinitionViewModel = new CardDefinitionViewModel(cardDefinition);
        DataContext = CurrentCardDefinitionViewModel;

        CurrentCardDefinitionViewModel.PropertyChanged 
            += CurrentCardDefinitionViewModel_PropertyChanged;

        foreach (var trigger in CurrentCardDefinitionViewModel.Triggers)
        {
            TriggerListBox.Items.Add(new TriggerControl(trigger));
        }

        CurrentCardPreview.CardBackground.Background = Brushes.CornflowerBlue;
    }

    public void SaveCard()
    {
        var currentCardDefinition = CurrentCardDefinitionViewModel.GetCardDefinition();
        string directoryPath = $"{Config.CardDirectory.FullName}\\{currentCardDefinition.DesignId}";
        Directory.CreateDirectory(directoryPath);

        string timestamp = $"{DateTime.UtcNow:yyyyMMddHHmmss}";
        string fileName = $"{directoryPath}\\{currentCardDefinition.Name}_{timestamp}.json";

        JsonSerializerOptions options = new JsonSerializerOptions();
        options.WriteIndented = true;
        var json = JsonSerializer.Serialize(currentCardDefinition, options);
        File.AppendAllText(fileName, json);
    }


    private void AddTriggerButton_Click(object sender, RoutedEventArgs e)
    {
        Type? selectedType = null;

        selectedType = (CurrentCardDefinitionViewModel.CardType == CardType.Spell) 
            ? typeof(CastTrigger)
            :  QuivalTypes.Triggers[TriggerTypeComboBox.SelectedIndex];

        if (selectedType != null)
        {
            var newTrigger = (Trigger?)Activator.CreateInstance(selectedType);
            if (newTrigger != null)
            {
                CurrentCardDefinitionViewModel.Triggers.Add(newTrigger);

                TriggerListBox.Items.Add(new TriggerControl(
                            CurrentCardDefinitionViewModel.Triggers.Last()));
            }
        }
    }

    private void AddPassiveAbilityButton_Click(object sender, RoutedEventArgs e)
    {
        Type selectedType =
            QuivalTypes.PassiveAbilities[PassiveAbilityComboBox.SelectedIndex];

        var newAbility = (PassiveAbility?)Activator.CreateInstance(selectedType);
        if (newAbility != null)
        {
            CurrentCardDefinitionViewModel.PassiveAbilities.Add(newAbility);

            PassiveAbilityListBox.Items.Add(new PassiveAbilityControl(
                        CurrentCardDefinitionViewModel.PassiveAbilities.Last()));
        }
    }
}
