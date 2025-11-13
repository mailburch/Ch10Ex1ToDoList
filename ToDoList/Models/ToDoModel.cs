namespace ToDoList.Models
{
    public class ToDoViewModel
    {
        // Filters object – default to "all-all-all" so it never starts as null.
        public Filters Filters { get; set; } = new Filters("all-all-all");

        // Lists explicitly created
        public List<Status> Statuses { get; set; } = new List<Status>();

        public List<Category> Categories { get; set; } = new List<Category>();

        public Dictionary<string, string> DueFilters { get; set; }
            = new Dictionary<string, string>();

        // For Index
        public List<ToDo> Tasks { get; set; } = new List<ToDo>();

        // For Add/Edit
        public ToDo CurrentTask { get; set; } = new ToDo();
    }
}
