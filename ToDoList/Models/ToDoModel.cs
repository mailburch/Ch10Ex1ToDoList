namespace ToDoList.Models
{
    public class ToDoViewModel
    {
        public Filters Filters { get; set; } = null!;
        public List<Status> Statuses { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public Dictionary<string, string> DueFilters { get; set; } = new();
        public List<ToDo> Tasks { get; set; } = new();     // for Index
        public ToDo CurrentTask { get; set; } = new();     // for Add/Edit
    }
}
