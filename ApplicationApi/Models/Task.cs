namespace ApplicationApi.Models
{
    public class Task
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime Date { get; set; }

        public ICollection<EmployeeTask>? EmployeeTasks { get; set; }

    }
}
