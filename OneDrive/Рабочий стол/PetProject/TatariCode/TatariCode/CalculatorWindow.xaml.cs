using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace TatariCode
{
    public partial class CalculatorWindow : Window
    {
        private string connectionString = "Server=localhost;Database=TatariCodeDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private List<TatariModel> allTatari = new List<TatariModel>();

        public CalculatorWindow()
        {
            InitializeComponent();
            LoadAllTatari();
        }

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
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message);
            }
        }

        // Фильтрация списка только по Т1
        private void FilterByElement(string element)
        {
            // Берем только Т1 этой стихии
            var filtered = allTatari.Where(t => t.Element == element && t.Tier == "T1").ToList();
            T1ListBox.ItemsSource = filtered;
            CalcPanel.Visibility = Visibility.Hidden;
        }

        private void BtnFire_Click(object sender, RoutedEventArgs e) => FilterByElement("Fire");
        private void BtnGrass_Click(object sender, RoutedEventArgs e) => FilterByElement("Grass");
        private void BtnWater_Click(object sender, RoutedEventArgs e) => FilterByElement("Water");
        private void BtnRock_Click(object sender, RoutedEventArgs e) => FilterByElement("Rock");
        private void BtnLight_Click(object sender, RoutedEventArgs e) => FilterByElement("Light");

        // Выбор базового Т1 татапа
        private void T1ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (T1ListBox.SelectedItem is TatariModel selected)
            {
                CalcPanel.Visibility = Visibility.Visible;

                // Сбрасываем выбор тира
                RbT2.IsChecked = false;
                RbT3.IsChecked = false;
                RbT4.IsChecked = false;

                TxtTask.Text = "Выберите, на какой Тир качать.";
                TxtFoodTotal.Text = "";
                TxtE.Text = "E: 0"; TxtD.Text = "D: 0"; TxtC.Text = "C: 0"; TxtB.Text = "B: 0"; TxtA.Text = "A: 0";
            }
        }

        // Обработка выбора Тира (T2, T3, T4)
        private void Tier_Checked(object sender, RoutedEventArgs e)
        {
            if (T1ListBox.SelectedItem is TatariModel selected)
            {
                string targetTier = "T2";
                if (RbT3.IsChecked == true) targetTier = "T3";
                if (RbT4.IsChecked == true) targetTier = "T4";

                // Ищем в базе татапа с той же стихией, но нужного Тира
                var targetTatari = allTatari.FirstOrDefault(t => t.Element == selected.Element && t.Tier == targetTier);

                if (targetTatari != null)
                {
                    // ВОТ ТУТ ВЫВОДИТСЯ ЗАДАНИЕ
                    TxtTask.Text = $"Для перехода на {targetTier} нужно:\n{targetTatari.EvolutionTask}";
                    TxtFoodTotal.Text = $"Всего очков еды: {targetTatari.FoodXP}";

                    CalculateFood(targetTatari.FoodXP);
                }
                else
                {
                    TxtTask.Text = $"Нет данных для {targetTier} этой стихии.";
                    TxtFoodTotal.Text = "";
                    CalculateFood(0);
                }
            }
        }

        // Логика распределения еды
        private void CalculateFood(int totalXP)
        {
            // Допустим, плашки дают столько очков:
            int valE = 10;
            int valD = 50;
            int valC = 100;
            int valB = 500;
            int valA = 1000;

            int remaining = totalXP;

            int countA = remaining / valA; remaining %= valA;
            int countB = remaining / valB; remaining %= valB;
            int countC = remaining / valC; remaining %= valC;
            int countD = remaining / valD; remaining %= valD;
            int countE = remaining / valE; remaining %= valE;

            TxtA.Text = $"A: {countA}";
            TxtB.Text = $"B: {countB}";
            TxtC.Text = $"C: {countC}";
            TxtD.Text = $"D: {countD}";
            TxtE.Text = $"E: {countE}";
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}