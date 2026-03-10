using BookHive.DTO.Author;
using BookHive.Models;
using BookHive.Repositories;
using BookHive.Specifications.Authors;
using FastEndpoints;

namespace BookHive.Endpoints.Authors;

public class GetAuthorRequest
{
    public int Id { get; set; }
}

public class GetAuthorEndpoint(
    AuthorsRepository authorsRepository,
    AutoMapper.IMapper mapper) : Endpoint<GetAuthorRequest, GetAuthorDetailsDto>
{
    public override void Configure()
    {
        Get("/authors/{@id}",x => new{x.Id});
        AllowAnonymous();

    }

    public override async Task HandleAsync(GetAuthorRequest req, CancellationToken ct)
    {
        Author? author = await authorsRepository.SingleOrDefaultAsync(new GetAuthorByIdSpec(req.Id), ct);

        if (author == null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(mapper.Map<GetAuthorDetailsDto>(author), ct);
    }
}