using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace TatariCode
{
    public partial class AlbumWindow : Window
    {
        private string connectionString = "Server=localhost;Database=TatariCodeDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public AlbumWindow()
        {
            InitializeComponent();
            LoadCollections();
        }

        private void LoadCollections()
        {
            List<CollectionModel> collections = new List<CollectionModel>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT Id, Name, ImagePath, Collected FROM Collections";
                    SqlCommand command = new SqlCommand(sql, connection);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            collections.Add(new CollectionModel
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                ImagePath = reader.GetString(2),
                                Collected = reader.GetInt32(3),
                                Cards = LoadCardsForCollection(reader.GetInt32(0))
                            });
                        }
                    }
                }
                CollectionsList.ItemsSource = collections;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message);
            }
        }

        private List<CardModel> LoadCardsForCollection(int collectionId)
        {
            List<CardModel> cards = new List<CardModel>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string sql = "SELECT Id, CollectionId, CardNumber, Rarity, Status FROM Cards WHERE CollectionId = @CollId";
                SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@CollId", collectionId);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cards.Add(new CardModel
                        {
                            Id = reader.GetInt32(0),
                            CollectionId = reader.GetInt32(1),
                            CardNumber = reader.GetInt32(2),
                            Rarity = reader.GetString(3),
                            Status = reader.GetString(4)
                        });
                    }
                }
            }
            return cards;
        }

        private void Card_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var border = sender as System.Windows.Controls.Border;
            if (border != null && border.DataContext is CardModel card)
            {
                string newStatus = card.Status == "ЕСТЬ" ? "НЕТ" : "ЕСТЬ";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "UPDATE Cards SET Status = @Status WHERE Id = @Id";
                    SqlCommand command = new SqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@Status", newStatus);
                    command.Parameters.AddWithValue("@Id", card.Id);
                    command.ExecuteNonQuery();
                }

                card.Status = newStatus;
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