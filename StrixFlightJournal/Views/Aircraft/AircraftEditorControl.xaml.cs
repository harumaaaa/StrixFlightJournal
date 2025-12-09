using System.Windows.Controls;

namespace StrixFlightJournal.Views.Aircraft
{
    public partial class AircraftEditorControl : UserControl
    {
        public AircraftEditorControl()
        {
            InitializeComponent();
        }

        // Note:
        // - Bindings reference SelectedAircraft and TypesList from parent DataContext.
        // - If SelectedAircraft uses a TypeId property, change ComboBox in XAML to SelectedValue/SelectedValuePath.
    }
}