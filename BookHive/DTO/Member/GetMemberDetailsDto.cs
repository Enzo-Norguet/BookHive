using BookHive.DTO.Loan;
using BookHive.DTO.Review;

namespace BookHive.DTO.Member;

public class GetMemberDetailsDto
{
    public int Id { get; set; }
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateOnly MembershipDate { get; set; }
    public bool IsActive { get; set; }

    public List<GetLoanDto>? Loans { get; set; }
    public List<GetReviewDto>? Reviews { get; set; }
}