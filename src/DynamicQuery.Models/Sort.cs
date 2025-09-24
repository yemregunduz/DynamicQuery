namespace DynamicQuery.Models;
public class Sort
{
    public string Field { get; set; }
    public int Order { get; set; }

    public Sort() { }

    public Sort(string field, int order)
    {
        Field = field;
        Order = order;
    }
}
