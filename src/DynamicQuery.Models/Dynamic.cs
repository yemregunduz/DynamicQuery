namespace DynamicQuery.Models;
public class Dynamic
{
    public int SortOrder { get; set; }
    public Dictionary<string, List<Filter>> Filters { get; set; }
    public List<Sort> MultiSortMeta { get; set; }
    public string? GlobalFilter { get; set; }

    public Dynamic() { }

    public Dynamic(int sortOrder, Dictionary<string, List<Filter>> filters, List<Sort> multiSortMeta, string globalFilter)
    {
        SortOrder = sortOrder;
        Filters = filters;
        MultiSortMeta = multiSortMeta;
        GlobalFilter = globalFilter;
    }
}
