using BookHive.DTO.Member;
using BookHive.Models;
using BookHive.Repositories;
using FastEndpoints;

namespace BookHive.Endpoints.Members;

public class CreateMemberEndpoint(
    MembersRepository membersRepository,
    AutoMapper.IMapper mapper) : Endpoint<CreateMemberDto>
{
    public override void Configure()
    {
        Post("/members");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateMemberDto req, CancellationToken ct)
    {
        Member member = mapper.Map<Member>(req);

        await membersRepository.AddAsync(member, ct);

        await Send.NoContentAsync(ct);

    }
}