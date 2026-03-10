using BookHive.DTO.Review;
using BookHive.Models;
using BookHive.Repositories;
using FastEndpoints;

namespace BookHive.Endpoints.Reviews;

public class CreateReviewEndpoint(
    ReviewsRepository reviewsRepository,
    AutoMapper.IMapper mapper) : Endpoint<CreateReviewDto>
{
    public override void Configure()
    {
        Post("/books/{@bookId}/reviews", x => new {x.BookId});
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateReviewDto req, CancellationToken ct)
    {
        Review review = mapper.Map<Review>(req);

        await reviewsRepository.AddAsync(review, ct);

        await Send.NoContentAsync(ct);

    }
}