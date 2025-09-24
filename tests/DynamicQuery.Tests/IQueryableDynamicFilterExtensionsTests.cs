using DynamicQuery.Application;
using DynamicQuery.Models;

namespace DynamicQuery.Tests;

[TestFixture]
public class IQueryableDynamicFilterExtensionsTests
{
    private List<TestEntity> _data;

    [SetUp]
    public void SetUp()
    {
        _data = TestEntity.Entities;
    }

    [Test]
    public void ToDynamic_ShouldFilterByStartsWith()
    {
        Dictionary<string, List<Filter>> filters = new()
        {
            { "Name", new List<Filter> { new("J", MatchMode.StartsWith, FilterOperator.And) } }
        };

        Dynamic dynamicQuery = new() { Filters = filters };

        List<TestEntity> result = [.. _data.AsQueryable().ToDynamic(dynamicQuery)];

        List<TestEntity> expectedResult = [.. _data.Where(d => d.Name.StartsWith("J"))];

        TestHelper.AssertListEqual(result, expectedResult);
    }

    [Test]
    public void ToDynamic_ShouldFilterByContains_AndOperator()
    {

        Dictionary<string, List<Filter>> filters = new()
        {
            {
                "Name", new List<Filter>
                {
                    new("John", MatchMode.Contains, FilterOperator.Or),
                    new("Johnny", MatchMode.Contains, FilterOperator.Or)
                }
            }
        };

        Dynamic dynamicQuery = new() { Filters = filters };

        List<TestEntity> result = [.. _data.AsQueryable().ToDynamic(dynamicQuery)];

        List<TestEntity> expectedResult = [.. _data.Where(x => x.Name.Contains("John") || x.Name.Contains("Johnny"))];

        TestHelper.AssertListEqual(result, expectedResult);
    }


    [Test]
    public void ToDynamic_ShouldSortAscending()
    {
        List<Sort> sortMeta = [new("Age", 1)];
        Dynamic dynamicQuery = new() { MultiSortMeta = sortMeta };

        var result = _data.AsQueryable().ToDynamic(dynamicQuery).ToList();

        var expectedResult = _data.OrderBy(x => x.Age).ToList();

        TestHelper.AssertListEqual(result, expectedResult);
    }

    [Test]
    public void ToDynamic_ShouldSortDescending()
    {
        var sortMeta = new List<Sort> { new("Age", -1) };
        var dynamicQuery = new Dynamic { MultiSortMeta = sortMeta };

        List<TestEntity> result = [.. _data.AsQueryable().ToDynamic(dynamicQuery)];

        var expectedResult = _data
            .OrderByDescending(x => x.Age)
            .ToList();

        TestHelper.AssertListEqual(result, expectedResult);
    }

    [Test]
    public void ToDynamic_ShouldApplyGlobalFilter()
    {
        Dictionary<string, List<Filter>> filters = new() { { "Name", new List<Filter>() } };
        Dynamic dynamicQuery = new() { Filters = filters, GlobalFilter = "Jo" };

        List<TestEntity> result = [.. TestEntity.Entities.AsQueryable().ToDynamic(dynamicQuery)];

        List<TestEntity> expectedResult = [.. TestEntity.Entities
            .Where(x => typeof(TestEntity).GetProperties()
                .Where(p => p.PropertyType == typeof(string))
                .Any(p => (p.GetValue(x) as string)?.Contains(dynamicQuery.GlobalFilter) == true))];

        TestHelper.AssertListEqual(result, expectedResult);
    }
    [Test]
    public void ToDynamic_ShouldFilterByStartsWithAndIsActive()
    {
        Dictionary<string, List<Filter>> filters = new()
        {
            { "Name", new List<Filter> { new("J", MatchMode.StartsWith, FilterOperator.And) } },
            { "IsActive", new List<Filter> { new(true, MatchMode.Equals, FilterOperator.And) } }
        };

        Dynamic dynamicQuery = new() { Filters = filters };

        List<TestEntity> result = _data.AsQueryable().ToDynamic(dynamicQuery).ToList();

        List<TestEntity> expectedResult = _data.Where(d => d.Name.StartsWith("J") && d.IsActive).ToList();

        TestHelper.AssertListEqual(result, expectedResult);
    }

