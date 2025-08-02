using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using rinha2025.shared.Dtos;

namespace rinha2025.shared.Services
{
    public class DatabaseService
    {
        public readonly string ConnectionString;

        public DatabaseService(IConfiguration configuration)
        {
            ConnectionString = configuration.GetConnectionString("Postgres")!;
        }

        public async Task<NpgsqlConnection> Connection()
        {
            NpgsqlConnection connection = new NpgsqlConnection(ConnectionString);
            await connection.OpenAsync().ConfigureAwait(false);

            return connection;
        }

        public async Task Add(Guid correlation_id, decimal amount, DateTime requested_at)
        {
            using (NpgsqlConnection conn = await Connection())
            {
                var data = await conn.QueryAsync("insert into transactions (\"CorrelationId\", \"Amount\", \"RequestedAt\") values (@correlation_id, @amount, @requested_at);", param: new
                {
                    correlation_id,
                    amount,
                    requested_at,
                });
            }
        }

        public async Task UpdateStatus(Guid correlation_id)
        {
            using (NpgsqlConnection conn = await Connection())
            {
                var data = await conn.QueryAsync("UPDATE transactions SET \"Status\" = TRUE WHERE \"CorrelationId\" = @correlation_id;", param: new
                {
                    correlation_id
                });
            }
        }

        public async Task UpdateChannel(Guid correlation_id)
        {
            using (NpgsqlConnection conn = await Connection())
            {
                var data = await conn.QueryAsync("UPDATE transactions SET \"Gateway\" = NOT \"Gateway\" WHERE \"CorrelationId\" = @correlation_id;", param: new
                {
                    correlation_id
                });
            }
        }

        public async Task<PaymentSumary> Summary(DateTime? from, DateTime? to)
        {
            using (NpgsqlConnection conn = await Connection())
            {
                var parameters = new DynamicParameters();

                var data = conn.Query<Transaction>(
                    sql: "SELECT \"Gateway\", count(*), sum(\"Amount\") as total FROM transactions WHERE \"Status\" = TRUE AND \"RequestedAt\" BETWEEN coalesce(@from, '0001-01-01'::date) AND coalesce(@to, '2999-12-31'::date) GROUP BY \"Gateway\";",
                    param: new
                    {
                        from,
                        to
                    });

                var @default = data.FirstOrDefault(x => x.gateway);
                var @fallback = data.FirstOrDefault(x => !x.gateway);

                return new PaymentSumary
                {
                    Default = ProcessTransaction(@default),
                    Fallback = ProcessTransaction(@fallback)
                };
            }
        }

        private PaymentSumaryData ProcessTransaction(Transaction? @transaction)
        {
            if (@transaction == null) return new PaymentSumaryData(0, 0);

            return new PaymentSumaryData(@transaction.count, @transaction.total);
        }
    }

    public class Transaction
    {
        public bool gateway { get; set; }
        public int count { get; set; }
        public decimal total { get; set; }
    }
}
