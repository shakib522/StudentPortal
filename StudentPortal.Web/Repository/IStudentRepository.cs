using StudentPortal.Web.Models.Entities;

namespace StudentPortal.Web.Repository;

public interface IStudentRepository
{
    Task<List<Student>> GetAllStudents();
    Task<Student?> GetStudentById(Guid id);
    Task<Student> Add(Student student);
    Task<Student?> Update(Student student);
    Task<bool> Delete(Guid id);
    
}