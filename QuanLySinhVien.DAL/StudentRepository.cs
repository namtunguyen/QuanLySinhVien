using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Entities;

namespace QuanLySinhVien.DAL;

public class StudentRepository
{
    public async Task<List<Student>> GetAllAsync()
    {
        using var context = new AppDbContext();
        return await context.Students.ToListAsync();
    }

    public async Task<List<Student>> GetByMinGradeAsync(double minGrade)
    {
        using var context = new AppDbContext();
        return await context.Students
            .Where(sv => sv.Grade >= minGrade)
            .OrderByDescending(sv => sv.Grade)
            .ToListAsync();
    }

    public async Task AddAsync(Student student)
    {
        using var context = new AppDbContext();
        context.Students.Add(student);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, string fullName, double grade)
    {
        using var context = new AppDbContext();
        var sv = await context.Students.FindAsync(id);
        if (sv == null) return;

        sv.FullName = fullName;
        sv.Grade = grade;
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        using var context = new AppDbContext();
        var sv = await context.Students.FindAsync(id);
        if (sv == null) return;

        context.Students.Remove(sv);
        await context.SaveChangesAsync();
    }
}
