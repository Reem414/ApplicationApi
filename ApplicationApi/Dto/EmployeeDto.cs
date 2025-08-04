using ApplicationApi.Models;

namespace ApplicationApi.Dto
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string SSN { get; set; }
        public int DepartmentId { get; set; }
        public List<int> TaskIds { get; set; }
        public EmployeeDto()
        { 
        
        
        }
             public Employee convertToModel(EmployeeDto Dto)
        {
            var Employee = new Employee();
            {
                Id = Dto.Id;
                Name = Dto.Name;
                SSN=Dto.SSN;
                DepartmentId = Dto.DepartmentId;
  
            };
            return Employee;
        }
    }
    }

