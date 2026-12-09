using QuivalLogicEngine.Cards;
using System.Windows.Controls;
using System.Windows;

namespace QuivalCardDesigner.Controls
{
    public partial class PassiveAbilityControl : UserControl
    {
        private PassiveAbility CurrentPassiveAbility;
        public static EventHandler ChangesMade;

        public PassiveAbilityControl(PassiveAbility passiveAbility)
        {
            InitializeComponent();

            CurrentPassiveAbility = passiveAbility;

            switch (CurrentPassiveAbility.Type)
            {
                case PassiveAbilityType.Modify:
                    PassiveAbilityTypeLabel.Content = "Modify";
                    PassiveAbilityLabel.Content = "Modify";
                    PassiveAbilityComboBox.ItemsSource = Enum.GetValues<ModifyType>();

                    CurrentPassiveAbility.Value = new Fixed();
                    ValueControl.Load(CurrentPassiveAbility.Value);
                    ValueControl.Visibility = Visibility.Visible;
                    ValueControl.ChangesMade += Changes;
                    break;

                case PassiveAbilityType.Denial:
                    PassiveAbilityTypeLabel.Content = "Denial";
                    PassiveAbilityLabel.Content = "Denial";
                    PassiveAbilityComboBox.ItemsSource = Enum.GetValues<DenialType>();
                    break;
            }

            ContextMenu menu = new();
            MenuItem menuItem = new MenuItem() { Header = "Delete" };
            menuItem.Click += Delete_Click;
            menu.Items.Add(menuItem);
            ContextMenu = menu;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            string thign = Parent.GetType().ToString();
            if (Parent is ItemsControl control)
            {
                control.Items.Remove(this);
                Changes(sender, e);
            }
        }

        private void Changes(object obj, EventArgs e)
        {
            ChangesMade.Invoke(this, new EventArgs());
        }
    }
}
