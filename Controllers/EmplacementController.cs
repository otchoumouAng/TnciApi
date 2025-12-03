using Microsoft.AspNetCore.Mvc;
using odm_api.Repositories;
using System;
using System.Collections.Generic;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("/api/emplacement")]
    public class EmplacementController : ControllerBase
    {
        private readonly EmplacementRepository _repository;
        private readonly MagasinRepository _magasinRepository;

        public EmplacementController(EmplacementRepository repository, MagasinRepository magasinRepository)
        {
            _repository = repository;
            _magasinRepository = magasinRepository;
        }

        // GET: /api/emplacement?status=0&magasinId=15
        [HttpGet]
        public IActionResult GetAll([FromQuery] int status = -1, [FromQuery] int magasinId = -1)
        {
            try
            {
                // Si aucun filtre n'est fourni (ou les valeurs par défaut), on utilise la nouvelle procédure optimisée
                // qui retourne tous les emplacements (actifs par défaut selon la PS)
                if (status == -1 && magasinId == -1)
                {
                    var emplacements = _repository.GetAllEmplacementsSelect();
                    return Ok(emplacements);
                }

                var result = _repository.GetAll(status, magasinId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
            }
        }

        // GET: /api/emplacement/2
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var emplacement = _repository.GetById(id);
                if (emplacement == null)
                {
                    return NotFound(new { message = $"Aucun emplacement trouvé avec l'ID {id}" });
                }
                return Ok(emplacement);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
            }
        }

        // GET: /api/emplacement/{id}/magasin
        [HttpGet("{id}/magasin")]
        public IActionResult GetMagasinByEmplacement(int id)
        {
            try
            {
                var magasin = _magasinRepository.GetMagasinByEmplacement(id);
                if (magasin == null)
                {
                    return NotFound(new { message = $"Aucun magasin trouvé pour l'emplacement {id}" });
                }
                return Ok(magasin);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
            }
        }
    }
}

