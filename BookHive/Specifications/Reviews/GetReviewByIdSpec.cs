using Ardalis.Specification;
using BookHive.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHive.Specifications.Reviews;

public sealed class GetReviewByIdSpec : SingleResultSpecification<Review>
{
    public  GetReviewByIdSpec(int? reviewId)
    {
        Query
            .Where(x => x.Id == reviewId);
    }
}