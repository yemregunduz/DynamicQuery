using DynamicQuery.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;

namespace DynamicQuery.Application
{
    public static class IQueryableDynamicFilterExtensions
    {
        public static IQueryable<T> ToDynamic<T>(this IQueryable<T> query, Dynamic dynamic)
        {
            var filterExpressions = new List<string>();
            var filterValues = new List<object>();

            AddGlobalFilter<T>(dynamic, filterExpressions, filterValues);
            AddFieldFilters(dynamic, filterExpressions, filterValues);

            if (filterExpressions.Any())
            {
                var whereClause = string.Join(" AND ", filterExpressions);
                query = query.Where(whereClause, filterValues.ToArray());
            }

            return ApplySorting(query, dynamic);
        }

        public static IQueryable<T> ToDynamic<T>(this IQueryable<T> query, string queryString)
        {
            var dynamic = QueryStringHelper.ParseToDynamic(queryString);
            return query.ToDynamic(dynamic);
        }

        private static void AddGlobalFilter<T>(Dynamic dynamic, List<string> filterExpressions, List<object> filterValues)
        {
            if (string.IsNullOrWhiteSpace(dynamic.GlobalFilter)) return;

            var stringProperties = typeof(T).GetProperties()
                                            .Where(p => p.PropertyType == typeof(string));

            var globalExpressions = new List<string>();
            foreach (var prop in stringProperties)
            {
                string propertyName = prop.Name;
                if (propertyName.Equals("global", StringComparison.OrdinalIgnoreCase)) continue;

                globalExpressions.Add($"np({propertyName}).Contains(@{filterValues.Count})");
                filterValues.Add(dynamic.GlobalFilter);
            }

            if (globalExpressions.Any())
                filterExpressions.Add($"({string.Join(" OR ", globalExpressions)})");
        }

        private static void AddFieldFilters(Dynamic dynamic, List<string> filterExpressions, List<object> filterValues)
        {
            if (dynamic.Filters == null) return;

            foreach (var kvp in dynamic.Filters.Where(f => f.Key != "global"))
            {
                var fieldFilters = kvp.Value?
                    .Where(f => f.Value != null && !string.IsNullOrWhiteSpace(f.Value.ToString()))
                    .ToList();

                if (fieldFilters == null || !fieldFilters.Any()) continue;


                var subExpressions = fieldFilters
                    .Select(f => BuildFilterExpression(kvp.Key, f, filterValues))
                    .ToList();

                string logicalOperator = fieldFilters[0].Operator.ToString().ToUpper();
                filterExpressions.Add($"({string.Join($" {logicalOperator} ", subExpressions)})");
            }
        }

        private static string BuildFilterExpression(string property, Filter filter, List<object> filterValues)
        {
            string expr = filter.MatchMode switch
            {
                MatchMode.StartsWith => $"np({property}).StartsWith(@{filterValues.Count})",
                MatchMode.EndsWith => $"np({property}).EndsWith(@{filterValues.Count})",
                MatchMode.Contains => $"np({property}).Contains(@{filterValues.Count})",
                MatchMode.NotContains => $"!np({property}).Contains(@{filterValues.Count})",
                MatchMode.Equals => $"{property} == @{filterValues.Count}",
                MatchMode.NotEquals => $"{property} != @{filterValues.Count}",
                MatchMode.Lt => $"{property} < @{filterValues.Count}",
                MatchMode.Lte => $"{property} <= @{filterValues.Count}",
                MatchMode.Gt => $"{property} > @{filterValues.Count}",
                MatchMode.Gte => $"{property} >= @{filterValues.Count}",
                MatchMode.DateIs => $"{property} == @{filterValues.Count}",
                MatchMode.DateIsNot => $"{property} != @{filterValues.Count}",
                MatchMode.DateAfter => $"{property} > @{filterValues.Count}",
                MatchMode.DateBefore => $"{property} < @{filterValues.Count}",
                MatchMode.IsNull => $"{property} == null",
                MatchMode.IsNotNull => $"{property} != null",
                _ => throw new NotSupportedException($"MatchMode '{filter.MatchMode}' is not supported")
            };

            if (filter.MatchMode != MatchMode.IsNull && filter.MatchMode != MatchMode.IsNotNull)
                filterValues.Add(filter.Value);

            return expr;
        }

        private static IQueryable<T> ApplySorting<T>(IQueryable<T> query, Dynamic dynamic)
        {
            if (dynamic.MultiSortMeta == null || !dynamic.MultiSortMeta.Any()) return query;

            var ordering = string.Join(", ",
                dynamic.MultiSortMeta
                       .Where(s => !string.IsNullOrEmpty(s.Field))
                       .Select(s => s.Order == -1 ? $"{s.Field} descending" : s.Field));

            return !string.IsNullOrEmpty(ordering) ? query.OrderBy(ordering) : query;
        }
    }
}
