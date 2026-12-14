using System.Collections.Generic; 

namespace TatariCode
{
    public class CollectionModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImagePath { get; set; }
        public int Collected { get; set; }
        public List<CardModel> Cards { get; set; } 
    }
}