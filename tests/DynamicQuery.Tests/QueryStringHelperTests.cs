using DynamicQuery.Application;
using DynamicQuery.Models;
using NUnit.Framework;
using System.Linq;

namespace DynamicQuery.Tests
{
    [TestFixture]
    public class QueryStringHelperTests
    {
        [Test]
        public void ParseToDynamic_ShouldReturnEmptyDynamic_WhenQueryStringIsNullOrEmpty()
        {
            // Arrange & Act
            var result1 = QueryStringHelper.ParseToDynamic(null);
            var result2 = QueryStringHelper.ParseToDynamic("");

            // Assert
            Assert.That(result1.Filters, Is.Empty);
            Assert.That(result1.MultiSortMeta, Is.Empty);
            Assert.That(result1.GlobalFilter, Is.Null);

            Assert.That(result2.Filters, Is.Empty);
            Assert.That(result2.MultiSortMeta, Is.Empty);
            Assert.That(result2.GlobalFilter, Is.Null);
        }

        [Test]
        public void ParseToDynamic_ShouldParseGlobalFilter()
        {
            // Arrange
            string query = "?global=testvalue";

            // Act
            var result = QueryStringHelper.ParseToDynamic(query);

            // Assert
            Assert.That(result.GlobalFilter, Is.EqualTo("testvalue"));
        }

        [Test]
        public void ParseToDynamic_ShouldParseSingleColumnFilter()
        {
            // Arrange
            string query = "?Name_contains=Emre";

            // Act
            var result = QueryStringHelper.ParseToDynamic(query);

            // Assert
            Assert.That(result.Filters.ContainsKey("Name"), Is.True);
            var filter = result.Filters["Name"].Single();
            Assert.That(filter.Value, Is.EqualTo("Emre"));
            Assert.That(filter.MatchMode, Is.EqualTo(MatchMode.Contains));
            Assert.That(filter.Operator, Is.EqualTo(FilterOperator.Or)); // default or
        }

        [Test]
        public void ParseToDynamic_ShouldParseMultipleColumns()
        {
            string query = "?Name_contains=Emre&Age_gte_and=25";


            var result = QueryStringHelper.ParseToDynamic(query);

            Assert.Multiple(() =>
            {
                Assert.That(result.Filters.ContainsKey("Name"), Is.True);
                Assert.That(result.Filters.ContainsKey("Age"), Is.True);
            });

            var nameFilter = result.Filters["Name"].Single();
            Assert.Multiple(() =>
            {
                Assert.That(nameFilter.MatchMode, Is.EqualTo(MatchMode.Contains));
                Assert.That(nameFilter.Value, Is.EqualTo("Emre"));
            });

            var ageFilter = result.Filters["Age"].Single();
            Assert.Multiple(() =>
            {
                Assert.That(ageFilter.MatchMode, Is.EqualTo(MatchMode.Gte));
                Assert.That(ageFilter.Value, Is.EqualTo("25"));
                Assert.That(ageFilter.Operator, Is.EqualTo(FilterOperator.And));
            });
        }

        [Test]
        public void ParseToDynamic_ShouldParseSorting()
        {
            // Arrange
            string query = "?sort=Name,-Age";

            // Act
            var result = QueryStringHelper.ParseToDynamic(query);

            // Assert
            Assert.That(result.MultiSortMeta.Count, Is.EqualTo(2));

            var firstSort = result.MultiSortMeta[0];
            Assert.That(firstSort.Field, Is.EqualTo("Name"));
            Assert.That(firstSort.Order, Is.EqualTo(1));

            var secondSort = result.MultiSortMeta[1];
            Assert.That(secondSort.Field, Is.EqualTo("Age"));
            Assert.That(secondSort.Order, Is.EqualTo(-1));
        }

        [Test]
        public void ParseToDynamic_ShouldIgnoreInvalidMatchMode()
        {
            string query = "?Name_invalid=Test";
            var result = QueryStringHelper.ParseToDynamic(query);
            Assert.That(result.Filters, Is.Empty);
        }
    }
}
