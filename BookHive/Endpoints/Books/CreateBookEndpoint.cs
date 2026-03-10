using BookHive.DTO.Book;
using BookHive.Models;
using BookHive.Repositories;
using FastEndpoints;

namespace BookHive.Endpoints.Books;

public class CreateBookEndpoint(
    BooksRepository booksRepository,
    AutoMapper.IMapper mapper) : Endpoint<CreateBookDto>
{
    public override void Configure()
    {
        Post("/books");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateBookDto req, CancellationToken ct)
    {
        Book book = mapper.Map<Book>(req);

        await booksRepository.AddAsync(book, ct);

        await Send.NoContentAsync(ct);

    }
}