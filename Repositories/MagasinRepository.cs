using Microsoft.Data.SqlClient;
using odm_api.Models;
using odm_api.Services;
using System.Data;

namespace odm_api.Repositories
{
    public class MagasinRepository
    {
        private readonly DatabaseService _dbService;

        public MagasinRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        public List<Magasin> GetAllMagasins()
        {
            var magasins = new List<Magasin>();

            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("pp_Magasin_Select", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Status", -1);
                    cmd.Parameters.AddWithValue("@SiteID", -1);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            magasins.Add(MapMagasinFromReader(reader));
                        }
                    }
                }
            }
            return magasins;
        }

        public Magasin GetMagasinById(int id)
        {
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("pp_Magasin_Get", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MagasinID", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapMagasinFromReader(reader);
                        }
                    }
                }
            }
            return null;
        }

        private Magasin MapMagasinFromReader(SqlDataReader reader)
        {
            return new Magasin
            {
                ID = (int)reader["ID"],
                Designation = reader["Designation"]?.ToString(),
                Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : null,
                MagasinLocalisation = reader["MagasinLocalisation"] != DBNull.Value ? reader["MagasinLocalisation"].ToString() : null,
                EstInterne = Convert.ToBoolean(reader["EstInterne"]),
                EstPrincipale = Convert.ToBoolean(reader["EstPrincipale"]),
                Desactive = reader["Desactive"] != DBNull.Value && (bool)reader["Desactive"],
                CreationUtilisateur = reader["CreationUtilisateur"]?.ToString(),
                CreationDate = (DateTime)reader["CreationDate"],
                ModificationUtilisateur = reader["ModificationUtilisateur"] != DBNull.Value ? reader["ModificationUtilisateur"].ToString() : null,
                ModificationDate = reader["ModificationDate"] as DateTime?,
                RowVersionKey = reader["RowVersionKey"] as byte[]
            };
        }
    }
}
