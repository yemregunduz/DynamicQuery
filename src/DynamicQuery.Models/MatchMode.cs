namespace DynamicQuery.Models;
public enum MatchMode
{
    StartsWith,
    EndsWith,
    Contains,
    NotContains,
    Equals,
    NotEquals,
    Lt,
    Lte,
    Gt,
    Gte,
    DateIs,
    DateIsNot,
    DateAfter,
    DateBefore,
    IsNull,
    IsNotNull
}
