using BookHive.DTO.Author;
using BookHive.Repositories;
using FastEndpoints;

namespace BookHive.Endpoints.Authors;

public class GetAllAuthorEndpoint(AuthorsRepository authorsRepository) : EndpointWithoutRequest<List<GetAuthorDto>>
{
    public override void Configure()
    {
        Get("/authors");
        AllowAnonymous();

    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        await Send.OkAsync(await authorsRepository.ProjectToListAsync<GetAuthorDto>(ct),ct);
    }
}