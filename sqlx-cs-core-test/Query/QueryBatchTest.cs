using JetBrains.Annotations;
using NSubstitute;
using Sqlx.Core.Result;
using MockQueryBatch = Sqlx.Core.Query.IQueryBatch<Sqlx.Core.Query.IBindable, Sqlx.Core.Result.IDataRow>;

namespace Sqlx.Core.Query;

[TestSubject(typeof(QueryBatch))]
public class QueryBatchTest
{
    [Test]
    [MethodDataSource(nameof(ExecuteNonQueryAsyncCases))]
    public async Task ExecuteNonQueryAsync_Should_ReturnTotalAffectedRowCount(
        List<Either<IDataRow, QueryResult>> lst,
        int numberOfAffectedRows,
        CancellationToken ct)
    {
        var query = Substitute.For<MockQueryBatch>();
        query.ExecuteBatchAsync(Arg.Any<CancellationToken>())
            .Returns(lst.ToAsyncResultSet());

        var rowCount = await query.ExecuteNonQueryAsync(ct);
        
        await Assert.That(rowCount).IsEqualTo(numberOfAffectedRows);
    }
    
    public static IEnumerable<Func<(List<Either<IDataRow, QueryResult>>, int)>> ExecuteNonQueryAsyncCases()
    {
        yield return () =>
        (
            [
                new(new QueryResult(20, string.Empty)),
                new(Substitute.For<IDataRow>()),
                new(new QueryResult(10, string.Empty)),
            ],
            30
        );
        yield return () =>
        (
            [
                new(Substitute.For<IDataRow>()),
                new(new QueryResult(10, string.Empty)),
            ],
            10
        );
        yield return () =>
        (
            [
                new(Substitute.For<IDataRow>()),
                new(Substitute.For<IDataRow>()),
                new(new QueryResult(5, string.Empty)),
                new(Substitute.For<IDataRow>()),
                new(new QueryResult(5, string.Empty)),
            ],
            10
        );
    }
}
