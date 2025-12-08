using System;

namespace odm_api.Models
{
    public class Palette
    {
        public Guid Id { get; set; }
        public Guid OrdreDeProductionID { get; set; }
        public string NumeroProduction { get; set; }
        public int Annee { get; set; }
        public int Semaine { get; set; }
        public string Numero { get; set; } 
        
        public int? ProduitID { get; set; }
        public string ProduitDesignation { get; set; }
        public int? TypeProduitID { get; set; }
        public string TypeProduitDesignation { get; set; }

        public int NbreUnite { get; set; }
        public int CodeConditionnement { get; set; }
        public string CondDesignation { get; set; }
        public string CondRefDesignation { get; set; }
        
        public string NomArticle { get; set; }
        public string CodeArticle { get; set; }
        public int? CodeReferenceConditionnement { get; set; }
        public int NbreUniteParPalette { get; set; }
        public int UniteDePoidsID { get; set; }
        
        public decimal PoidsBrutUnitaire { get; set; }
        public decimal TareUnitaireEmballage { get; set; }
        public decimal PoidsBrutPalette { get; set; }
        public decimal TareEmballagePalette { get; set; }
        public decimal PoidsNetPalette { get; set; }
        
        public DateTime? BestBeforeDate { get; set; }
        public int NbreEtiquetteA4Demande { get; set; }
        public int NbreEtiquetteA4Imprime { get; set; }
        public int NbreEtiquetteA5Demande { get; set; }
        public int NbreEtiquetteA5Imprime { get; set; }
        public DateTime? DateFabrication { get; set; }
        
        public string Statut { get; set; }
        public string QAStatut { get; set; }
        public string CodeSSCC { get; set; }
        public DateTime? DateDeclaration { get; set; }
        
        public int? StockMagasinID { get; set; }
        public string StockEmplacement { get; set; }
        
        public string CreationUtilisateur { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string ModificationUtilisateur { get; set; }
        public bool Desactive { get; set; }
        public byte[] RowVersionKey { get; set; }
    }

    public class MouvementStockPalette
    {
        public Guid? Id { get; set; }
        public int CodeMagasin { get; set; }
        public string MagasinNom { get; set; }
        public DateTime Date { get; set; }
        public Guid CodePalette { get; set; }
        public string PaletteNumero { get; set; }
        public string PaletteCodeSSCC { get; set; }
        
        public Guid? OrdreDeProductionID { get; set; }
        public string OrdreProductionNum { get; set; }
        public string ArticleNom { get; set; }
        public string ArticleCode { get; set; }
        
        public int? CodeTypeMouvement { get; set; }
        public string TypeMouvementDesignation { get; set; }
        public int Sens { get; set; }
        
        public int CodeConditionnement { get; set; }
        public string CodeReferenceConditionnement { get; set; }
        public string ConditionnementDesignation { get; set; }
        public string ReferenceConditionnementDesignation { get; set; }
        
        public string ProduitFiniID { get; set; }
        public string ProduitFiniDesignation { get; set; }
        public int? ProduitTypeID { get; set; }
        public string ProduitTypeDesignation { get; set; }

        public int NbreUniteParPalette { get; set; }
        public string UniteDePoids { get; set; }

        public decimal PoidsBrutUnitaire { get; set; }
        public decimal TareUnitaireEmballage { get; set; }
        public decimal PoidsBrutPalette { get; set; }
        public decimal TareEmballagePalette { get; set; }
        public decimal PoidsNetPalette { get; set; }

        public string Statut { get; set; }
        public bool Desactive { get; set; }
        
        public DateTime CreationDate { get; set; }
        public string CreationUtilisateur { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string ModificationUtilisateur { get; set; }
        public byte[] RowVersionKey { get; set; }
    }

    // Classes utilitaires pour les filtres de recherche
    public class PaletteFilter
    {
        public int Annee { get; set; } = -1;
        public int Semaine { get; set; } = -1;
        public int Produit { get; set; } = -1;
        public int TypeDeProduit { get; set; } = -1;
        public Guid? Production { get; set; } = null;
        public string Statut { get; set; } = "-1";
    }

    public class MouvementStockFilter
    {
        public int MagasinID { get; set; } = -1;
        public Guid? ProductionID { get; set; } = null;
        public Guid? ArticleID { get; set; } = null;
        public int TypeMouvementID { get; set; } = -1;
        public int Sens { get; set; } = -2;
        public DateTime? DateDebut { get; set; } = null;
        public DateTime? DateFin { get; set; } = null;
        public string? Statut { get; set; } = null;
    }


    /// <summary>
    /// Modèle pour initier un déplacement (Mise en Transit)
    /// </summary>
    public class PaletteDeplacementRequest
    {
        public Guid PaletteId { get; set; }
        public int TypeOperationID { get; set; }
        public string CreationUser { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// Modèle pour finaliser un déplacement (Réception)
    /// </summary>
    public class PaletteReceptionRequest
    {
        public Guid PaletteId { get; set; }
        public int MagasinDestinationId { get; set; }
        public int EmplacementDestinationID { get; set; }
        public string CreationUser { get; set; }
    }


    public class PaletteTransitDto
    {
        public Guid Id { get; set; }
        public string Numero { get; set; }
        public string Statut { get; set; }
        
        public string NumeroProduction { get; set; }
        public string ProduitDesignation { get; set; }
        public string TypeProduitDesignation { get; set; }
        
        public string NomArticle { get; set; }
        public string CodeArticle { get; set; }
        
        public string StockEmplacement { get; set; }
        
        public string CreationUtilisateur { get; set; }
        public DateTime CreationDate { get; set; }
    }
}