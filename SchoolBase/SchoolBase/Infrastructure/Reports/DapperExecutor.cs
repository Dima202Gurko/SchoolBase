using SchoolBase.Application.Reports;
using System.Data;

namespace SchoolBase.Infrastructure.Reports
{
    public class DapperExecutor : IDapperExecutor
    {
        private readonly IDbConnection _connection;
        public DapperExecutor(IDbConnection connection) => _connection = connection;

        public async Task<IEnumerable<T» QueryAsync<T>(string sql, object? param = null)
            => await _connection.QueryAsync<T>(sql, param);

        public async Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? param = null)
            => await _connection.QueryFirstOrDefaultAsync<T>(sql, param);
    }
}