    [Test]
    public void ToDynamic_ShouldFilterByContainsOrSalaryRange()
    {
        Dictionary<string, List<Filter>> filters = new()
        {
            {
                "Name", new List<Filter>
                {
                    new("John", MatchMode.Contains, FilterOperator.Or),
                    new("Johnny", MatchMode.Contains, FilterOperator.Or)
                }
            },
            {
                "Salary", new List<Filter>
                {
                    new(3000, MatchMode.Gte, FilterOperator.And),
                    new(6000, MatchMode.Lte, FilterOperator.And)
                }
            }
        };

        Dynamic dynamicQuery = new() { Filters = filters };

        List<TestEntity> result = _data.AsQueryable().ToDynamic(dynamicQuery).ToList();

        List<TestEntity> expectedResult = _data
            .Where(x => (x.Name.Contains("John") || x.Name.Contains("Johnny")) && x.Salary >= 3000 && x.Salary <= 6000)
            .ToList();

        TestHelper.AssertListEqual(result, expectedResult);
    }

    [Test]
    public void ToDynamic_ShouldSortByAgeThenSalaryDescending()
    {
        List<Sort> sortMeta = new()
        {
            new("Age", 1),
            new("Salary", -1)
        };
        Dynamic dynamicQuery = new() { MultiSortMeta = sortMeta };

        List<TestEntity> result = _data.AsQueryable().ToDynamic(dynamicQuery).ToList();

        List<TestEntity> expectedResult = _data
            .OrderBy(x => x.Age)
            .ThenByDescending(x => x.Salary)
            .ToList();

        TestHelper.AssertListEqual(result, expectedResult);
    }

    [Test]
    public void ToDynamic_ShouldApplyGlobalFilterAcrossStringFields()
    {
        Dynamic dynamicQuery = new() { GlobalFilter = "jo" };

        List<TestEntity> result = [.. _data.AsQueryable().ToDynamic(dynamicQuery)];

        List<TestEntity> expectedResult = _data
            .Where(x => typeof(TestEntity).GetProperties()
                .Where(p => p.PropertyType == typeof(string))
                .Any(p => (p.GetValue(x) as string)?.Contains(dynamicQuery.GlobalFilter, System.StringComparison.OrdinalIgnoreCase) == true))
            .ToList();

        TestHelper.AssertListEqual(result, expectedResult);
    }

    [Test]
    public void ToDynamic_FieldFilter_CaseSensitive_ShouldNotMatchLowerCase()
    {
        var filters = new Dictionary<string, List<Filter>>
        {
            { "Name", new List<Filter> { new Filter("jo", MatchMode.StartsWith, FilterOperator.And) } }
        };

        var dynamicQuery = new Dynamic { Filters = filters };

        var result = _data.AsQueryable().ToDynamic(dynamicQuery).ToList();

        var expectedResult = _data.Where(d=> d.Name.StartsWith("jo", StringComparison.OrdinalIgnoreCase)).ToList(); 

        TestHelper.AssertListEqual(result, expectedResult);
    }

    [Test]
    public void ToDynamic_ShouldHandleTurkishCharacters_CaseInsensitive()
    {
        // Filter: "i" ile başlayan isimler
        var filters = new Dictionary<string, List<Filter>>
        {
            { "Name", new List<Filter> { new("i", MatchMode.StartsWith, FilterOperator.And) } }
        };
        var dynamicQuery = new Dynamic { Filters = filters };

        var result = _data.AsQueryable().ToDynamic(dynamicQuery).ToList();

        // Beklenen: "İsmail" ve "ibrahim" dahil edilmeli
        var expected = _data.Where(x =>
            x.Name.StartsWith("i", StringComparison.OrdinalIgnoreCase)
            || x.Name.StartsWith("İ", StringComparison.OrdinalIgnoreCase)
        ).ToList();

        TestHelper.AssertListEqual(result, expected);
    }

    [Test]
    public void ToDynamic_GlobalFilterTurkishCharacter()
    {
        var dynamicQuery = new Dynamic
        {
            Filters = new Dictionary<string, List<Filter>> { { "Name", new List<Filter>() } },
            GlobalFilter = "ç"
        };

        var result = _data.AsQueryable().ToDynamic(dynamicQuery).ToList();

        // Beklenen: "Ahmet" Çelik ismi dahil edilmeli
        var expected = _data.Where(x =>
            typeof(TestEntity).GetProperties()
                .Where(p => p.PropertyType == typeof(string))
                .Any(p => (p.GetValue(x) as string)?.Contains(dynamicQuery.GlobalFilter, StringComparison.OrdinalIgnoreCase) == true)
        ).ToList();

        TestHelper.AssertListEqual(result, expected);
    }


}

