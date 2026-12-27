using MediatR;
using QuranSchool.Application.Abstractions.Persistence;
using QuranSchool.Domain.Abstractions;

namespace QuranSchool.Application.Features.Classes.GetMy;

public sealed class GetMyClassesQueryHandler : IRequestHandler<GetMyClassesQuery, Result<List<StudentClassResponse>>>
{
    private readonly IClassRepository _classRepository;

    public GetMyClassesQueryHandler(IClassRepository classRepository)
    {
        _classRepository = classRepository;
    }

    public async Task<Result<List<StudentClassResponse>>> Handle(GetMyClassesQuery request, CancellationToken cancellationToken)
    {
        return await _classRepository.GetForStudentAsync(request.StudentId, cancellationToken);
    }
}
