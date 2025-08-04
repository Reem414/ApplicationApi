using System.Reflection.Metadata.Ecma335;
using ApplicationApi.Data;
using ApplicationApi.Dto;
using ApplicationApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace ApplicationApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DepartmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DepartmentsController(ApplicationDbContext _context)
        {
            this._context = _context; 
        }
        [HttpGet]
        public IActionResult getAll()
        {
            var data=_context .Departments.ToList();
            return Ok(data);
        }

        [HttpGet]
        [Route("GetById")]

        public IActionResult getById(int id)
        {
            if (id > 0)
            {
                var department = _context.Departments.SingleOrDefault(d => d.Id == id);
                if (department == null)
                {
                return NotFound("Department Not Found");

                }
                return Ok(department);
            }
            return NotFound("Department Not Found");
        }
        [HttpPost]

        public IActionResult Add(DepartmentDto dto) 
        {
            if (!string.IsNullOrEmpty(dto.Name))
            {
                var department= dto.convertToModel(dto);
                _context.Departments.Add(department);
                _context.SaveChanges();

                return Ok(department);
            }
            return BadRequest("Name is not null");
        }
        [HttpPut]
        public IActionResult Update(Department newdepartment)
        {
            //var oldDepartment= getById(newdepartment.Id);
            var oldDepartment = _context.Departments.SingleOrDefault(d => d.Id == newdepartment.Id);

            if (oldDepartment != null)
            {
                oldDepartment.Name=newdepartment.Name;
                oldDepartment.Desc=newdepartment.Desc;
                _context.Update(oldDepartment);
                _context.SaveChanges();
                return Ok(oldDepartment);
            }
            return BadRequest("department is not updated");

        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            //var oldDepartment= getById(newdepartment.Id);
            var Department = _context.Departments.SingleOrDefault(d => d.Id == id);

            if (Department != null)
            {
               _context.Remove(Department);
                _context.SaveChanges();
                return Ok(Department);
            }
            return BadRequest("department is not updated");

        }
    }
}
