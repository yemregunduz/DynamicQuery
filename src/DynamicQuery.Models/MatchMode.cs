namespace DynamicQuery.Models;
/// <summary>
/// Specifies the type of match to perform for a filter.
/// </summary>
public enum MatchMode
{
    /// <summary>
    /// Matches values that start with the filter value.
    /// </summary>
    StartsWith,

    /// <summary>
    /// Matches values that end with the filter value.
    /// </summary>
    EndsWith,

    /// <summary>
    /// Matches values that contain the filter value.
    /// </summary>
    Contains,

    /// <summary>
    /// Matches values that do not contain the filter value.
    /// </summary>
    NotContains,

    /// <summary>
    /// Matches values equal to the filter value.
    /// </summary>
    Equals,

    /// <summary>
    /// Matches values not equal to the filter value.
    /// </summary>
    NotEquals,

    /// <summary>
    /// Matches values less than the filter value.
    /// </summary>
    Lt,

    /// <summary>
    /// Matches values less than or equal to the filter value.
    /// </summary>
    Lte,

    /// <summary>
    /// Matches values greater than the filter value.
    /// </summary>
    Gt,

    /// <summary>
    /// Matches values greater than or equal to the filter value.
    /// </summary>
    Gte,

    /// <summary>
    /// Matches values equal to the specified date.
    /// </summary>
    DateIs,

    /// <summary>
    /// Matches values not equal to the specified date.
    /// </summary>
    DateIsNot,

    /// <summary>
    /// Matches values after the specified date.
    /// </summary>
    DateAfter,

    /// <summary>
    /// Matches values before the specified date.
    /// </summary>
    DateBefore,

    /// <summary>
    /// Matches null values.
    /// </summary>
    IsNull,

    /// <summary>
    /// Matches non-null values.
    /// </summary>
    IsNotNull
}