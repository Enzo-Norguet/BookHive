using BookHive.DTO.Book;
using BookHive.Models;
using BookHive.Repositories;
using BookHive.Specifications.Books;
using FastEndpoints;

namespace BookHive.Endpoints.Books;

public class GetBookRequest
{
    public int Id { get; set; }
}

public class GetBookEndpoint(
    BooksRepository booksRepository,
    AutoMapper.IMapper mapper) : Endpoint<GetBookRequest, GetBookDetailsDto>
{
    public override void Configure()
    {
        Get("/books/{@id}",x => new{x.Id});
        AllowAnonymous();

    }

    public override async Task HandleAsync(GetBookRequest req, CancellationToken ct)
    {
        Book? book = await booksRepository.SingleOrDefaultAsync(new GetBookByIdSpec(req.Id), ct);

        if (book == null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(mapper.Map<GetBookDetailsDto>(book), ct);
    }
}