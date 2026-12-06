namespace reactnewAPI.Controllers.Project02
{
    public class Project02Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class Project02Menu
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public Project02Category Category { get; set; }
        public double Price { get; set; }
    }
}
