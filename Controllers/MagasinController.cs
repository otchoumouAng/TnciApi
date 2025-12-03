using Microsoft.AspNetCore.Mvc;
using odm_api.Models;
using odm_api.Repositories;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("/api/magasin")]
    public class MagasinController : ControllerBase
    {
        private readonly MagasinRepository _repository;
        private readonly EmplacementRepository _emplacementRepository;

        public MagasinController(MagasinRepository repository, EmplacementRepository emplacementRepository)
        {
            _repository = repository;
            _emplacementRepository = emplacementRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var magasins = _repository.GetAllMagasins();
            return Ok(magasins);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var magasin = _repository.GetMagasinById(id);
            return magasin != null ? Ok(magasin) : NotFound();
        }

        // GET: /api/magasin/{id}/emplacements
        [HttpGet("{id}/emplacements")]
        public IActionResult GetEmplacementsByMagasin(int id)
        {
            try
            {
                var emplacements = _emplacementRepository.GetEmplacementsByMagasin(id);
                return Ok(emplacements);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne du serveur: " + ex.Message });
            }
        }
    }
}