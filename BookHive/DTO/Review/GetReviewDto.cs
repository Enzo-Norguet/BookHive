using BookHive.DTO.Book;
using BookHive.DTO.Member;

namespace BookHive.DTO.Review;

public class GetReviewDto
{
    public int Id { get; set; }
    
    public int BookId { get; set; }
    public int MemberId { get; set; }
    
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public GetBookDto? Book { get; set; }
    public GetMemberDto? Member { get; set; }
}