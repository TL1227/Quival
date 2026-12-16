using QuivalLogicEngine.Cards;
using System.Windows.Controls;
using System.Windows;

namespace QuivalCardDesigner.Controls
{
    public partial class PassiveAbilityControl : UserControl
    {
        public PassiveAbility CurrentPassiveAbility;
        public static EventHandler ChangesMade;
        public static EventHandler DeleteMe;

        public PassiveAbilityControl(PassiveAbility passiveAbility)
        {
            InitializeComponent();

            CurrentPassiveAbility = passiveAbility;

            switch (CurrentPassiveAbility)
            {
                case Modify modify:
                    PassiveAbilityTypeLabel.Content = "Modify";
                    PassiveAbilityLabel.Content = "Modify";
                    PassiveAbilityComboBox.ItemsSource = Enum.GetValues<ModifyType>();

                    modify.Value = new Fixed();
                    ValueControl.Load(modify.Value);
                    ValueControl.Visibility = Visibility.Visible;
                    ValueControl.ChangesMade += Changes;
                    break;

                case Denial:
                    PassiveAbilityTypeLabel.Content = "Denial";
                    PassiveAbilityLabel.Content = "Denial";
                    PassiveAbilityComboBox.ItemsSource = Enum.GetValues<DenialType>();
                    break;
            }

            //TargetControl.Load(CurrentPassiveAbility.Target);

            ToggleCollapse.Click += ToggleCollapse_Click;

            ContextMenu menu = new();
            MenuItem menuItem = new MenuItem() { Header = "Delete" };
            menuItem.Click += Delete_Click;
            menu.Items.Add(menuItem);
            ContextMenu = menu;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            DeleteMe.Invoke(this, EventArgs.Empty);
        }

        private void Changes(object obj, EventArgs e)
        {
            ChangesMade.Invoke(this, new EventArgs());
        }

        private void ToggleCollapse_Click(object sender, RoutedEventArgs e)
        {
            ContentPanel.Visibility = (ContentPanel.Visibility == Visibility.Visible)
                ? Visibility.Collapsed
                : Visibility.Visible;
        }
    }
}
