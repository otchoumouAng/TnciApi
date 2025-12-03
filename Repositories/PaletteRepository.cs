using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using odm_api.Models;
using odm_api.Services;

namespace odm_api.Repositories
{
    public class PaletteRepository
    {
        private readonly DatabaseService _dbService;

        public PaletteRepository(DatabaseService dbService)
        {
            _dbService = dbService;
        }

        // -------------------------------------------------------------------
        // PALETTES
        // -------------------------------------------------------------------

        public List<Palette> GetPalettes(PaletteFilter filter)
        {
            var list = new List<Palette>();
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("pp_Palette_Select", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Annee", filter.Annee);
                    cmd.Parameters.AddWithValue("@Semaine", filter.Semaine);
                    cmd.Parameters.AddWithValue("@Produit", filter.Produit);
                    cmd.Parameters.AddWithValue("@TypeDeProduit", filter.TypeDeProduit);
                    cmd.Parameters.AddWithValue("@Production", (object)filter.Production ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Statut", string.IsNullOrEmpty(filter.Statut) ? "-1" : filter.Statut);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapPalette(reader));
                        }
                    }
                }
            }
            return list;
        }

        public Palette GetPaletteById(Guid id)
        {
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("pp_Palette_Get", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapPalette(reader);
                        }
                    }
                }
            }
            return null;
        }

        private Palette MapPalette(SqlDataReader reader)
        {
            return new Palette
            {
                Id = reader["ID"] != DBNull.Value ? (Guid)reader["ID"] : Guid.Empty,
                OrdreDeProductionID = reader["OrdreDeProduction"] != DBNull.Value ? (Guid)reader["OrdreDeProduction"] : Guid.Empty,
                NumeroProduction = reader["NumeroProduction"]?.ToString(),
                Annee = reader["Annee"] != DBNull.Value ? (int)reader["Annee"] : 0,
                Semaine = reader["Semaine"] != DBNull.Value ? (int)reader["Semaine"] : 0,
                Numero = reader["Numero"]?.ToString(),
                
                ProduitID = reader["ProduitID"] != DBNull.Value ? (int?)reader["ProduitID"] : null,
                ProduitDesignation = reader["ProduitDesignation"]?.ToString(),
                TypeProduitID = reader["TypeProduitID"] != DBNull.Value ? (int?)reader["TypeProduitID"] : null,
                TypeProduitDesignation = reader["TypeProduitDesignation"]?.ToString(),
                
                NbreUnite = reader["NbreUnite"] != DBNull.Value ? (int)reader["NbreUnite"] : 0,
                CodeConditionnement = reader["CodeConditionnement"] != DBNull.Value ? (int)reader["CodeConditionnement"] : 0,
                CondDesignation = reader["CondDesignation"]?.ToString(),
                CondRefDesignation = reader["CondRefDesignation"]?.ToString(),
                
                NomArticle = reader["NomArticle"]?.ToString(),
                CodeArticle = reader["CodeArticle"]?.ToString(),
                CodeReferenceConditionnement = reader["CodeReferenceConditionnement"] != DBNull.Value ? (int?)reader["CodeReferenceConditionnement"] : null,
                NbreUniteParPalette = reader["NbreUniteParPalette"] != DBNull.Value ? (int)reader["NbreUniteParPalette"] : 0,
                UniteDePoidsID = reader["UniteDePoids"] != DBNull.Value ? (int)reader["UniteDePoids"] : 0,
                
                PoidsBrutUnitaire = reader["PoidsBrutUnitaire"] != DBNull.Value ? Convert.ToDecimal(reader["PoidsBrutUnitaire"]) : 0,
                TareUnitaireEmballage = reader["TareUnitaireEmballage"] != DBNull.Value ? Convert.ToDecimal(reader["TareUnitaireEmballage"]) : 0,
                PoidsBrutPalette = reader["PoidsBrutPalette"] != DBNull.Value ? Convert.ToDecimal(reader["PoidsBrutPalette"]) : 0,
                TareEmballagePalette = reader["TareEmballagePalette"] != DBNull.Value ? Convert.ToDecimal(reader["TareEmballagePalette"]) : 0,
                PoidsNetPalette = reader["PoidsNetPalette"] != DBNull.Value ? Convert.ToDecimal(reader["PoidsNetPalette"]) : 0,
                
                BestBeforeDate = reader["BestBeforeDate"] != DBNull.Value ? (DateTime?)reader["BestBeforeDate"] : null,
                NbreEtiquetteA4Demande = reader["NbreEtiquetteA4Demande"] != DBNull.Value ? (int)reader["NbreEtiquetteA4Demande"] : 0,
                NbreEtiquetteA4Imprime = reader["NbreEtiquetteA4Imprime"] != DBNull.Value ? (int)reader["NbreEtiquetteA4Imprime"] : 0,
                NbreEtiquetteA5Demande = reader["NbreEtiquetteA5Demande"] != DBNull.Value ? (int)reader["NbreEtiquetteA5Demande"] : 0,
                NbreEtiquetteA5Imprime = reader["NbreEtiquetteA5Imprime"] != DBNull.Value ? (int)reader["NbreEtiquetteA5Imprime"] : 0,
                DateFabrication = reader["DateFabrication"] != DBNull.Value ? (DateTime?)reader["DateFabrication"] : null,
                
                Statut = reader["Statut"]?.ToString(),
                QAStatut = reader["QAStatut"]?.ToString(),
                CodeSSCC = reader["CodeSSCC"]?.ToString(),
                DateDeclaration = reader["DateDeclaration"] != DBNull.Value ? (DateTime?)reader["DateDeclaration"] : null,
                
                StockMagasinID = reader["StockMagasin"] != DBNull.Value ? (int?)reader["StockMagasin"] : null,
                StockEmplacement = reader["StockEmplacement"]?.ToString(),
                
                CreationUtilisateur = reader["CreationUtilisateur"]?.ToString(),
                ModificationDate = reader["ModificationDate"] != DBNull.Value ? (DateTime?)reader["ModificationDate"] : null,
                ModificationUtilisateur = reader["ModificationUtilisateur"]?.ToString(),
                Desactive = reader["Desactive"] != DBNull.Value && (bool)reader["Desactive"],
                RowVersionKey = reader["RowVersionKey"] != DBNull.Value ? (byte[])reader["RowVersionKey"] : null
            };
        }

        public void DeclarerPaletteAndMove(Palette palette)
        {
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("pp_Palette_DeclareAndMove_2", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Input parameters
                    cmd.Parameters.AddWithValue("@PaletteID", palette.Id);
                    cmd.Parameters.AddWithValue("@OrdreDeFabricationID", palette.OrdreDeProductionID);
                    cmd.Parameters.AddWithValue("@UtilisateurModification", palette.ModificationUtilisateur ?? "System");

                    // RowVersion (InputOutput)
                    var rvParam = cmd.Parameters.Add("@RowVersion", SqlDbType.Timestamp);
                    rvParam.Direction = ParameterDirection.InputOutput;
                    rvParam.Value = palette.RowVersionKey;

                    // ErrorMessage (Output)
                    var errorParam = cmd.Parameters.Add("@ErrorMessage", SqlDbType.VarChar, 1000);
                    errorParam.Direction = ParameterDirection.Output;

                    try
                    {
                        cmd.ExecuteNonQuery();

                        // Check for business logic error from SP
                        string errorMessage = errorParam.Value?.ToString();
                        if (!string.IsNullOrEmpty(errorMessage))
                        {
                            throw new Exception(errorMessage);
                        }

                        // Update RowVersion on success
                        if (rvParam.Value != DBNull.Value)
                        {
                            palette.RowVersionKey = (byte[])rvParam.Value;
                        }
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Erreur SQL lors de la déclaration: " + ex.Message, ex);
                    }
                }
            }
        }

        // -------------------------------------------------------------------
        // MOUVEMENTS DE STOCK
        // -------------------------------------------------------------------

        public List<MouvementStockPalette> GetMouvementStockPalettes(MouvementStockFilter filter)
        {
            var list = new List<MouvementStockPalette>();
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("ps_MouvementStockProduit_Select", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@magasinID", filter.MagasinID);
                    cmd.Parameters.AddWithValue("@ProductionID", (object)filter.ProductionID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@articleID", (object)filter.ArticleID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TypeMouvementID", filter.TypeMouvementID);
                    cmd.Parameters.AddWithValue("@sens", filter.Sens);
                    cmd.Parameters.AddWithValue("@dateDebut", (object)filter.DateDebut ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@dateFin", (object)filter.DateFin ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@statut", (object)filter.Statut ?? DBNull.Value);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapMouvementStockPalette(reader));
                        }
                    }
                }
            }
            return list;
        }

        public MouvementStockPalette GetMouvementStockPaletteById(Guid id)
        {
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                // Utilisation de la nouvelle procédure stockée ps_MouvementStockProduit_Get
                using (var cmd = new SqlCommand("ps_MouvementStockProduit_Get", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapMouvementStockPalette(reader);
                        }
                    }
                }
            }
            return null;
        }

        // Helper pour mapper les résultats des SPs de Mouvement (Select et Get)
        // Les noms de colonnes ici correspondent aux alias définis dans le SQL (ex: MouvementStockPaletteID)
        private MouvementStockPalette MapMouvementStockPalette(SqlDataReader reader)
        {
            return new MouvementStockPalette
            {
                // Mapping basé sur les alias de ps_MouvementStockPaletteProduit_Get / Select
                Id = reader["MouvementStockID"] != DBNull.Value ? (Guid)reader["MouvementStockID"] : null,
                CodeMagasin = reader["CodeMagasin"] != DBNull.Value ? (int)reader["CodeMagasin"] : 0,
                MagasinNom = reader["MagasinNom"]?.ToString(),
                Date = reader["DateMouvement"] != DBNull.Value ? (DateTime)reader["DateMouvement"] : DateTime.MinValue,
                
                CodePalette = reader["CodePaletteID"] != DBNull.Value ? (Guid)reader["CodePaletteID"] : Guid.Empty,
                PaletteNumero = reader["PaletteNumero"]?.ToString(),
                PaletteCodeSSCC = reader["PaletteCodeSSCC"]?.ToString(),

                OrdreDeProductionID = reader["OrdreDeProductionID"] != DBNull.Value ? (Guid?)reader["OrdreDeProductionID"] : null,
                OrdreProductionNum = reader["OrdreProductionNum"]?.ToString(),
                
                ArticleNom = reader["ArticleNom"]?.ToString(),
                ArticleCode = reader["ArticleCode"]?.ToString(),
                
                CodeTypeMouvement = reader["CodeTypeMouvement"] != DBNull.Value ? (int?)reader["CodeTypeMouvement"] : null,
                TypeMouvementDesignation = reader["TypeMouvementDesignation"]?.ToString(),
                Sens = reader["Sens"] != DBNull.Value ? (int)reader["Sens"] : 0,
                
                CodeConditionnement = reader["CodeConditionnement"] != DBNull.Value ? (int)reader["CodeConditionnement"] : 0,
                CodeReferenceConditionnement = reader["CodeReferenceConditionnement"]?.ToString(),
                ConditionnementDesignation = reader["ConditionnementDesignation"]?.ToString(),
                ReferenceConditionnementDesignation = reader["ReferenceConditionnementDesignation"]?.ToString(),
                
                ProduitFiniID = reader["ProduitFiniID"]?.ToString(),
                ProduitFiniDesignation = reader["ProduitFiniDesignation"]?.ToString(),
                ProduitTypeID = reader["ProduitTypeID"] != DBNull.Value ? (int?)reader["ProduitTypeID"] : null,
                ProduitTypeDesignation = reader["ProduitTypeDesignation"]?.ToString(),
                
                NbreUniteParPalette = reader["NbreUniteParPalette"] != DBNull.Value ? (int)reader["NbreUniteParPalette"] : 0,
                UniteDePoids = reader["UniteDePoids"]?.ToString(),
                
                PoidsBrutUnitaire = reader["PoidsBrutUnitaire"] != DBNull.Value ? Convert.ToDecimal(reader["PoidsBrutUnitaire"]) : 0,
                TareUnitaireEmballage = reader["TareUnitaireEmballage"] != DBNull.Value ? Convert.ToDecimal(reader["TareUnitaireEmballage"]) : 0,
                PoidsBrutPalette = reader["PoidsBrutPalette"] != DBNull.Value ? Convert.ToDecimal(reader["PoidsBrutPalette"]) : 0,
                TareEmballagePalette = reader["TareEmballagePalette"] != DBNull.Value ? Convert.ToDecimal(reader["TareEmballagePalette"]) : 0,
                PoidsNetPalette = reader["PoidsNetPalette"] != DBNull.Value ? Convert.ToDecimal(reader["PoidsNetPalette"]) : 0,
                
                Statut = reader["Statut"]?.ToString(),
                Desactive = reader["Desactive"] != DBNull.Value && (bool)reader["Desactive"],
                
                CreationDate = reader["CreationDate"] != DBNull.Value ? (DateTime)reader["CreationDate"] : DateTime.MinValue,
                CreationUtilisateur = reader["CreationUser"]?.ToString(),
                ModificationDate = reader["ModificationDate"] != DBNull.Value ? (DateTime)reader["ModificationDate"] : (DateTime?)null,
                ModificationUtilisateur = reader["ModificationUser"]?.ToString(),
                RowVersionKey = reader["RowVersion"] != DBNull.Value ? (byte[])reader["RowVersion"] : null
            };
        }
    }
}