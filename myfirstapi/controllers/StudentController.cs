using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myfirstapi.Data;
using myfirstapi.Models;

namespace myfirstapi.controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IEnumerable<Student>> GetStudents()
        {
            var students = await _context.Students.AsNoTracking().ToListAsync();
            return students;
        }

        [HttpPost]

        public async Task<IActionResult> Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _context.Students.AddAsync(student);

            var result = await _context.SaveChangesAsync();

            if(result > 0)
            {
                return Ok();
            }
            return BadRequest();
        }

        // [HttpGet]
        // public string justChecking()
        // {
        //     return "This is coming from our API controller";
        // }
        public List<string> studentList = new();

        // public StudentController()
        // {
        //     studentList.Add("Jacob");
        //     studentList.Add("Ken");
        //     studentList.Add("Isaiah");
        // }
        //CRUD Functions
        //C reate --> POST
        [HttpPost]
        [Route("AddStudent/{studentToAdd}")]
        public List<string> AddToStudentList(string studentToAdd)
        {
            studentList.Add(studentToAdd);
            return studentList;
        }

        //R ead --> GET
        [HttpGet]
        [Route("FetchStudentList")]
        public List<string> getStudents()
        {
            return studentList;
        }
        //U pdate --> PUT
        [HttpPut]
        [Route("EditStudent/{studentToEdit}/{newStudentName}")]
        public List<string> EditStudentFromList(string studentToEdit, string newStudentName)
        {
            studentList[studentList.IndexOf(studentToEdit)] = newStudentName;
            return studentList;
        }
        //D elete --> DELETE
        [HttpDelete]
        [Route("RemoveStudent/{studentToRemove}")]
        public List<string> RemoveStudentFromList(string studentToRemove)
        {
            studentList.Remove(studentToRemove);
            return studentList;
        }
    }
}