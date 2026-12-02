
using Dapper;
using Microsoft.Data.SqlClient;
using System.Reflection;
using SkillLinkApp.Models.Interface;

namespace SkillLinkApp.Models.Repository
{
    public class GenericRepository<T> : IRepository<T>
        where T : class
    {
        private readonly string _connectionString;
        private readonly string _tableName;
        private readonly string _keyColumn;

        public GenericRepository(
            IConfiguration configuration,
            string tableName,
            string keyColumn)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection");

            _tableName = tableName;
            _keyColumn = keyColumn;
        }

        public List<T> GetAll()
        {
            using var con = new SqlConnection(_connectionString);

            string query = $"SELECT * FROM {_tableName}";

            return con.Query<T>(query).ToList();
        }

        public T GetById(object id)
        {
            using var con = new SqlConnection(_connectionString);

            string query = $@"
                SELECT * FROM {_tableName}
                WHERE {_keyColumn} = @Id";

            return con.QueryFirstOrDefault<T>(
                query, new { Id = id });
        }

        public void Add(T entity)
        {
            using var con = new SqlConnection(_connectionString);

            var properties = typeof(T).GetProperties()
                .Where(p => p.Name != "Id")
                .ToList();

            string columns = string.Join(", ",
                properties.Select(p => p.Name));

            string values = string.Join(", ",
                properties.Select(p => "@" + p.Name));

            string query = $@"
                INSERT INTO {_tableName}
                ({columns})
                VALUES ({values})";

            con.Execute(query, entity);
        }

        public void Update(T entity, object id)
        {
            using var con = new SqlConnection(_connectionString);

            var properties = typeof(T).GetProperties()
                .Where(p => p.Name != _keyColumn
                         && p.Name != "Id")
                .ToList();

            string setClause = string.Join(", ",
                properties.Select(p => p.Name + " = @" + p.Name));

            string query = $@"
                UPDATE {_tableName}
                SET {setClause}
                WHERE {_keyColumn} = @Id";

            var parameters = new DynamicParameters(entity);
            parameters.Add("Id", id);

            con.Execute(query, parameters);
        }

        public void Delete(object id)
        {
            using var con = new SqlConnection(_connectionString);

            string query = $@"
                DELETE FROM {_tableName}
                WHERE {_keyColumn} = @Id";

            con.Execute(query, new { Id = id });
        }
    }
}
