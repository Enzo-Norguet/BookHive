using BookHive.DTO.Book;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using BookHive.Models;
using BookHive.Repositories;
using BookHive.Specifications.Books;

namespace BookHive.Endpoints.Books;

public class UpdateBookEndpoint(
    BooksRepository booksRepository,
    AutoMapper.IMapper mapper) : Endpoint<UpdateBookDto, GetBookDto>
{
    public override void Configure()
    {
        Put("/books/{@Id}", x => new {x.Id});
        AllowAnonymous();
    }

    public override async Task HandleAsync(UpdateBookDto req, CancellationToken ct)
    {
        Book? book = await booksRepository.FirstOrDefaultAsync(new GetBookByIdSpec(req.Id), ct);
        
        if (book == null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }
        
        mapper.Map(req, book);
        
        await booksRepository.UpdateAsync(book, ct);
        
        await Send.OkAsync(mapper.Map<GetBookDto>(book), ct);
    }
}