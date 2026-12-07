using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using OmopTransformer;
using OmopTransformer.Annotations;
using OmopTransformer.Transformation;

namespace OmopTransformerTests;

[TestClass]
public class RecordProviderTests
{
    [TestMethod]
    [DataRow(0, "2001")]
    [DataRow(1, "2002")]
    [DataRow(2, null)]
    public async Task GetRecordsBatched_QuestionMarkInSqlLiteral_ReturnsRequestedPage(int batchNumber, string? expected)
    {
        var queryLocator = new TestQueryLocator(new Query
        {
            Sql = new SqlElement
            {
                Type = "duckdb",
                Value = """
                    select RESULT_VALUE
                    from ##duckdb_source##
                    where EVENT = 'Date Last Smoked (YYYY)?'
                      and regexp_full_match(RESULT_VALUE, '(18|19|20)[0-9]{2}')
                    order by all
                    """
            }
        });
        var provider = new RecordProvider(
            Options.Create(new Configuration()),
            queryLocator,
            NullLogger<RecordProvider>.Instance,
            new TransformOptions
            {
                DuckdbSource = """
                    (values
                        ('Date Last Smoked (YYYY)?', '2002'),
                        ('Date Last Smoked (YYYY)?', 'invalid'),
                        ('Date Last Smoked (YYYY)?', '2001'),
                        ('Other event', '2000')
                    ) as source(EVENT, RESULT_VALUE)
                    """
            });

        var records = await provider.GetRecordsBatched<TestRecord>(batchNumber, 1, CancellationToken.None);

        CollectionAssert.AreEqual(
            expected is null ? Array.Empty<string>() : new[] { expected },
            records.Select(record => record.RESULT_VALUE).ToArray());
    }

    private sealed class TestQueryLocator(Query query) : IQueryLocator
    {
        public Query GetQuery(string queryName) => query;
    }

    [SourceQuery("record-provider-test.xml")]
    private sealed class TestRecord
    {
        public string? RESULT_VALUE { get; set; }
    }
}
