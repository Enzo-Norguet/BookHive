using Ardalis.Specification;
using BookHive.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHive.Specifications.Members;

public sealed class GetMemberByIdSpec : SingleResultSpecification<Member>
{
    public  GetMemberByIdSpec(int? memberId)
    {
        Query
            .Where(x => x.Id == memberId);
    }
}