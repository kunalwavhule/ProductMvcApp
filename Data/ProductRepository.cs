using ProductMvcApp.Models;
using System.Data;
using System.Data.SqlClient;

namespace ProductMvcApp.Data
{
    

    public class ProductRepository
    {
        private readonly string _conn;

        public ProductRepository(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection");
        }

        private SqlConnection GetConn() => new SqlConnection(_conn);

        public async Task<List<Product>> GetAll()
        {
            var list = new List<Product>();

            using var conn = GetConn();
            using var cmd = new SqlCommand("sp_GetProducts", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Product
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString(),
                    Price = Convert.ToDecimal(reader["Price"])
                });
            }

            return list;
        }

        public async Task<List<Product>> GetPaged(int pageNumber, int pageSize)
        {
            var list = new List<Product>();

            using var conn = GetConn();
            using var cmd = new SqlCommand("sp_GetProductsPaged", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@PageNumber", SqlDbType.Int).Value = pageNumber;
            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Product
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString(),
                    Price = Convert.ToDecimal(reader["Price"])
                });
            }

            return list;
        }

        public async Task<int> GetCountAsync()
        {
            using var conn = GetConn();
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM Products", conn);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }
        public async Task Add(Product p)
        {
            using var conn = GetConn();
            using var cmd = new SqlCommand("sp_AddProduct", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = p.Name;
            cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = p.Price;

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<Product?> GetById(int id)
        {
            using var conn = GetConn();
            using var cmd = new SqlCommand("sp_GetProductById", conn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Product
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString(),
                    Price = Convert.ToDecimal(reader["Price"])
                };
            }

            return null;
        }

        public async Task Update(Product p)
        {
            using var conn = GetConn();
            using var cmd = new SqlCommand("sp_UpdateProduct", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = p.Id;
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = p.Name;
            cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = p.Price;

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task Delete(int id)
        {
            using var conn = GetConn();
            using var cmd = new SqlCommand("sp_DeleteProduct", conn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}


