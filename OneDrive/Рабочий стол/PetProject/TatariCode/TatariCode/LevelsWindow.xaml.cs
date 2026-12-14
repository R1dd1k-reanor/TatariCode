using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TatariCode
{
    public partial class LevelsWindow : Window
    {
        private List<CellData> cells = new List<CellData>();
        private int selectedCellIndex = -1;

        public LevelsWindow()
        {
            InitializeComponent();
            for (int i = 0; i < 25; i++) cells.Add(null);
            GridItemsControl.ItemsSource = cells;
        }

        private void Cell_Click(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            int clickedIndex = GridItemsControl.Items.IndexOf(border.DataContext);

            // Если в клетке уже есть татап — удаляем его
            if (cells[clickedIndex] != null)
            {
                var result = MessageBox.Show("Удалить татапа из этой клетки?", "Удаление", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    cells[clickedIndex] = null;
                    UpdateGrid();
                }
                return;
            }

            // Если клетка пустая — открываем выбор
            selectedCellIndex = clickedIndex;
            var selectionWindow = new TatariSelectionWindow();
            if (selectionWindow.ShowDialog() == true)
            {
                // 1. Проверяем лимит 15 штук
                int count = cells.Count(c => c != null);
                if (count >= 15)
                {
                    MessageBox.Show("Нельзя выбрать больше 15 татапов!");
                    return;
                }

                var selectedName = selectionWindow.SelectedTatari.TatariName;
                bool isAlreadyPicked = cells.Any(c => c != null && c.TatariName == selectedName);

                if (isAlreadyPicked)
                {
                    MessageBox.Show($"Татап {selectedName} уже выбран на поле! Нельзя выбрать одного и того же дважды.");
                    return;
                }

                // Если всё ок — добавляем
                cells[selectedCellIndex] = selectionWindow.SelectedTatari;
                UpdateGrid();
            }
        }
        private void UpdateGrid()
        {
            GridItemsControl.ItemsSource = null;
            GridItemsControl.ItemsSource = cells;
            CountTextBlock.Text = $"{cells.Count(c => c != null)} / 15";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new Microsoft.Win32.SaveFileDialog();
            saveDialog.Filter = "JSON files (*.json)|*.json";
            saveDialog.FileName = LocationNameTextBox.Text + ".json";

            if (saveDialog.ShowDialog() == true)
            {
                string json = JsonSerializer.Serialize(cells);
                File.WriteAllText(saveDialog.FileName, json);
                MessageBox.Show("Сохранено!");
            }
        }

        private void Load_Click(object sender, RoutedEventArgs e)
        {
            var openDialog = new Microsoft.Win32.OpenFileDialog();
            openDialog.Filter = "JSON files (*.json)|*.json";

            if (openDialog.ShowDialog() == true)
            {
                string json = File.ReadAllText(openDialog.FileName);
                cells = JsonSerializer.Deserialize<List<CellData>>(json);
                UpdateGrid();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}