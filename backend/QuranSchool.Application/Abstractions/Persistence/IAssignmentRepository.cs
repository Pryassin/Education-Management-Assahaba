using QuranSchool.Application.Features.Assignments.GetMy;
using QuranSchool.Application.Features.Assignments.GetTeaching;
using QuranSchool.Domain.Entities;

namespace QuranSchool.Application.Abstractions.Persistence;

public interface IAssignmentRepository
{
    Task<Assignment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<AssignmentResponse>> GetForStudentAsync(Guid studentId, CancellationToken cancellationToken = default);
    /// <summary>What the teacher gave to all of their groups, the newest first.</summary>
    Task<List<TeachingAssignmentResponse>> GetForTeacherAsync(Guid teacherId, CancellationToken cancellationToken = default);
    Task<List<Assignment>> GetByClassIdAsync(Guid classId, CancellationToken cancellationToken = default);
    Task<List<Assignment>> GetByAllocationIdAsync(Guid allocationId, CancellationToken cancellationToken = default);
    Task AddAsync(Assignment assignment, CancellationToken cancellationToken = default);
    Task UpdateAsync(Assignment assignment, CancellationToken cancellationToken = default);
    Task DeleteAsync(Assignment assignment, CancellationToken cancellationToken = default);
}
