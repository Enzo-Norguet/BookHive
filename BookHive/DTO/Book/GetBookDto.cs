namespace BookHive.DTO.Book;

public class GetBookDto
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public DateOnly PublishedDate { get; set; }
    public string? Genre { get; set; }


}