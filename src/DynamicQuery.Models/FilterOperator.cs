namespace DynamicQuery.Models;
/// <summary>
/// Specifies how multiple filters are combined within the same field.
/// </summary>
public enum FilterOperator
{
    /// <summary>
    /// Combine filters using logical AND.
    /// </summary>
    And,

    /// <summary>
    /// Combine filters using logical OR.
    /// </summary>
    Or
}
