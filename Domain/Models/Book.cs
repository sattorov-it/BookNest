using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models;

public class Book
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = null!;

    public int PublishedYear { get; set; }

    [Range(0, 10000)]
    public int TotalCopies { get; set; } = 1;

    [ForeignKey("Author")]
    public int AuthorId { get; set; }

    public Author Author { get; set; } = null!;

    [ForeignKey("Genre")]
    public int GenreId { get; set; }

    public Genre Genre { get; set; } = null!;
}