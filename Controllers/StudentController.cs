using Microsoft.AspNetCore.Mvc;
using api.Models;
using System.Collections.Generic;
using System.Linq;

namespace api.Controllers
{
    [ApiController]
    [Route("api/student")]
    public class StudentController : ControllerBase
    {
        // In-memory list of students
        private static List<Students> students = new List<Students>()
        {
            new Students { Id = "NP01MS7A240036", Name = "Ram", Age = 20, Course = "IT" },
            new Students { Id = "NP01MS7A240037", Name = "Sita", Age = 21, Course = "BBA" }
        };

        // GET api/student/getall
        [HttpGet("getall")]
        public ActionResult<List<Students>> GetAllStudents()
        {
            return students;
        }

        // GET api/student/{id}
        [HttpGet("{id}")]
        public ActionResult<Students> GetStudent(string id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound("Student not found");
            return student;
        }

        // POST api/student/add
        [HttpPost("add")]
        public IActionResult AddStudent([FromBody] Students student)
        {
            if (student == null || string.IsNullOrEmpty(student.Id))
                return BadRequest("Student or ID cannot be empty");

            students.Add(student);
            return Ok("Student added successfully");
        }

        // PUT api/student/update
        [HttpPut("update")]
        public IActionResult UpdateStudent([FromBody] Students updatedStudent)
        {
            if (updatedStudent == null || string.IsNullOrEmpty(updatedStudent.Id))
                return BadRequest("Student or ID cannot be empty");

            var student = students.FirstOrDefault(s => s.Id == updatedStudent.Id);
            if (student == null) return NotFound("Student not found");

            student.Name = updatedStudent.Name;
            student.Age = updatedStudent.Age;
            student.Course = updatedStudent.Course;

            return Ok("Student updated successfully");
        }

        // DELETE api/student/delete/{id}
        [HttpDelete("delete/{id}")]
        public IActionResult DeleteStudent(string id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound("Student not found");

            students.Remove(student);
            return Ok("Student deleted successfully");
        }
    }
}