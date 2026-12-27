using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;
using QuranSchool.Domain.Entities;
using QuranSchool.Domain.Errors;

namespace QuranSchool.Application.Features.Submissions.Create;

public sealed class CreateSubmissionCommandHandler : IRequestHandler<CreateSubmissionCommand, Result<Guid>>
{
    private readonly ISubmissionRepository _submissionRepository;
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly IStoredFileRepository _fileRepository;

    public CreateSubmissionCommandHandler(
        ISubmissionRepository submissionRepository,
        IAssignmentRepository assignmentRepository,
        IEnrollmentRepository enrollmentRepository,
        IStoredFileRepository fileRepository)
    {
        _submissionRepository = submissionRepository;
        _assignmentRepository = assignmentRepository;
        _enrollmentRepository = enrollmentRepository;
        _fileRepository = fileRepository;
    }

    public async Task<Result<Guid>> Handle(CreateSubmissionCommand request, CancellationToken cancellationToken)
    {
        var assignment = await _assignmentRepository.GetByIdAsync(request.AssignmentId, cancellationToken);
        if (assignment?.Allocation is null)
        {
            return Result<Guid>.Failure(DomainErrors.Assignment.NotFound);
        }

        if (!await _enrollmentRepository.ExistsAsync(request.StudentId, assignment.Allocation.ClassId, cancellationToken))
        {
            return Result<Guid>.Failure(DomainErrors.Submission.NotEnrolled);
        }

        if (assignment.DueDate < DateOnly.FromDateTime(DateTime.UtcNow))
        {
            return Result<Guid>.Failure(DomainErrors.Assignment.PastDueDate);
        }

        if (await _submissionRepository.ExistsAsync(request.StudentId, request.AssignmentId, cancellationToken))
        {
            return Result<Guid>.Failure(DomainErrors.Submission.AlreadySubmitted);
        }

        var files = new List<StoredFile>();
        var fileIds = (request.FileIds ?? []).Distinct().ToList();
        if (fileIds.Count > 0)
        {
            files = await _fileRepository.GetUnusedAsync(fileIds, request.StudentId, cancellationToken);
            if (files.Count != fileIds.Count)
            {
                return Result<Guid>.Failure(DomainErrors.Submission.InvalidFiles);
            }
        }

        var submissionResult = Submission.Create(
            request.AssignmentId,
            request.StudentId,
            request.AnswerTitle,
            request.AnswerText,
            request.AnswerFormat,
            files);

        if (submissionResult.IsFailure)
        {
            return Result<Guid>.Failure(submissionResult.Error);
        }

        var submission = submissionResult.Value;

        await _submissionRepository.AddAsync(submission, cancellationToken);

        return submission.Id;
    }
}
