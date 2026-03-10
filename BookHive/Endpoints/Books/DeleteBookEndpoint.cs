using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using BookHive.Models;
using BookHive.Repositories;
using BookHive.Specifications.Books;

namespace BookHive.Endpoints.Books;

public class DeleteBookRequest
{
    public int Id { get; set; }
}

public class DeleteBookEndpoint(BooksRepository booksRepository) : Endpoint<DeleteBookRequest>
{
    public override void Configure()
    {
        Delete("/books/{@Id}", x => new {x.Id});
        AllowAnonymous();
    }
    
    public override async Task HandleAsync(DeleteBookRequest req, CancellationToken ct)
    {
        Book? book = await booksRepository.FirstOrDefaultAsync(new GetBookByIdSpec(req.Id), ct);

        if (book == null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }
        
        await  booksRepository.DeleteAsync(book, ct);
        
        await Send.NoContentAsync(ct);
    }
}