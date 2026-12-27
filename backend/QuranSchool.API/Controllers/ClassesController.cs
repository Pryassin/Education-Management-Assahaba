using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuranSchool.API.Abstractions;
using QuranSchool.Application.Features.Classes.Create;
using QuranSchool.Application.Abstractions.Authentication;
using QuranSchool.Application.Features.Classes.GetAll;
using QuranSchool.Application.Features.Classes.GetMy;

namespace QuranSchool.API.Controllers;

[Authorize]
[Route(ApiRoutes.Classes.BaseRoute)]
public class ClassesController : ApiController
{
    private readonly ISender _sender;
    private readonly IUserContext _userContext;

    public ClassesController(ISender sender, IUserContext userContext)
    {
        _sender = sender;
        _userContext = userContext;
    }

    /// <summary>
    /// Creates a new academic class.
    /// </summary>
    /// <param name="command">The class details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created class ID.</returns>
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateClassCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Retrieves all academic classes.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of classes.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<ClassResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetAllClassesQuery(), cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Retrieves the classes of the authenticated student, with their subjects and teachers.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of classes.</returns>
    [Authorize(Roles = RoleNames.Student)]
    [HttpGet(ApiRoutes.Classes.My)]
    [ProducesResponseType(typeof(List<StudentClassResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyClasses(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetMyClassesQuery(_userContext.UserId), cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Updates a class details.
    /// </summary>
    /// <param name="classId">The ID of the class to update.</param>
    /// <param name="request">The update details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Success if the update was performed.</returns>
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{classId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid classId, [FromBody] UpdateClassRequest request, CancellationToken cancellationToken)
    {
        var command = new Application.Features.Classes.Update.UpdateClassCommand(classId, request.Name);
        var result = await _sender.Send(command, cancellationToken);
        return HandleResult(result);
    }

    /// <summary>
    /// Deletes a class.
    /// </summary>
    /// <param name="classId">The ID of the class to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Success if the deletion was performed.</returns>
    [Authorize(Roles = RoleNames.Admin)]
    [HttpDelete("{classId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid classId, CancellationToken cancellationToken)
    {
        var command = new Application.Features.Classes.Delete.DeleteClassCommand(classId);
        var result = await _sender.Send(command, cancellationToken);
        return HandleResult(result);
    }
}

public record UpdateClassRequest(string Name);
