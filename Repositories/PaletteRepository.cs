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
        // PALETTES - LECTURE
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

        public List<PaletteTransitDto> GetPalettesEnTransit()
        {
            var list = new List<PaletteTransitDto>();
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("pp_Palette_Select_Transit", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new PaletteTransitDto
                            {
                                Id = reader["ID"] != DBNull.Value ? (Guid)reader["ID"] : Guid.Empty,
                                Numero = reader["Numero"]?.ToString(),
                                Statut = reader["Statut"]?.ToString(),

                                NumeroProduction = reader["NumeroProduction"]?.ToString(),
                                ProduitDesignation = reader["ProduitDesignation"]?.ToString(),
                                TypeProduitDesignation = reader["TypeProduitDesignation"]?.ToString(),

                                NomArticle = reader["NomArticle"]?.ToString(),
                                CodeArticle = reader["CodeArticle"]?.ToString(),

                                StockEmplacement = reader["StockEmplacement"]?.ToString(),

                                CreationUtilisateur = reader["CreationUtilisateur"]?.ToString(),
                                CreationDate = reader["CreationDate"] != DBNull.Value ? (DateTime)reader["CreationDate"] : DateTime.MinValue
                            });
                        }
                    }
                }
            }
            return list;
        }

        // MODIFICATION : Retourne maintenant une liste de DTOs légers
        public List<PaletteTransitDto> GetPalettesEnTransitByUser(Guid userId)
        {
            var list = new List<PaletteTransitDto>();
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("pp_Palette_Select_Transit_ByUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new PaletteTransitDto
                            {
                                Id = reader["ID"] != DBNull.Value ? (Guid)reader["ID"] : Guid.Empty,
                                Numero = reader["Numero"]?.ToString(),
                                Statut = reader["Statut"]?.ToString(),
                                
                                NumeroProduction = reader["NumeroProduction"]?.ToString(),
                                ProduitDesignation = reader["ProduitDesignation"]?.ToString(),
                                TypeProduitDesignation = reader["TypeProduitDesignation"]?.ToString(),
                                
                                NomArticle = reader["NomArticle"]?.ToString(),
                                CodeArticle = reader["CodeArticle"]?.ToString(),
                                
                                StockEmplacement = reader["StockEmplacement"]?.ToString(),
                                
                                CreationUtilisateur = reader["CreationUtilisateur"]?.ToString(),
                                CreationDate = reader["CreationDate"] != DBNull.Value ? (DateTime)reader["CreationDate"] : DateTime.MinValue
                            });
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

        // -------------------------------------------------------------------
        // PALETTES - ACTIONS
        // -------------------------------------------------------------------

        public void DeclarerPaletteAndMove(Palette palette)
        {
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("pp_Palette_DeclareAndMove", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PaletteID", palette.Id);
                    cmd.Parameters.AddWithValue("@OrdreDeFabricationID", palette.OrdreDeProductionID);
                    cmd.Parameters.AddWithValue("@UtilisateurModification", palette.ModificationUtilisateur ?? "System");

                    var rvParam = cmd.Parameters.Add("@RowVersion", SqlDbType.Timestamp);
                    rvParam.Direction = ParameterDirection.InputOutput;
                    rvParam.Value = palette.RowVersionKey;

                    var errorParam = cmd.Parameters.Add("@ErrorMessage", SqlDbType.VarChar, 1000);
                    errorParam.Direction = ParameterDirection.Output;

                    try
                    {
                        cmd.ExecuteNonQuery();

                        string errorMessage = errorParam.Value?.ToString();
                        if (!string.IsNullOrEmpty(errorMessage))
                        {
                            throw new Exception(errorMessage);
                        }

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

        /// <summary>
        /// Initie le déplacement (Mise en Transit). Retourne l'ID du transfert créé.
        /// </summary>
        public Guid DeplacerPalette(PaletteDeplacementRequest request)
        {
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("pp_Palette_Deplacer", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Paramètres d'entrée
                    cmd.Parameters.AddWithValue("@PaletteId", request.PaletteId);
                    cmd.Parameters.AddWithValue("@TypeOperationID", request.TypeOperationID);
                    cmd.Parameters.AddWithValue("@CreationUser", request.CreationUser);
                    cmd.Parameters.AddWithValue("@Description", (object)request.Description ?? DBNull.Value);
                    
                    // Paramètres de sortie
                    var transfertIdParam = new SqlParameter("@TransfertID", SqlDbType.UniqueIdentifier) { Direction = ParameterDirection.Output };
                    var errorParam = new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 1000) { Direction = ParameterDirection.Output };

                    cmd.Parameters.Add(transfertIdParam);
                    cmd.Parameters.Add(errorParam);

                    try
                    {
                        cmd.ExecuteNonQuery();

                        string errorMessage = errorParam.Value?.ToString();
                        if (!string.IsNullOrEmpty(errorMessage))
                        {
                            throw new Exception(errorMessage);
                        }

                        if (transfertIdParam.Value != DBNull.Value)
                        {
                            return (Guid)transfertIdParam.Value;
                        }
                        return Guid.Empty;
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Erreur SQL lors du déplacement: " + ex.Message, ex);
                    }
                }
            }
        }

        /// <summary>
        /// Finalise le déplacement (Réception depuis Transit).
        /// </summary>
        public void ReceptionnerPalette(PaletteReceptionRequest request)
        {
            using (var conn = _dbService.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("pp_Palette_Deplacer_Reception", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Paramètres d'entrée
                    cmd.Parameters.AddWithValue("@PaletteId", request.PaletteId);
                    cmd.Parameters.AddWithValue("@MagasinDestinationId", request.MagasinDestinationId);
                    cmd.Parameters.AddWithValue("@EmplacementDestinationID", request.EmplacementDestinationID);
                    cmd.Parameters.AddWithValue("@CreationUser", request.CreationUser);
                    // La date est gérée par la procédure (GETDATE par défaut)

                    // Paramètre de sortie
                    var errorParam = new SqlParameter("@ErrorMessage", SqlDbType.VarChar, 1000) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(errorParam);

                    try
                    {
                        cmd.ExecuteNonQuery();

                        string errorMessage = errorParam.Value?.ToString();
                        if (!string.IsNullOrEmpty(errorMessage))
                        {
                            throw new Exception(errorMessage);
                        }
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Erreur SQL lors de la réception: " + ex.Message, ex);
                    }
                }
            }
        }

        // -------------------------------------------------------------------
        // MAPPERS & HELPER
        // -------------------------------------------------------------------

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

        private MouvementStockPalette MapMouvementStockPalette(SqlDataReader reader)
        {
            return new MouvementStockPalette
            {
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