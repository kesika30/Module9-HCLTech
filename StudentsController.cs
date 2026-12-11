
using Microsoft.AspNetCore.Mvc;
using Module9.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Module9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }

        // In-memory student list
        private static List<Student> students = new List<Student>()
        {
            new Student { Id = 1, Name = "Arun", Department = "CSE" },
            new Student { Id = 2, Name = "Priya", Department = "ECE" },
            new Student { Id = 3, Name = "Karthik", Department = "IT" }
        };

        // GET: api/students
        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok(students);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            try
            {
                // Test unexpected error
                if (id == -1)
                {
                    throw new InvalidOperationException(
                        "Simulated test error"
                    );
                }

                var student = students.FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found",
                        id
                    );

                    return NotFound("Student not found");
                }

                _logger.LogInformation(
                    "Student with ID {StudentId} retrieved successfully",
                    id
                );

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error while retrieving student with ID {StudentId}",
                    id
                );

                return StatusCode(
                    500,
                    "An unexpected error occurred"
                );
            }
        }

        // POST: api/students
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            students.Add(student);

            _logger.LogInformation(
                "Student with ID {StudentId} added successfully",
                student.Id
            );

            return CreatedAtAction(
                nameof(GetStudent),
                new { id = student.Id },
                student
            );
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning(
                    "Student with ID {StudentId} was not found for deletion",
                    id
                );

                return NotFound("Student not found");
            }

            students.Remove(student);

            _logger.LogInformation(
                "Student with ID {StudentId} deleted successfully",
                id
            );

            return Ok("Student deleted successfully");
        }
    }
}
