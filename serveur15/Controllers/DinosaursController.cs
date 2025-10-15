using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using serveur15.Data;
using serveur15.Models;
using serveur15.Models.DTOs;
using serveur15.Services;
//using serveur15.Models.DTOs;

namespace serveur15.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DinosaursController : ControllerBase
    {
        

        private readonly DinosaurService _dinosaurService;

        private readonly ZookeeperService _zookeeperService;

        private readonly IncidentService _incidentService;


        public DinosaursController(DinosaurService dinosaurService, ZookeeperService zookeeperService, IncidentService incidentService)
        {
            
            _dinosaurService = dinosaurService;
            _zookeeperService = zookeeperService;
            _incidentService = incidentService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Dinosaur>>> GetDinosaur()
        {
            List<Dinosaur>? dinosaurs = await _dinosaurService.GetAll();
            if (dinosaurs == null) return StatusCode(StatusCodes.Status500InternalServerError);

            return Ok(dinosaurs);
        }

        // PostDinosaur
        [HttpPost]
        public async Task<ActionResult<Dinosaur>> PostDinosaur(DinosaurDTO dinosaurDTO)
        {
            // On essaye de trouver le Post qui possède l'id fourni
            Zookeeper? zookeeper = await _zookeeperService.Get(dinosaurDTO.ZookeeperId);

            // Aucun Post n'a été trouvé avec cet id ? On s'arrête ici, on ne veut pas créer un Comment incohérent
            if (zookeeper == null) return NotFound(new { Message = "Ce zookeeper n'existe pas. Il a peut-être été supprimé ?" });

            // On crée le Comment en se servant du Post trouvé
            Dinosaur dinosaur = new Dinosaur { Id = 0, Name = dinosaurDTO.Name, Specie = dinosaurDTO.Specie, Zookeeper = zookeeper};

            // On l'ajoute à la base de données
            await _dinosaurService.Create(dinosaur);

            // On retourne le nouveau commentaire créé à l'application client
            // On aurait aussi pu faire « return NoContent() », au choix !
            return Ok(dinosaur);
        }

        // DeleteDinosaur
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDinosaur(int id)
        {
            // Chercher le post avec l'id fourni
            Dinosaur? dinosaur = await _dinosaurService.Get(id);

            // Il n'existe pas ? On arrête ici
            if (dinosaur == null) return NotFound();
            
            foreach (Incident i in dinosaur.Incidents)
            {
                if (i.InvolvedDinosaurs.Count == 1)
                {
                    i.InvolvedDinosaurs.Remove(dinosaur);
                    await _incidentService.Delete(i.Id);
                }
            }


            // Supprimer le post et enfin, sauvegarder tous les changements
            await _dinosaurService.Delete(id);

            return Ok(new { Message = "Suppression du Dinosaur complétée !" });
        }
    }
}
