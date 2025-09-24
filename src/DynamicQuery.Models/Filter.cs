using System.Text.Json.Serialization;

namespace DynamicQuery.Models;
public class Filter
{
    public object Value { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MatchMode MatchMode { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public FilterOperator Operator { get; set; }

    public Filter() { }

    public Filter(object value, MatchMode matchMode, FilterOperator filterOperator)
    {
        Value = value;
        MatchMode = matchMode;
        Operator = filterOperator;
    }
}
