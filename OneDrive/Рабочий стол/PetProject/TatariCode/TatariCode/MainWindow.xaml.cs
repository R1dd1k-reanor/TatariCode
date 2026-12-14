using System.Windows;

namespace TatariCode
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void OpenLevels_Click(object sender, RoutedEventArgs e)
        {
            LevelsWindow levelsWin = new LevelsWindow();
            levelsWin.Show();
            this.Hide();
        }
        private void OpenDatabase_Click(object sender, RoutedEventArgs e)
        {
            DatabaseWindow dbWin = new DatabaseWindow();
            dbWin.Show();
            this.Hide();
        }

        private void OpenCalculator_Click(object sender, RoutedEventArgs e)
        {
            CalculatorWindow calcWin = new CalculatorWindow();
            calcWin.Show();
            this.Hide();
        }

        private void OpenAlbum_Click(object sender, RoutedEventArgs e)
        {
            AlbumWindow albumWin = new AlbumWindow();
            albumWin.Show();
            this.Hide();
        }
    }
}