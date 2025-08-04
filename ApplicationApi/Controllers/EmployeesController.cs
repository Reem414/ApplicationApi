using ApplicationApi.Data;
using ApplicationApi.Dto;
using ApplicationApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApplicationApi.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {

        private readonly ApplicationDbContext _context;
        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        [Route("getAll")]
        public IActionResult getAll()
        {
            var data = _context.Employees
                .Include(e => e.Department)
                .Include(e=>e.EmployeeTasks)
                .ToList();
            return Ok(data);
        }

        [HttpPost]
        [Route("Add")]
        public IActionResult Add(EmployeeDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Name) && !string.IsNullOrEmpty(dto.SSN))
            {
                var employee = dto.convertToModel(dto);
                _context.Employees.Add(employee);
                _context.SaveChanges();
                if (dto.TaskIds.Any())
                {
                    var vaildides = new List<int>();

                    foreach (var id in dto.TaskIds)
                    {
                        var task = _context.Tasks.FirstOrDefault(t => t.Id == id);
                        if (task != null)
                        {
                            vaildides.Add(id);
                        }
                    }

                    foreach (var taskkId in vaildides)
                    {
                        _context.EmployeeTasks.Add(new EmployeeTask()
                        {
                            TaskId = taskkId,
                            EmployeeId = employee.Id,
                        });
                    }

                    _context.SaveChanges();
                }

                return Ok(employee);
            }
            return BadRequest();
        }


        [HttpPut]
        [Route("Update")]
        public IActionResult Update(EmployeeDto dto)
        {
            var oldEmployee = _context.Employees.Include(e => e.EmployeeTasks).FirstOrDefault(t => t.Id == dto.Id);
            if (oldEmployee == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(dto.Name) && !string.IsNullOrWhiteSpace(dto.SSN))
            {
                var employee = dto.convertToModel(dto);

                oldEmployee.Name = employee.Name;
                oldEmployee.SSN = employee.SSN;
                _context.Employees.Update(oldEmployee);
                _context.SaveChanges();

                if (dto.TaskIds.Any())
                {
                    var oldTasks = _context.EmployeeTasks.Where(e => e.EmployeeId == dto.Id);
                    if (oldTasks != null)
                    {
                        _context.RemoveRange(oldTasks);
                        _context.SaveChanges();
                    }

                    var vaildides = new List<int>();
                    foreach (var id in dto.TaskIds)
                    {
                        var task = _context.Tasks.FirstOrDefault(t => t.Id == id);
                        if (task != null)
                        {
                            vaildides.Add(id);
                        }
                    }

                    foreach (var taskkId in vaildides)
                    {
                        _context.EmployeeTasks.Add(new EmployeeTask()
                        {
                            TaskId = taskkId,
                            EmployeeId = dto.Id,
                        });
                    }

                    _context.SaveChanges();
                }

                return Ok(dto.Id);
            }

            return BadRequest();
        }



        [HttpDelete]
            [Route("Delete")]
            public IActionResult Delete(int id)
            {

                var employee = _context.Employees.SingleOrDefault(d => d.Id == id);
                _context.Employees.Remove(employee);
                _context.SaveChanges();
                return Ok(employee);
            }


        }
    }
