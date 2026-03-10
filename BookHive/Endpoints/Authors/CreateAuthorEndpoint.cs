using BookHive.DTO.Author;
using BookHive.Models;
using BookHive.Repositories;
using FastEndpoints;

namespace BookHive.Endpoints.Authors;

public class CreateAuthorEndpoint(
    AuthorsRepository authorsRepository,
    AutoMapper.IMapper mapper) : Endpoint<CreateAuthorDto>
{
    public override void Configure()
    {
        Post("/authors");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateAuthorDto req, CancellationToken ct)
    {
        Author author = mapper.Map<Author>(req);

        await authorsRepository.AddAsync(author, ct);

        await Send.NoContentAsync(ct);

    }
}