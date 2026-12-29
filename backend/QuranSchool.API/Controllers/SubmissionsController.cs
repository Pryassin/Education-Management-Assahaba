using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuranSchool.API.Abstractions;
using QuranSchool.Application.Abstractions.Authentication;
using QuranSchool.Application.Features.Submissions;
using QuranSchool.Application.Features.Submissions.Create;
using QuranSchool.Application.Features.Submissions.GetByAssignment;
using QuranSchool.Application.Features.Submissions.GetByGroup;
using QuranSchool.Application.Features.Submissions.Grade;

namespace QuranSchool.API.Controllers;

[Authorize]
[Route(ApiRoutes.Submissions.BaseRoute)]
public class SubmissionsController : ApiController
{
    private readonly ISender _sender;
    private readonly IUserContext _userContext;

    public SubmissionsController(ISender sender, IUserContext userContext)
    {
        _sender = sender;
        _userContext = userContext;
    }

    /// <summary>
    /// Submits an assignment for the authenticated student.
    /// </summary>
    /// <param name="request">The submission details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created submission ID.</returns>
    [Authorize(Roles = RoleNames.Student)]
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Submit([FromBody] CreateSubmissionRequest request, CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            return Unauthorized();

        if (!Guid.TryParse(userIdClaim.Value, out var userId))
            return Unauthorized();

        var command = new CreateSubmissionCommand(
            request.AssignmentId,
            userId,
            request.AnswerTitle,
            request.AnswerText,
            request.AnswerFormat,
            request.FileIds);

        var result = await _sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Retrieves what students sent for an assignment. Teachers only see their own assignments.
    /// </summary>
    /// <param name="assignmentId">The ID of the assignment.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of submissions.</returns>
    [Authorize(Roles = RoleNames.TeacherOrAdmin)]
    [HttpGet(ApiRoutes.Submissions.ByAssignment)]
    [ProducesResponseType(typeof(List<AssignmentSubmissionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByAssignment(Guid assignmentId, CancellationToken cancellationToken)
    {
        var query = new GetSubmissionsByAssignmentQuery(assignmentId);
        var result = await _sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Retrieves what the students of one of the authenticated teacher's groups sent.
    /// </summary>
    /// <param name="allocationId">The ID of the group.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of submissions, the newest first.</returns>
    [Authorize(Roles = RoleNames.Teacher)]
    [HttpGet(ApiRoutes.Submissions.ByGroup)]
    [ProducesResponseType(typeof(List<AssignmentSubmissionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByGroup(Guid allocationId, CancellationToken cancellationToken)
    {
        var query = new GetSubmissionsByGroupQuery(allocationId, _userContext.UserId);
        var result = await _sender.Send(query, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Grades a student's submission.
    /// </summary>
    /// <param name="id">The ID of the submission.</param>
    /// <param name="request">The grading details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>No content if successful.</returns>
    [Authorize(Roles = RoleNames.TeacherOrAdmin)]
    [HttpPost(ApiRoutes.Submissions.Grade)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Grade(Guid id, [FromBody] GradeSubmissionRequest request, CancellationToken cancellationToken)
    {
        var command = new GradeSubmissionCommand(id, request.Grade, request.Remarks);
        var result = await _sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Deletes a submission.
    /// </summary>
    /// <param name="submissionId">The ID of the submission to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Success if the deletion was performed.</returns>
    [Authorize] // Student (owner), Teacher, Admin
    [HttpDelete("{submissionId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid submissionId, CancellationToken cancellationToken)
    {
        var command = new Application.Features.Submissions.Delete.DeleteSubmissionCommand(submissionId);
        var result = await _sender.Send(command, cancellationToken);
        return HandleResult(result);
    }
}

public record CreateSubmissionRequest(
    Guid AssignmentId,
    string? AnswerTitle = null,
    string? AnswerText = null,
    string? AnswerFormat = null,
    List<Guid>? FileIds = null);
public record GradeSubmissionRequest(decimal Grade, string? Remarks);
