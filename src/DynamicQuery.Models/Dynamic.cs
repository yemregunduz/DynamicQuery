namespace DynamicQuery.Models;
/// <summary>
/// Represents dynamic query parameters including filters, sorting, and global search.
/// </summary>
public class Dynamic
{
    /// <summary>
    /// Default sort order of the query (optional).
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Dictionary of filters applied to specific fields.
    /// Key: field name, Value: list of filters for that field.
    /// </summary>
    public Dictionary<string, List<Filter>> Filters { get; set; }

    /// <summary>
    /// List of sorting instructions for multiple fields.
    /// </summary>
    public List<Sort> MultiSortMeta { get; set; }

    /// <summary>
    /// A global search string applied to all string properties.
    /// </summary>
    public string? GlobalFilter { get; set; }

    public Dynamic() 
    {
        Filters = new Dictionary<string, List<Filter>>();
        MultiSortMeta = new List<Sort>();
        GlobalFilter = null;
    }

    public Dynamic(int sortOrder, Dictionary<string, List<Filter>> filters, List<Sort> multiSortMeta, string globalFilter)
    {
        SortOrder = sortOrder;
        Filters = filters;
        MultiSortMeta = multiSortMeta;
        GlobalFilter = globalFilter;
    }
}