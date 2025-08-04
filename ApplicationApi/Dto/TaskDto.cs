using ApplicationApi.Models;
using Task = ApplicationApi.Models.Task;


namespace ApplicationApi.Dto
    
{
    public class TaskDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public DateTime Date { get; set; }
        public TaskDto()
        {
            
        }

        public Task convertToModel(TaskDto Dto)
        {
            var Task = new Task();
            {
                Id = Dto.Id;
                Name = Dto.Name;
                Date = Dto.Date;
               

            }
            return Task;
        }
    }
}
