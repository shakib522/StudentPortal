using StudentPortal.Web.Models.Entities;

namespace StudentPortal.Web.Service;

public interface IStudentService
{
    Task<List<Student>> GetAllStudents();
    Task<bool>EditStudent(Student student);
    Task AddStudent(Student student);
    Task<bool> DeleteStudent(Guid id);
}