using System.Windows;
using System.Windows.Controls;
using QuivalLogicEngine.Cards;

namespace QuivalCardDesigner.Controls;

using Effect =  QuivalLogicEngine.Cards.Effects.Effect;

public partial class TargetControl : UserControl
{
    public static EventHandler ChangesMade { get; set; }

    public Target CurrentTarget { get; set; }

    private bool IsLoading { get; set; }

    public TargetControl()
    {
        InitializeComponent();
    }

    public void Load(Target target, Effect effect)
    {
        IsLoading = true;

        CurrentTarget = target;

        List<Target> targets = new();
        List<TargetPool> targetPools = new();
        switch (effect.ValidTargetPool)
        {
            case TargetPool.Creatures:
                targets.AddRange([new SelfTarget(), new SelectionTarget()]);
                targetPools.AddRange([TargetPool.Creatures]);
                break;
            case TargetPool.Controllers:
                targets.AddRange([new PlayerTarget(), new OpponentTarget(), new SelectionTarget()]);
                targetPools.AddRange([TargetPool.Controllers]);
                break;
            case TargetPool.Damagables:
                targets.AddRange([new SelfTarget(), new PlayerTarget(), new OpponentTarget(), new SelectionTarget()]);
                targetPools.AddRange([TargetPool.Damagables, TargetPool.Creatures, TargetPool.Controllers]);
                break;
            default:
                break;
        }

        TargetTypeComboBox.ItemsSource = targets;
        TargetTypeComboBox.DisplayMemberPath = "DisplayName";
        TargetTypeComboBox.SelectionChanged += TargetChangesMade;

        for (int i = 0; i < targets.Count; i++)
            if (targets[i].GetType() == CurrentTarget.GetType())
                TargetTypeComboBox.SelectedIndex = i;

        TargetPoolComboBox.ItemsSource = targetPools;
        TargetPoolComboBox.SelectionChanged += TargetChangesMade;

        for (int i = 0; i < targetPools.Count; i++)
            if (targetPools[i] == CurrentTarget.GetTargetPool())
                TargetPoolComboBox.SelectedIndex = i;

        TargetNumberCombobox.ItemsSource = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        TargetNumberCombobox.SelectionChanged += TargetChangesMade;

        SideComboBox.ItemsSource = Enum.GetValues<Side>();
        SideComboBox.SelectionChanged += TargetChangesMade;

        SelfTargetCheckbox.Checked += SelfTargetCheckbox_Checked;
        SelfTargetCheckbox.Unchecked += SelfTargetCheckbox_Checked;

        if (CurrentTarget is SelectionTarget st)
        {
            //TargetPoolComboBox.SelectedIndex = (int)st.TargetPool;
            SideComboBox.SelectedIndex = (int)st.Side;
            SelfTargetCheckbox.IsChecked = st.CanTargetSelf;
            TargetNumberCombobox.SelectedIndex = st.NumberToPick - 1;
        }

        SetSelectionTargetOptionsVisibility();

        IsLoading = false;
    }

    

    private void PopulateTarget()
    {
        if (IsLoading) return;

        if (TargetTypeComboBox.SelectedItem is Target target)
        {
            if (target is SelectionTarget st)
            {
                st.TargetPool = (TargetPool)TargetPoolComboBox.SelectedItem;
                st.Side = (Side)SideComboBox.SelectedItem;
                st.CanTargetSelf = (bool)SelfTargetCheckbox.IsChecked!;
                st.NumberToPick = (int)TargetNumberCombobox.SelectedItem;
            }

            CurrentTarget = target;
        }
    }

    private void ChangeSelectionTargetOptionsVisibility(Visibility visibility)
    {
        TargetPoolLabel.Visibility = visibility;
        TargetPoolComboBox.Visibility = visibility;

        SideLabel.Visibility = visibility;
        SideComboBox.Visibility = visibility;

        SelfTargetLabel.Visibility = visibility;
        SelfTargetCheckbox.Visibility = visibility;

        TargetNumberLabel.Visibility = visibility;
        TargetNumberCombobox.Visibility = visibility;
    }

    private void SetSelectionTargetOptionsVisibility()
    {
        ChangeSelectionTargetOptionsVisibility(Visibility.Collapsed);

        if (TargetTypeComboBox.SelectedItem is SelectionTarget)
        {
            ApplyTargetPoolSelection();
        }
    }

    private void ApplyTargetPoolSelection()
    {
        ChangeSelectionTargetOptionsVisibility(Visibility.Visible);

        SideComboBox.IsEnabled = true;
        TargetNumberCombobox.IsEnabled = true;

        if (TargetPoolComboBox.SelectedItem is TargetPool.Controllers)
        {
            SelfTargetCheckbox.IsChecked = false;
            SelfTargetCheckbox.Visibility = Visibility.Collapsed;
            SelfTargetLabel.Visibility = Visibility.Collapsed;

            SideComboBox.SelectedIndex = 0;
            SideComboBox.IsEnabled = false;
        }

        if (SideComboBox.SelectedItem is Side.Opponent)
        {
            SelfTargetCheckbox.IsChecked = false;
            SelfTargetCheckbox.Visibility = Visibility.Collapsed;
            SelfTargetLabel.Visibility = Visibility.Collapsed;
        }
    }

    private void TargetChangesMade(object sender, SelectionChangedEventArgs e)
    {
        Changes(sender);
    }

    private void SelfTargetCheckbox_Checked(object sender, RoutedEventArgs e)
    {
        Changes(sender);
    }

    private void Changes(object sender)
    {
        ApplyTargetPoolSelection();
        PopulateTarget();
        ChangesMade.Invoke(sender, EventArgs.Empty);
    }
}
