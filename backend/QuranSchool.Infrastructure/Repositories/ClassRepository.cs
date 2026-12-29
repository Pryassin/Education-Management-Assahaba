using Microsoft.EntityFrameworkCore;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Application.Features.Classes.GetMy;
using QuranSchool.Domain.Entities;
using QuranSchool.Infrastructure.Persistence;

namespace QuranSchool.Infrastructure.Repositories;

public class ClassRepository : IClassRepository
{
    private readonly ApplicationDbContext _dbContext;

    public ClassRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Class?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Classes.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<List<Class>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Classes.ToListAsync(cancellationToken);
    }

    public async Task<List<StudentClassResponse>> GetForStudentAsync(Guid studentId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Classes
            .Where(c => _dbContext.Enrollments.Any(e => e.StudentId == studentId && e.ClassId == c.Id))
            .OrderBy(c => c.Name)
            .Select(c => new StudentClassResponse(
                c.Id,
                c.Name,
                _dbContext.Allocations
                    .Where(a => a.ClassId == c.Id)
                    .OrderBy(a => a.Subject!.Name)
                    .Select(a => new CourseResponse(
                        a.Id,
                        a.Subject!.Name,
                        a.Subject.Description,
                        a.Teacher!.FullName,
                        a.Teacher.PhotoId))
                    .ToList()))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Class @class, CancellationToken cancellationToken = default)
    {
        await _dbContext.Classes.AddAsync(@class, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Classes.AnyAsync(c => c.Name == name, cancellationToken);
    }

    public async Task UpdateAsync(Class @class, CancellationToken cancellationToken = default)
    {
        _dbContext.Classes.Update(@class);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Class @class, CancellationToken cancellationToken = default)
    {
        _dbContext.Classes.Remove(@class);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
