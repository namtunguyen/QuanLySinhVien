using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Entities;

namespace QuanLySinhVien.BLL;

public class StudentService
{
    private const double DiemDat = 5;
    private readonly StudentRepository _repository = new();

    public Task<List<Student>> GetAllAsync() => _repository.GetAllAsync();

    public Task<List<Student>> GetPassedAsync() => _repository.GetByMinGradeAsync(DiemDat);

    public Task AddAsync(string fullName, double grade)
    {
        Validate(fullName, grade);
        return _repository.AddAsync(new Student { FullName = fullName.Trim(), Grade = grade });
    }

    public Task UpdateAsync(int id, string fullName, double grade)
    {
        Validate(fullName, grade);
        return _repository.UpdateAsync(id, fullName.Trim(), grade);
    }

    public Task DeleteAsync(int id) => _repository.DeleteAsync(id);

    private static void Validate(string fullName, double grade)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Vui lòng nhập họ tên!");
        if (!(grade >= 0 && grade <= 10))
            throw new ArgumentException("Điểm phải từ 0 đến 10!");
    }
}
