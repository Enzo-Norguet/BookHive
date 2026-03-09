namespace BookHive.DTO.Loan;

public class CreateLoanDto
{
    
    public int BookId { get; set; }
    public int MemberId { get; set; }
    
    public DateOnly LoanDate { get; set; }
    public DateOnly DueDate { get; set; }
    
}