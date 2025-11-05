using Microsoft.EntityFrameworkCore;
using StudentPortal.Web.Data;
using StudentPortal.Web.Models.Entities;

namespace StudentPortal.Web.Repository;

public class StudentRepositoryImpl : IStudentRepository
{

    private readonly ApplicationDbContext _context;
    public StudentRepositoryImpl(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<List<Student>> GetAllStudents()
    {
        var allStudent= await _context.Students.ToListAsync();
        return allStudent;
    }

    public async Task<Student?> GetStudentById(Guid id)
    {
        var student= await _context.Students.FindAsync(id);
        return student;
    }

    public async Task<Student> Add(Student student)
    {
        Student newStudent = new Student();
        newStudent.Id = student.Id;
        newStudent.Name = student.Name;
        newStudent.Email = student.Email;
        newStudent.Phone = student.Phone;
        newStudent.Subscribed = student.Subscribed;

        await _context.Students.AddAsync(newStudent);
        await _context.SaveChangesAsync();
        return newStudent;
    }

    public async Task<Student?> Update(Student student)
    {
        var existingStudent = await _context.Students.FindAsync(student.Id);
        if (existingStudent is not null)
        {
            existingStudent.Name = student.Name;
            existingStudent.Email = student.Email;
            existingStudent.Phone = student.Phone;
            existingStudent.Subscribed = student.Subscribed;
            await _context.SaveChangesAsync();
        }
        return existingStudent;
    }

    public async Task<bool> Delete(Guid id)
    {
        var existStudent = await _context.Students.FindAsync(id);
        if (existStudent is null) return false;
        _context.Students.Remove(existStudent);
        await _context.SaveChangesAsync();
        return true;
    }
}