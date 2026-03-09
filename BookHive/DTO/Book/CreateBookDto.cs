using BookHive.DTO.Author;

namespace BookHive.DTO.Book;

public class CreateBookDto
{
    public string? Title { get; set; }
    public string? ISBN { get; set; }
    public string? Summary { get; set; }
    public int PageCount { get; set; }
    public DateOnly PublishedDate { get; set; }
    public string? Genre { get; set; }

    public int AuthorId { get; set; }
}   