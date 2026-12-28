using Sqlx.Core;
using Sqlx.Core.Result;
using Sqlx.Postgres.Result;

namespace Sqlx.Postgres;

public static class TestExtensions
{
    extension(IAsyncResultSet<IPgDataRow> resultSet)
    {
        public async Task<List<(List<T>, QueryResult)>> CollectResults<T>(Func<IPgDataRow, T> rowExtractor)
        {
            List<(List<T>, QueryResult)> result = [];
            List<T> rowBuffer = [];
            while (await resultSet.MoveNextAsync())
            {
                Either<IPgDataRow, QueryResult> item = resultSet.Current;
                switch (item)
                {
                    case QueryResult queryResult:
                        result.Add((rowBuffer, queryResult));
                        rowBuffer = [];
                        break;
                    case IPgDataRow dataRow:
                        rowBuffer.Add(rowExtractor(dataRow));
                        break;
                }
            }

            return result;
        }
    }
}
