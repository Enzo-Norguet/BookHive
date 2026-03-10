using Ardalis.Specification;
using BookHive.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHive.Specifications.Authors;

public sealed class GetAuthorByIdSpec : SingleResultSpecification<Author>
{
    public  GetAuthorByIdSpec(int? authorId)
    {
        Query
        .Where(x => x.Id == authorId);
    }
}

    