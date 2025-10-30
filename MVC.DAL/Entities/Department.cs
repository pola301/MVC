namespace MVC.DAL.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Area { get; set; }
        public ICollection<Employee>? Employees { get; set; } = new List<Employee>();
    }
}
