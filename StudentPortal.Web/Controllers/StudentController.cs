using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Web.Data;
using StudentPortal.Web.Models;
using StudentPortal.Web.Models.Entities;

namespace StudentPortal.Web.Controllers;

public class StudentController : Controller
{
    private readonly ApplicationDbContext dbContext;
    public StudentController(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    [HttpGet]
    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddStudentViewModel viewModel)
    {
        var student = new Student
        {
            Name = viewModel.Name,
            Email = viewModel.Email,
            Phone = viewModel.Phone,
            Subscribed = viewModel.Subscribed,
        };
        await dbContext.Students.AddAsync(student);
        await dbContext.SaveChangesAsync();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var students = await dbContext.Students.ToListAsync();
        return View(students);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var student = await dbContext.Students.FindAsync(id);
        return View(student);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Student student)
    {
        var existingStudent = await dbContext.Students.FindAsync(student.Id);

        if (existingStudent is not null)
        {
            existingStudent.Name = student.Name;
            existingStudent.Email = student.Email;
            existingStudent.Phone = student.Phone;
            existingStudent.Subscribed = student.Subscribed;

            await dbContext.SaveChangesAsync();
        }
        
        return RedirectToAction("List", "Student");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Student student)
    {
        var existStudent = await dbContext.Students.FindAsync(student.Id);
        //is this program stop here??
        if (existStudent is not null)
        {
             dbContext.Students.Remove(existStudent);
             await dbContext.SaveChangesAsync();
        }
        return RedirectToAction("List", "Student");
    }
    
}






