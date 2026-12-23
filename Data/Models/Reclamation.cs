namespace Data.Models;

/// <summary>
/// Represents a claim submitted by a user.
/// </summary>
public class Reclamation
{
    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    public int ID { get; set; }

    /// <summary>
    /// Gets or sets the date.
    /// </summary>
    public DateTime Date { get; set; } = DateTime.Now;

    /// <summary>
    /// Gets or sets the user name.
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description.
    /// </summary>
    public string Description { get; set; } = string.Empty;
}
