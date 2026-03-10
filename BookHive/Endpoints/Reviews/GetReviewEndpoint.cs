using BookHive.DTO.Review;
using BookHive.Models;
using BookHive.Repositories;
using BookHive.Specifications.Reviews;
using FastEndpoints;

namespace BookHive.Endpoints.Reviews;

public class GetReviewRequest
{
    public int BookId { get; set; }
}

public class GetReviewEndpoint(
    ReviewsRepository reviewsRepository) : Endpoint<GetReviewRequest, List<GetReviewDto>>
{
    public override void Configure()
    {
        Get("/reviews/{@id}",x => new{x.BookId});
        AllowAnonymous();

    }

    public override async Task HandleAsync(GetReviewRequest req, CancellationToken ct)
    {


        await Send.OkAsync(
            await reviewsRepository.ProjectToListAsync<GetReviewDto>(new GetReviewsByBookIdSpec(req.BookId), ct), ct);
    }
}
