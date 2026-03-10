using BookHive.DTO.Member;
using BookHive.Models;
using BookHive.Repositories;
using BookHive.Specifications.Members;
using FastEndpoints;

namespace BookHive.Endpoints.Members;

public class GetMemberRequest
{
    public int Id { get; set; }
}

public class GetMemberEndpoint(
    MembersRepository membersRepository,
    AutoMapper.IMapper mapper) : Endpoint<GetMemberRequest, GetMemberDetailsDto>
{
    public override void Configure()
    {
        Get("/members/{@id}",x => new{x.Id});
        AllowAnonymous();

    }

    public override async Task HandleAsync(GetMemberRequest req, CancellationToken ct)
    {
        Member? member = await membersRepository.SingleOrDefaultAsync(new GetMemberByIdSpec(req.Id), ct);

        if (member == null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(mapper.Map<GetMemberDetailsDto>(member), ct);
    }
}