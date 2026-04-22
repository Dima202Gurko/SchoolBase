using SchoolBase.Models;
using System.Data;

namespace SchoolBase.Services
{
    public class DapperPurchaseService : IPurchaseService
    {
        private readonly IDbConnection _db;

        public DapperPurchaseService(IDbConnection db) => _db = db;

        public async Task<IEnumerable<Purchase> GetAllAsync()
        {
            const string sql = @"
            SELECT p.id, p.client_id AS ClientId, p.product_id AS ProductId,
                   p.quantity, p.purchase_date AS PurchaseDate,
                   c.id AS ClientId, c.name, c.email, c.phone, c.birthday, c.created_at AS CreatedAt, c.deleted_at AS DeletedAt, c.address,
                   pr.id AS ProductId, pr.title, pr.price, pr.created_at AS CreatedAt
            FROM store.purchases p
            JOIN store.clients c ON p.client_id = c.id
            JOIN store.products pr ON p.product_id = pr.id
            WHERE c.deleted_at IS NULL
            ORDER BY p.purchase_date DESC";

            var purchases = await _db.QueryAsync<Purchase, Client, Product, Purchase>(
                sql,
                (purchase, client, product) =>
                {
                    purchase.Client = client;
                    purchase.Product = product;
                    return purchase;
                },
                splitOn: "ClientId,ProductId");

            return purchases;
        }

        public async Task<Purchase?> GetByIdAsync(int id)
        {
            const string sql = @"
            SELECT p.id, p.client_id AS ClientId, p.product_id AS ProductId,
                   p.quantity, p.purchase_date AS PurchaseDate,
                   c.id AS ClientId, c.name, c.email, c.phone, c.birthday, c.created_at AS CreatedAt, c.deleted_at AS DeletedAt, c.address,
                   pr.id AS ProductId, pr.title, pr.price, pr.created_at AS CreatedAt
            FROM store.purchases p
            JOIN store.clients c ON p.client_id = c.id
            JOIN store.products pr ON p.product_id = pr.id
            WHERE p.id = @Id AND c.deleted_at IS NULL";

            var purchases = await _db.QueryAsync<Purchase, Client, Product, Purchase>(
                sql,
                (purchase, client, product) =>
                {
                    purchase.Client = client;
                    purchase.Product = product;
                    return purchase;
                },
                new { Id = id },
                splitOn: "ClientId,ProductId");

            return purchases.FirstOrDefault();
        }

        public async Task<Purchase> CreateAsync(PurchaseCreateDto dto)
        {
            const string sql = @"
            INSERT INTO store.purchases (client_id, product_id, quantity)
            VALUES (@ClientId, @ProductId, @Quantity)
            RETURNING id, client_id AS ClientId, product_id AS ProductId, quantity, purchase_date AS PurchaseDate;";

            var purchase = await _db.QuerySingleAsync<Purchase>(sql, dto);
            return purchase;
        }

        public async Task<bool> UpdateAsync(int id, PurchaseUpdateDto dto)
        {
            const string sql = @"
            UPDATE store.purchases
            SET client_id = @ClientId,
                product_id = @ProductId,
                quantity = @Quantity
            WHERE id = @Id";

            var affected = await _db.ExecuteAsync(sql, new
            {
                Id = id,
                dto.ClientId,
                dto.ProductId,
                dto.Quantity
            });

            return affected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = "DELETE FROM store.purchases WHERE id = @Id";
            var affected = await _db.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }

        public async Task<IEnumerable<TopCustomerDto> GetTopCustomersAsync(int limit = 5)
        {
            const string sql = @"
            SELECT c.name AS ClientName, SUM(pr.price * pu.quantity) AS TotalSpent
            FROM store.purchases pu
            JOIN store.clients c ON pu.client_id = c.id
            JOIN store.products pr ON pu.product_id = pr.id
            WHERE c.deleted_at IS NULL
            GROUP BY c.id, c.name
            ORDER BY TotalSpent DESC
            LIMIT @Limit";

            return await _db.QueryAsync<TopCustomerDto>(sql, new { Limit = limit });
        }
    }
}
