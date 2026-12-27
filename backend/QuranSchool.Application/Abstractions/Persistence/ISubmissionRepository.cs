using QuranSchool.Domain.Entities;

namespace QuranSchool.Application.Abstractions.Persistence;

public interface ISubmissionRepository
{
    Task<Submission?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Submission?> GetByStudentAndAssignmentAsync(Guid studentId, Guid assignmentId, CancellationToken cancellationToken = default);
    Task<List<Submission>> GetByAssignmentIdAsync(Guid assignmentId, CancellationToken cancellationToken = default);
    /// <summary>What was sent for all assignments of a group, the newest first.</summary>
    Task<List<Submission>> GetByAllocationIdAsync(Guid allocationId, CancellationToken cancellationToken = default);
    Task AddAsync(Submission submission, CancellationToken cancellationToken = default);
    Task UpdateAsync(Submission submission, CancellationToken cancellationToken = default);
    Task DeleteAsync(Submission submission, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid studentId, Guid assignmentId, CancellationToken cancellationToken = default);
}
