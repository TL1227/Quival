using System.Windows;
using System.Windows.Controls;
using QuivalCardDesigner.Views;
using QuivalLogicEngine.Cards;

namespace QuivalCardDesigner.Controls;

public partial class ValueControl : UserControl
{
    public EventHandler ChangesMade { get; set; }

    public Value CurrentValue { get; set; }

    public ValueControl()
    {
        InitializeComponent();
    }

    public void Load(Value value)
    {
        if (value == null) return;

        CurrentValue = value;

        Type baseType = typeof(Value);
        var types = AppDomain.CurrentDomain
            .GetAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => baseType.IsAssignableFrom(type) &&
                type != baseType &&
                !type.IsAbstract)
            .ToList();

        List<Value> valueItems = new();
        foreach (var type in types)
        {
            var valueType = (Value)Activator.CreateInstance(type)!;
            valueItems.Add(valueType);
        }

        ValueTypeComboBox.ItemsSource = valueItems;
        ValueTypeComboBox.DisplayMemberPath = "Name";
        CountSideComboBox.ItemsSource = Enum.GetValues<CountSide>();
        CountValueSourceComboBox.ItemsSource = Enum.GetValues<CountValueSource>();
        AmountComboBox.ItemsSource = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        //Load values
        for (int i = 0; i < valueItems.Count; i++)
            if (valueItems[i].GetType() == CurrentValue.GetType())
                ValueTypeComboBox.SelectedIndex = i;

        if (CurrentValue is Count countValue)
        {
            CountSideComboBox.SelectedIndex = (int)countValue.CountSide;
            CountValueSourceComboBox.SelectedIndex = (int)countValue.CountSource;
        }

        AmountComboBox.SelectedIndex = CurrentValue.Amount - 1;

        //Events
        ValueTypeComboBox.SelectionChanged += ValueChanged;
        CountSideComboBox.SelectionChanged += ValueChanged;
        CountValueSourceComboBox.SelectionChanged += ValueChanged;
        AmountComboBox.SelectionChanged += ValueChanged;

        SetValueTypeOptionsVisibility();
    }

    private void ValueChanged(object sender, SelectionChangedEventArgs e)
    {
        SetValueTypeOptionsVisibility();
        UpdateValue();
    }

    private void UpdateValue()
    {
        if (ValueTypeComboBox.SelectedItem is Count count)
        {
            count.CountSource = (CountValueSource)CountValueSourceComboBox.SelectedItem;
            count.CountSide = (CountSide)CountSideComboBox.SelectedItem;
            CurrentValue = count;
        }
        else if (ValueTypeComboBox.SelectedItem is Fixed fix)
        {
            fix.Amount = (int)AmountComboBox.SelectedItem;
            CurrentValue = fix;
        }

        CurrentValue.Amount = (int)AmountComboBox.SelectedItem;

        ChangesMade.Invoke(this, new EventArgs());
    }

    private void SetValueTypeOptionsVisibility()
    {
        if (ValueTypeComboBox.SelectedItem is Count value)
        {
            CountValueSourceLabel.Visibility = Visibility.Visible;
            CountValueSourceComboBox.Visibility = Visibility.Visible;

            CountSideLabel.Visibility = Visibility.Visible;
            CountSideComboBox.Visibility = Visibility.Visible;
        }
        else
        {
            CountValueSourceLabel.Visibility = Visibility.Collapsed;
            CountValueSourceComboBox.Visibility = Visibility.Collapsed;

            CountSideLabel.Visibility = Visibility.Collapsed;
            CountSideComboBox.Visibility = Visibility.Collapsed;
        }
    }
}
