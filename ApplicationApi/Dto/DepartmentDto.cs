using ApplicationApi.Models;

namespace ApplicationApi.Dto
{
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Desc { get; set; }

        public DepartmentDto()
        {
            
        }

        public Department convertToModel(DepartmentDto Dto)
        {
            var department= new Department();
            {
                Id=Dto.Id;
                Name=Dto.Name;
                Desc=Dto.Desc;

            }
            return department;
        }
    }
}
