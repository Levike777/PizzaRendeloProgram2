using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PizzaOrderApp
{
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		private void RendelesButton_Click(object sender, RoutedEventArgs e)
		{
			// Tészta alap kiválasztása
			string teszta = (TesztaListBox.SelectedItem as ListBoxItem)?.Content.ToString() ?? "Nincs kiválasztva";

			// Pizza méret kiválasztása
			string meret = (MeretComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Nincs kiválasztva";

			
		}
	}
}
