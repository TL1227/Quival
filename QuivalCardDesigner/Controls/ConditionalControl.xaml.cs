using System.Windows;
using System.Windows.Controls;
using QuivalLogicEngine.Cards;

namespace QuivalCardDesigner.Controls;

public partial class ConditionalControl : UserControl
{
    public EventHandler ChangesMade { get; set; }

    public List<Conditional> Conditionals { get; set; } = new();
    public ConditionalType ConditionalType { get; set; }

    public ConditionalControl()
    {
        InitializeComponent();

        ConditionalsComboBox.ItemsSource = Enum.GetValues<Conditional>();
        AddConditionalButton.Click += AddConditionalButton_Click;

        ConditionalTypeComboBox.ItemsSource = Enum.GetValues<ConditionalType>();
        ConditionalTypeComboBox.SelectionChanged += ConditionalTypeComboBox_SelectionChanged;
    }

    public void Load(List<Conditional> conditionals, ConditionalType conditionalType)
    {
        ConditionalsListBox.Items.Clear();
        foreach (Conditional conditional in conditionals)
            AddConditional(conditional);

        ConditionalType = conditionalType;
        ConditionalTypeComboBox.SelectedIndex = (int)conditionalType;
    }

    private void SetVisibility()
    {
        if (ConditionalsListBox.Items.Count > 0)
        {
            ConditionalsListBox.Visibility = Visibility.Visible;
        }

        if (ConditionalsListBox.Items.Count > 1)
        {
            ConditionalTypeComboBox.Visibility = Visibility.Visible;
            ConditionalTypeLabel.Visibility = Visibility.Visible;
        }
    }

    private void AddConditional(Conditional conditional)
    {
        if (ConditionalsListBox.Items.Contains(conditional))
        {
            MessageBox.Show($"Already added {conditional}");
        }
        else
        {
            ConditionalsListBox.Items.Add(conditional);
            Conditionals.Add(conditional);
            ChangesMade?.Invoke(this, EventArgs.Empty);
            SetVisibility();
        }
    }

    private void AddConditionalButton_Click(object sender, RoutedEventArgs e)
    {
        if (ConditionalsComboBox.SelectedItem is Conditional conditional)
        {
            AddConditional(conditional);
        }
    }

    private void ConditionalTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ConditionalTypeComboBox.SelectedItem is ConditionalType type)
        {
            ConditionalType = type;
            ChangesMade?.Invoke(this, EventArgs.Empty);
        }
    }
}
