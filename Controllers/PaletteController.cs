using Microsoft.AspNetCore.Mvc;
using odm_api.Models;
using odm_api.Repositories;
using System;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaletteController : ControllerBase
    {
        private readonly PaletteRepository _repository;

        public PaletteController(PaletteRepository repository)
        {
            _repository = repository;
        }

        // GET: api/palette
        [HttpGet]
        public IActionResult GetPalettes([FromQuery] PaletteFilter filter)
        {
            try
            {
                var palettes = _repository.GetPalettes(filter);
                return Ok(palettes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne: {ex.Message}");
            }
        }

        // GET: api/palette/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            try
            {
                var palette = _repository.GetPaletteById(id);
                return palette != null ? Ok(palette) : NotFound("Palette introuvable.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne: {ex.Message}");
            }
        }

        // POST: api/palette/declarer
        [HttpPost("declarer")]
        public IActionResult DeclareAndMove([FromBody] Palette paletteData)
        {
            if (paletteData == null || paletteData.Id == Guid.Empty || paletteData.OrdreDeProductionID == Guid.Empty)
            {
                return BadRequest("Données invalides : ID Palette et ID Ordre de Production requis.");
            }

            try
            {
                _repository.DeclarerPaletteAndMove(paletteData);
                return Ok(new { Message = "Palette déclarée avec succès.", Palette = paletteData });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        // -------------------------------------------------------------------
        // NOUVEAUX ENDPOINTS DE MOUVEMENT
        // -------------------------------------------------------------------

        // POST: api/palette/deplacer
        // Initie un déplacement (Mise en Transit)
        [HttpPost("deplacer")]
        public IActionResult DeplacerPalette([FromBody] PaletteDeplacementRequest request)
        {
            if (request == null || request.PaletteId == Guid.Empty)
            {
                return BadRequest("Données invalides : ID Palette requis.");
            }

            try
            {
                var transfertId = _repository.DeplacerPalette(request);
                return Ok(new 
                { 
                    Message = "Palette mise en transit avec succès.", 
                    TransfertID = transfertId 
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        // POST: api/palette/reception
        // Finalise un déplacement (Réception depuis Transit)
        [HttpPost("reception")]
        public IActionResult ReceptionnerPalette([FromBody] PaletteReceptionRequest request)
        {
            if (request == null || request.PaletteId == Guid.Empty)
            {
                return BadRequest("Données invalides : ID Palette requis.");
            }

            try
            {
                _repository.ReceptionnerPalette(request);
                return Ok(new { Message = "Palette réceptionnée avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        // GET: api/palette/transite?userId=...
        [HttpGet("transite")]
        public IActionResult GetPalettesEnTransit([FromQuery] Guid? userId)
        {
            try
            {
                List<PaletteTransitDto> palettes;

                if (userId.HasValue && userId.Value != Guid.Empty)
                {
                    palettes = _repository.GetPalettesEnTransitByUser(userId.Value);
                }
                else
                {
                    palettes = _repository.GetPalettesEnTransit();
                }

                return Ok(palettes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne: {ex.Message}");
            }
        }

        // -------------------------------------------------------------------

        // GET: api/palette/mouvement
        [HttpGet("mouvement")]
        public IActionResult GetAllMouvement([FromQuery] MouvementStockFilter filter)
        {
            try
            {
                var mouvements = _repository.GetMouvementStockPalettes(filter);
                return Ok(mouvements);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne: {ex.Message}");
            }
        }

        // GET: api/palette/mouvement/{id}
        [HttpGet("mouvement/{id}")]
        public IActionResult GetMouvementById(Guid id)
        {
            try
            {
                var mouvementStock = _repository.GetMouvementStockPaletteById(id);
                return mouvementStock != null ? Ok(mouvementStock) : NotFound("Palette introuvable.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne: {ex.Message}");
            }
        }
    }
}