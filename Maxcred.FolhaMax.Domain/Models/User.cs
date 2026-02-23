namespace Maxcred.FolhaMax.Domain.Models;

public class User : Base
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string TaxId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}