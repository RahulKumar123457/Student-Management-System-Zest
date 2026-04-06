using Microsoft.Extensions.Logging;   
using Student_Management_System_ZEST.Models;
using Student_Management_System_ZEST.Repositories;

namespace Student_Management_System_ZEST.Services
{
    public class StudentService
    {
        private readonly StudentRepository _repository;
        private readonly ILogger<StudentService> _logger;   

        public StudentService(StudentRepository repository, ILogger<StudentService> logger)
        {
            _repository = repository;
            _logger = logger;   
        }

        public async Task<List<Student>> GetAllStudents()
        {
            _logger.LogInformation("Fetching all students");   
            return await _repository.GetAllStudents();
        }

        public async Task<Student> AddStudent(Student student)
        {
            _logger.LogInformation("Adding new student");   
            return await _repository.AddStudent(student);
        }

        public async Task UpdateStudent(Student student)
        {
            _logger.LogInformation($"Updating student with ID: {student.Id}");   
            await _repository.UpdateStudent(student);
        }

        public async Task DeleteStudent(int id)
        {
            _logger.LogInformation($"Deleting student with ID: {id}");  
            await _repository.DeleteStudent(id);
        }
    }
}