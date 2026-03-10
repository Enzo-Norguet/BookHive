using Ardalis.Specification;
using BookHive.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHive.Specifications.Books;

public sealed class GetBookByIdSpec : SingleResultSpecification<Book>
{
    public  GetBookByIdSpec(int? bookId)
    {
        Query
            .Where(x => x.Id == bookId);
    }
}