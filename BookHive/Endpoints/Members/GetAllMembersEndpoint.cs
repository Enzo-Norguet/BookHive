using BookHive.DTO.Member;
using BookHive.Repositories;
using FastEndpoints;

namespace BookHive.Endpoints.Members;

public class GetAllMemberEndpoint(MembersRepository membersRepository) : EndpointWithoutRequest<List<GetMemberDto>>
{
    public override void Configure()
    {
        Get("/members");
        AllowAnonymous();

    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        await Send.OkAsync(await membersRepository.ProjectToListAsync<GetMemberDto>(ct),ct);
    }
}