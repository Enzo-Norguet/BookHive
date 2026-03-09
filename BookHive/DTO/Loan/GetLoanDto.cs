using BookHive.DTO.Book;
using BookHive.DTO.Member;

namespace BookHive.DTO.Loan;

public class GetLoanDto
{
    public int Id { get; set; }
    
    public int BookId { get; set; }
    public int MemberId { get; set; }
    
    public DateOnly LoanDate { get; set; }
    public DateOnly DueDate { get; set; }
    public DateOnly? ReturnDate { get; set; }
    
    public GetBookDto? Book { get; set; }
    public GetMemberDto? Member { get; set; }
}