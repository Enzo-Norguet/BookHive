using Ardalis.Specification;
using BookHive.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHive.Specifications.Reviews;

public sealed class GetReviewsByBookIdSpec : SingleResultSpecification<Review>
{
    public  GetReviewsByBookIdSpec(int bookId)
    {
        Query
            .Where(x => x.Id == bookId);
    }
}