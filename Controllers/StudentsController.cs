using Microsoft.AspNetCore.Mvc;
using api.Models;
using System.Collections.Generic;
using System.Linq;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private static List<Student> students = new List<Student>()
        {
            new Student { Id = 1, Name = "Ram", Age = 20, Course = "IT" },
            new Student { Id = 2, Name = "Sita", Age = 21, Course = "BBA" }
        };

        // GET all students
        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetStudents()
        {
            return students;
        }

        // GET student by id
        [HttpGet("{id}")]
        public ActionResult<Student> GetStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            return student;
        }

        // POST add student
        [HttpPost]
        public ActionResult<Student> AddStudent(Student student)
        {
            students.Add(student);
            return Ok(student);
        }

        // PUT update student
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student updatedStudent)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            student.Name = updatedStudent.Name;
            student.Age = updatedStudent.Age;
            student.Course = updatedStudent.Course;

            return Ok(student);
        }

        // DELETE student
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            students.Remove(student);

            return Ok();
        }
    }
}