using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using StudentPortal.Web.Models.Entities;
using StudentPortal.Web.Repository;

namespace StudentPortal.Web.Service;

public class StudentServiceImpl:IStudentService
{
    private readonly IStudentRepository _repository;

    public StudentServiceImpl(IStudentRepository repository)
    {
        _repository = repository;
    }
    public async Task<List<Student>> GetAllStudents()
    {
        var list = await _repository.GetAllStudents();
        return list;
    }

    public async Task<bool>EditStudent(Student student)
    {
        var existingStudent = await _repository.Update(student);
        return existingStudent != null;
    }

    public async Task AddStudent(Student student)
    {
        await _repository.Add(student);
    }

    public async Task<bool> DeleteStudent(Guid id)
    {
        return await _repository.Delete(id);
    }
}