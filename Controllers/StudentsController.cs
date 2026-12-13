using APIProject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        //Static List of Students
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "John Doe", Course = "Computer Science", Fees = 10000.0 },
            new Student { Id = 2, Name = "Jane Smith", Course = "Mathematics", Fees = 12000.0 },
            new Student { Id = 3, Name = "Michael Johnson", Course = "Physics", Fees = 15000.0 },
            new Student { Id = 4, Name = "Michael", Course = "Physics", Fees = 15000.0 },
            new Student { Id = 2, Name = "Jonh Due", Course = "Mathematics", Fees = 12000.0 },
            new Student { Id = 2, Name = "Jonh Sinha", Course = "Mathematics", Fees = 12000.0 }
        };

        [HttpGet]
        public IActionResult GetStudents()
        {
            //var s = students.Any(x => x.Fees > 10000); // OR
            //var s = students.All(x => x.Fees > 1000);   // AND 
            //var s = students.Single(x => x.Id == 2);
            //var s = students.SingleOrDefault(x => x.Id == 2);
            //var s = students.First(x => x.Id == 1);
            //var s = students.FirstOrDefault(x => x.Id == 1);
            //var s = students.Where(x => x.Fees > 3000).OrderByDescending(x => x.Id).Select(x=> new { Id = x.Id, Name=x.Name }); // Method chaining
            //var s = from c in students where c.Fees > 3000 select new { Id = c.Id, Name = c.Name }; // SQL syntax

            //var s = students.GroupBy(x => x.Course).Select(g => new { CourseName = g.Key, Count = g.Count() }); //Group By
            //var s = students.Where(x=>x.Course != "Computer Science").GroupBy(x => x.Course).Select(g => new { CourseName = g.Key, Count = g.Count() }).OrderByDescending(g => g.Count);//OrderByDescending
            var s = students.GroupBy(x => x.Course).Select(g => new { CourseName = g.Key, Count = g.Count() }).Where(x=>x.Count>2).OrderByDescending(g => g.Count);//where working as Having

            return Ok(s);
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int? id)
        {
            var s = students.FirstOrDefault(s => s.Id == id);
            return Ok(s);
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            student.Id = students.Count == 0 ? 1 : students.Max(s => s.Id) + 1;
            students.Add(student);
            return Ok(student);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int? id, Student student)
        {
            var existingStudent = students.FirstOrDefault(s => s.Id == id);
            if (existingStudent == null)
            {
                return NotFound("Student not found");
            }

            existingStudent.Name = student.Name;
            existingStudent.Course = student.Course;
            existingStudent.Fees = student.Fees;

            return Ok(existingStudent);
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int ? id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if(student == null)
            {
                return NotFound("Student not found");
            }
            students.Remove(student);
            return Ok("Student deleted successfully");
        }

        [HttpPatch("{id}")]
        public IActionResult PatchStudent(int ? id, Student s)
        {
            var existingStudent = students.FirstOrDefault(s => s.Id == id);

            if(existingStudent == null)
            {
                return NotFound("Student not found");
            }

            existingStudent.Name = s.Name ?? existingStudent.Name;
            return Ok("Student updated successfully");
        }
    }
}
