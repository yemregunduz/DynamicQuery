using System.Text.Json.Serialization;

namespace DynamicQuery.Models;
/// <summary>
/// Represents a filter that can be applied to a query for a specific property.
/// </summary>
public class Filter
{
    /// <summary>
    /// The value to filter by.
    /// </summary>
    public object Value { get; set; }

    /// <summary>
    /// The match mode to use for filtering (e.g., StartsWith, Contains, Equals).
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MatchMode MatchMode { get; set; }

    /// <summary>
    /// The logical operator used to combine multiple filters within the same field (e.g., AND, OR).
    /// Filters across different fields are always combined using AND.
    /// </summary>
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
