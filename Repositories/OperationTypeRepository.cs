using System.Data;
using odm_api.Models; // This imports OperationType
using odm_api.Services;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace odm_api.Repositories
{
    public class OperationTypeRepository 
    {
        private readonly DatabaseService _dbService;

        public OperationTypeRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        // 1. Corrected return type here
        // Recommendation: Rename this method to "GetOperationTypes"
        public List<OperationType> GetoperationTypes() 
        {
            // 2. Corrected list instantiation here
            var items = new List<OperationType>(); 
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("ps_TypeOperation_Select", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // 3. Corrected object creation here
                            items.Add(new OperationType 
                            {
                                Id = (int)reader["ID"],
                                Designation = reader["Designation"].ToString()
                            });
                        }
                    }
                }
            }
            return items;
        }
    }
}