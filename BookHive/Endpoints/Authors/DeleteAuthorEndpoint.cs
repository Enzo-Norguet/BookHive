using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using BookHive.Models;
using BookHive.Repositories;
using BookHive.Specifications.Authors;

namespace BookHive.Endpoints.Authors;

public class DeleteAuthorRequest
{
    public int Id { get; set; }
}

public class DeleteAuthorEndpoint(AuthorsRepository authorsRepository) : Endpoint<DeleteAuthorRequest>
{
    public override void Configure()
    {
        Delete("/authors/{@Id}", x => new {x.Id});
        AllowAnonymous();
    }
    
    public override async Task HandleAsync(DeleteAuthorRequest req, CancellationToken ct)
    {
        Author? author = await authorsRepository.FirstOrDefaultAsync(new GetAuthorByIdSpec(req.Id), ct);

        if (author == null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }
        
        await  authorsRepository.DeleteAsync(author, ct);
        
        await Send.NoContentAsync(ct);
    }
}