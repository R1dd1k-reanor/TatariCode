using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;

namespace TatariCode
{
    public partial class TatariSelectionWindow : Window
    {
        private string connectionString = "Server=localhost;Database=TatariCodeDB;Trusted_Connection=True;TrustServerCertificate=True;";
        public CellData SelectedTatari { get; private set; }

        public TatariSelectionWindow()
        {
            InitializeComponent();
            LoadT3Tatari();
        }

        private void LoadT3Tatari()
        {
            List<TatariModel> tatariList = new List<TatariModel>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT Id, Name, Element, Tier, ImagePath FROM Tatari WHERE Tier = 'T3'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tatariList.Add(new TatariModel
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Element = reader.GetString(2),
                            Tier = reader.GetString(3),
                            ImagePath = reader.GetString(4)
                        });
                    }
                }
            }
            TatariList.ItemsSource = tatariList;
        }

        private void TatariList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TatariList.SelectedItem is TatariModel selected)
            {
                SelectedTatari = new CellData
                {
                    TatariName = selected.Name,
                    ImageSource = selected.ImagePath,
                    Element = selected.Element
                };
                DialogResult = true;
                Close();
            }
        }
    }
}