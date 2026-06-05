namespace semana11.Models
{
    public class Product
    {
        public int ProductID { get; set; }   
        public string Name { get; set; } = string.Empty;
        public float Price { get; set; }

        public bool IsAvailable { get; set; } = true;

       
        public ICollection<Detail> Details { get; set; } = new List<Detail>();
    }

}
