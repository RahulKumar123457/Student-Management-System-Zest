using Microsoft.AspNetCore.Authorization;   
using Microsoft.AspNetCore.Mvc;
using Student_Management_System_ZEST.Models;
using Student_Management_System_ZEST.Services;

namespace Student_Management_System_ZEST.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize]   // disabled temporarily for Swagger testing.
    public class StudentController : ControllerBase
    {
        private readonly StudentService _service;

        public StudentController(StudentService service)
        {
            _service = service;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _service.GetAllStudents();
            return Ok(students);
        }

        // ADD
        [HttpPost]
        public async Task<IActionResult> Add(Student student)
        {
            var result = await _service.AddStudent(student);
            return Ok(result);
        }

        // UPDATE
        [HttpPut]
        public async Task<IActionResult> Update(Student student)
        {
            await _service.UpdateStudent(student);
            return Ok("Student Updated");
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteStudent(id);
            return Ok("Student Deleted");
        }
    }
}