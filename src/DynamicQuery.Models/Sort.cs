namespace DynamicQuery.Models;

/// <summary>
/// Represents a sorting option for a query.
/// </summary>
public class Sort
{
    /// <summary>
    /// The name of the field to sort by.
    /// </summary>
    public string Field { get; set; }

    /// <summary>
    /// The sort order (1 for ascending, -1 for descending).
    /// </summary>
    public int Order { get; set; }

    public Sort() { }

    public Sort(string field, int order)
    {
        Field = field;
        Order = order;
    }
}