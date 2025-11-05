using Microsoft.AspNetCore.Mvc;
using StudentPortal.Web.Models;
using StudentPortal.Web.Models.Entities;
using StudentPortal.Web.Repository;
using StudentPortal.Web.Service;

namespace StudentPortal.Web.Controllers;

public class StudentController : Controller
{
    private readonly IStudentService _studentService;
    private readonly IStudentRepository _studentRepository;

    public StudentController(IStudentService studentService,IStudentRepository studentRepository)
    {
        _studentService = studentService;
        _studentRepository = studentRepository;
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
        await _studentService.AddStudent(student);
        return RedirectToAction("List", "Student");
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
        var student = await _studentRepository.GetStudentById(id);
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
        var success = await _studentService.DeleteStudent(student.Id);
        if (!success)
        {
            ViewBag.ErrorMessage = "Delete failed";
            var list = await _studentService.GetAllStudents();
            return View("List", list);
        }

        return RedirectToAction("List", "Student");
    }
}