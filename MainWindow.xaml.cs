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

			// Feltétek kiválasztása
			var felte = new[] {
				SajtCheckBox,
				SonkaCheckBox,
				GombaCheckBox,
				OlivaCheckBox,
				KukoricaCheckBox
			}.Where(cb => cb.IsChecked == true)
			 .Select(cb => cb.Content.ToString())
			 .ToList();

			string felteSzoveg = felte.Count > 0 ? string.Join(", ", felte) : "Nincs feltét";

			// Átvétel mód kiválasztása
			string atvetel = HazhozRadioButton.IsChecked == true ? "Házhozszállítás" :
							 SzemelyesenRadioButton.IsChecked == true ? "Személyes átvétel" :
							 "Nincs kiválasztva";

			// Összegzés
			OsszegzesTextBlock.Text = $"Rendelés összefoglaló:\n" +
									  $"- Tészta: {teszta}\n" +
									  $"- Méret: {meret}\n" +
									  $"- Feltétek: {felteSzoveg}\n" +
									  $"- Átvétel: {atvetel}";
		}
	}
}
