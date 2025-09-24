using DynamicQuery.Models;
using System;
using System.Collections.Generic;
using System.Web;

namespace DynamicQuery.Application
{
    /// <summary>
    /// Provides helper methods for parsing query strings into DynamicQuery objects.
    /// </summary>
    public static class QueryStringHelper
    {
        /// <summary>
        /// Parses a query string into a Dynamic object compatible with DynamicQuery.
        /// Supports global search, column-specific filters using the syntax Column_MatchMode[_Operator]=value,
        /// and multi-column sorting using the sort parameter (ascending: Column, descending: -Column).
        /// </summary>
        /// <param name="queryString">The query string to parse.</param>
        /// <returns>A Dynamic object representing the parsed filters and sorting instructions.</returns>
        public static Dynamic ParseToDynamic(string queryString)
        {
            var dynamic = new Dynamic
            {
                Filters = new Dictionary<string, List<Filter>>(),
                MultiSortMeta = new List<Sort>()
            };

            if (string.IsNullOrWhiteSpace(queryString))
                return dynamic;

            var cleanQuery = queryString.TrimStart('?');
            var queryParts = HttpUtility.ParseQueryString(cleanQuery);

            // Global filter
            dynamic.GlobalFilter = queryParts["global"];

            // Column-specific filters
            foreach (string key in queryParts)
            {
                if (key == "global" || key == "sort") continue;

                var parts = key.Split('_'); // Column_MatchMode[_Operator]
                if (parts.Length < 2) continue;

                string property = parts[0];
                string matchModeStr = parts[1];
                string? operatorStr = parts.Length > 2 ? parts[2] : null;

                if (!Enum.TryParse(matchModeStr, true, out MatchMode matchMode))
                    continue;

                FilterOperator op = FilterOperator.Or;
                if (!string.IsNullOrWhiteSpace(operatorStr) &&
                    Enum.TryParse(operatorStr, true, out FilterOperator parsedOp))
                {
                    op = parsedOp;
                }

                var filter = new Filter
                {
                    Value = queryParts[key],
                    MatchMode = matchMode,
                    Operator = op
                };

                if (!dynamic.Filters.ContainsKey(property))
                    dynamic.Filters[property] = new List<Filter>();

                dynamic.Filters[property].Add(filter);
            }

            // Sorting
            var sortValue = queryParts["sort"];
            if (!string.IsNullOrWhiteSpace(sortValue))
            {
                foreach (var s in sortValue.Split(','))
                {
                    dynamic.MultiSortMeta.Add(new Sort
                    {
                        Field = s.StartsWith('-') ? s.Substring(1) : s,
                        Order = s.StartsWith('-') ? -1 : 1
                    });
                }
            }

            return dynamic;
        }
    }
}
