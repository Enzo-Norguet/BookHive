using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using BookHive.Models;
using BookHive.Repositories;
using BookHive.Specifications.Reviews;

namespace BookHive.Endpoints.Reviews;

public class DeleteReviewRequest
{
    public int Id { get; set; }
}

public class DeleteReviewEndpoint(ReviewsRepository reviewsRepository) : Endpoint<DeleteReviewRequest>
{
    public override void Configure()
    {
        Delete("/reviews/{@id}", x => new {x.Id});
        AllowAnonymous();
    }
    
    public override async Task HandleAsync(DeleteReviewRequest req, CancellationToken ct)
    {
        Review? review = await reviewsRepository.FirstOrDefaultAsync(new GetReviewByIdSpec(req.Id), ct);

        if (review == null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }
        
        await  reviewsRepository.DeleteAsync(review, ct);
        
        await Send.NoContentAsync(ct);
    }
}