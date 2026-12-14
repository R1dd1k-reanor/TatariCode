using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace TatariCode
{
    public partial class DatabaseWindow : Window
    {
        private string connectionString = "Server=localhost;Database=TatariCodeDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private List<TatariModel> allTatari = new List<TatariModel>();

        public DatabaseWindow()
        {
            InitializeComponent();
            LoadAllTatari();
        }

        // 1. Загрузка всех татапов 
        private void LoadAllTatari()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT Id, Name, Element, ElementImage, Tier, Class, SkillDescription, EvolutionTask, FoodXP, ImagePath FROM Tatari";
                    SqlCommand command = new SqlCommand(sql, connection);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            allTatari.Add(new TatariModel
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Element = reader.GetString(2),
                                ElementImage = reader.GetString(3),
                                Tier = reader.GetString(4),
                                Class = reader.GetString(5),
                                SkillDescription = reader.GetString(6),
                                EvolutionTask = reader.GetString(7),
                                FoodXP = reader.GetInt32(8),
                                ImagePath = reader.GetString(9)
                            });
                        }
                    }
                }
                TatariListBox.ItemsSource = allTatari;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message);
            }
        }

        // 2. Фильтрация по стихии
        private void FilterByElement(string element)
        {
            var filtered = allTatari.Where(t => t.Element == element).OrderBy(t => t.Tier).ToList();
            TatariListBox.ItemsSource = filtered;
            DetailsPanel.Visibility = Visibility.Hidden;
        }

        private void BtnFire_Click(object sender, RoutedEventArgs e) => FilterByElement("Fire");
        private void BtnGrass_Click(object sender, RoutedEventArgs e) => FilterByElement("Grass");
        private void BtnWater_Click(object sender, RoutedEventArgs e) => FilterByElement("Water");
        private void BtnRock_Click(object sender, RoutedEventArgs e) => FilterByElement("Rock");
        private void BtnLight_Click(object sender, RoutedEventArgs e) => FilterByElement("Light");

        // 3. Отображение деталей выбранного татапа 
        private void TatariListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TatariListBox.SelectedItem is TatariModel selected)
            {
                DetailsPanel.Visibility = Visibility.Visible;

                DetailName.Text = selected.Name;
                DetailTier.Text = selected.Tier;
                DetailClass.Text = $"Класс: {selected.Class}";
                DetailSkill.Text = selected.SkillDescription;
                DetailFood.Text = $"Требуется очков еды: {selected.FoodXP}";

                // Загружаем картинки через свойства из модели 
                try
                {
                    DetailImageBrush.ImageSource = selected.DetailImage;
                    DetailElementImageBrush.ImageSource = selected.ElementIcon;
                }
                catch
                {
                    // Если картинка не найдена, просто игнорируем
                }

                if (selected.Tier == "T1")
                {
                    EvolutionPanel.Visibility = Visibility.Collapsed;
                }
                else
                {
                    EvolutionPanel.Visibility = Visibility.Visible;
                    DetailTask.Text = selected.EvolutionTask;
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}