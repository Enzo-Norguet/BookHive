using BookHive.DTO.Author;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using BookHive.Models;
using BookHive.Repositories;
using BookHive.Specifications.Authors;

namespace BookHive.Endpoints.Authors;

public class UpdateAuthorEndpoint(
    AuthorsRepository authorsRepository,
    AutoMapper.IMapper mapper) : Endpoint<UpdateAuthorDto, GetAuthorDto>
{
    public override void Configure()
    {
        Put("/authors/{@Id}", x => new {x.Id});
        AllowAnonymous();
    }

    public override async Task HandleAsync(UpdateAuthorDto req, CancellationToken ct)
    {
        Author? author = await authorsRepository.FirstOrDefaultAsync(new GetAuthorByIdSpec(req.Id), ct);
        
        if (author == null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }
        
        mapper.Map(req, author);
        
        await authorsRepository.UpdateAsync(author, ct);
        
        await Send.OkAsync(mapper.Map<GetAuthorDto>(author), ct);
    }
}