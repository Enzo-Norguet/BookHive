using BookHive.DTO.Member;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using BookHive.Models;
using BookHive.Repositories;
using BookHive.Specifications.Members;

namespace BookHive.Endpoints.Members;

public class UpdateMemberEndpoint(
    MembersRepository membersRepository,
    AutoMapper.IMapper mapper) : Endpoint<UpdateMemberDto, GetMemberDto>
{
    public override void Configure()
    {
        Put("/members/{@Id}", x => new {x.Id});
        AllowAnonymous();
    }

    public override async Task HandleAsync(UpdateMemberDto req, CancellationToken ct)
    {
        Member? member = await membersRepository.FirstOrDefaultAsync(new GetMemberByIdSpec(req.Id), ct);
        
        if (member == null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }
        
        mapper.Map(req, member);
        
        await membersRepository.UpdateAsync(member, ct);
        
        await Send.OkAsync(mapper.Map<GetMemberDto>(member), ct);
    }
}