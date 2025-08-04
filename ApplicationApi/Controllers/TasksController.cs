using ApplicationApi.Data;
using ApplicationApi.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Task = ApplicationApi.Models.Task;

namespace ApplicationApi.Controllers
{
    [Route("Tasks")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public TasksController(ApplicationDbContext context)
        {
           _context = context;
        }
        [HttpGet]
        [Route("getAll")]
        public IActionResult getall(int id)
        {
            var tasks = _context.Tasks.ToList();
            return Ok(tasks);

        }

        [HttpGet]
        [Route("GetById")]

        public IActionResult GetById(int id) 
        {
        
        var tasks = _context.Tasks.FirstOrDefault(t=>t.Id == id);

            if (tasks == null)
            {
                return NotFound();
            }
            return Ok(tasks);
        
        }


        [HttpPost]
        [Route("Add")]
        public IActionResult Add(TaskDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Name) && (!string.IsNullOrEmpty(dto.Date.ToString())))
            {
                var task = dto.convertToModel(dto);
                _context.Tasks.Add(task);
                _context.SaveChanges();
                return Ok(dto.Id);
            }
            return BadRequest();
        }

        [HttpPut]
        [Route("Ubdate")]
        public IActionResult Ubdate(TaskDto dto)
        {
            var oldTask = _context.Tasks.FirstOrDefault(t => t.Id == dto.Id);
            if (oldTask != null)
            {
                return NotFound();
            }
           
            if (!string.IsNullOrEmpty(dto.Name) && dto.Date != null)
            {

                var task = dto.convertToModel(dto);
                oldTask.Name = task.Name;
                oldTask.Date = task.Date;
                _context.Tasks.Update(oldTask);
                _context.SaveChanges();
                return Ok(dto);
            }
            return BadRequest();
        }

        [HttpDelete]
        [Route("Delete")]

        public IActionResult Delete(int id) 
        { 
        var task = _context.Tasks.FirstOrDefault(t=>t.Id==id);
            if (task != null)
            {
                return NotFound();
            }
            _context.Tasks.Remove(task);
            _context.SaveChanges();
                return Ok(task);
            
            }
        }
    }
  

