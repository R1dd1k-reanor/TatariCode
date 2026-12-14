using System.Windows.Media.Imaging;

namespace TatariCode
{
    public class TatariModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Element { get; set; }
        public string ElementImage { get; set; }
        public string Tier { get; set; }
        public string Class { get; set; }
        public string SkillDescription { get; set; }
        public string EvolutionTask { get; set; }
        public int FoodXP { get; set; }
        public string ImagePath { get; set; }

        public BitmapImage ListImage
        {
            get
            {
                try
                {
                    string path = $"pack://application:,,,/tatari_evo/{Element.ToLower()}tatari/{Name.ToLower()}_{Tier.ToLower()}.png";
                    return new BitmapImage(new System.Uri(path, System.UriKind.Absolute));
                }
                catch { return null; }
            }
        }

        public BitmapImage DetailImage
        {
            get
            {
                try
                {
                    string path = $"pack://application:,,,/tatari_evo/{Element.ToLower()}tatari/{Name.ToLower()}_{Tier.ToLower()}.png";
                    return new BitmapImage(new System.Uri(path, System.UriKind.Absolute));
                }
                catch { return null; }
            }
        }

        public BitmapImage ElementIcon
        {
            get
            {
                try
                {
                    string path = $"pack://application:,,,/elements/{Element.ToLower()}_element.png";
                    return new BitmapImage(new System.Uri(path, System.UriKind.Absolute));
                }
                catch { return null; }
            }
        }
    }
}