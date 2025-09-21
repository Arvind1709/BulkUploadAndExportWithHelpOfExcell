using BulkUploadAndExportWithHelpOfExcell.Models;
using Microsoft.Data.SqlClient;

namespace BulkUploadAndExportWithHelpOfExcell.Services
{
    public class ClientDAL
    {
        private readonly string _connectionString;

        // Constructor with IConfiguration injection
        public ClientDAL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void AddClient(ClientModel client)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Clients (Id, Name, Email, Phone, Address) 
                                 VALUES (@Id, @Name, @Email, @Phone, @Address)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", client.Id);
                    cmd.Parameters.AddWithValue("@Name", client.Name);
                    cmd.Parameters.AddWithValue("@Email", client.Email);
                    cmd.Parameters.AddWithValue("@Phone", client.Phone);
                    cmd.Parameters.AddWithValue("@Address", client.Address);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<ClientModel> GetAllClients()
        {
            var clients = new List<ClientModel>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT Id, Name, Email, Phone FROM Clients";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    clients.Add(new ClientModel
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Email = reader.IsDBNull(2) ? "" : reader.GetString(2),
                        Phone = reader.IsDBNull(3) ? "" : reader.GetString(3)
                    });
                }
            }

            return clients;
        }


        public (List<ClientModel> Clients, int TotalCount) GetClientsPaged(int pageNumber, int pageSize)
        {
            var clients = new List<ClientModel>();
            int totalCount = 0;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT COUNT(*) FROM Clients; -- Get total records
                    SELECT Id, Name, Email, Phone
                    FROM Clients
                    ORDER BY Id
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Offset", (pageNumber - 1) * pageSize);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // Read total count first
                    if (reader.Read())
                        totalCount = reader.GetInt32(0);

                    // Move to second result set (paged data)
                    reader.NextResult();

                    while (reader.Read())
                    {
                        clients.Add(new ClientModel
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Email = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Phone = reader.IsDBNull(3) ? "" : reader.GetString(3)
                        });
                    }
                }
            }

            return (clients, totalCount);
        }
    }
}
