using Microsoft.AspNetCore.Mvc;
using StudentPortal.Web.Data;
using StudentPortal.Web.Models;
using StudentPortal.Web.Models.Entities;
using StudentPortal.Web.Service;

namespace StudentPortal.Web.Controllers;

public class StudentController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IStudentService _studentService;

    public StudentController(ApplicationDbContext dbContext, IStudentService studentService)
    {
        _dbContext = dbContext;
        _studentService = studentService;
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
        await _dbContext.Students.AddAsync(student);
        await _dbContext.SaveChangesAsync();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var list = await _studentService.GetAllStudents();
        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var student = await _dbContext.Students.FindAsync(id);
        return View(student);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Student student)
    {
        await _studentService.EditStudent(student);
        return RedirectToAction("List", "Student");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Student student)
    {
        var existStudent = await _dbContext.Students.FindAsync(student.Id);

        if (existStudent is not null)
        {
            _dbContext.Students.Remove(existStudent);
            await _dbContext.SaveChangesAsync();
        }

        return RedirectToAction("List", "Student");
    }
}