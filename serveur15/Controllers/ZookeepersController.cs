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
using serveur15.Services;

namespace serveur15.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ZookeepersController : ControllerBase
    {
        private readonly serveur15Context _context;

        private readonly ZookeeperService _service;

        private readonly DinosaurService _dinosaurService;

        private readonly IncidentService _incidentService;

        public ZookeepersController(serveur15Context context, ZookeeperService service, DinosaurService dinosaurService, IncidentService incidentService)
        {
            _context = context;
            _service = service;
            _dinosaurService = dinosaurService;
            _incidentService = incidentService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Zookeeper>>> GetZookeeper()
        {
            List<Zookeeper>? zookeepers = await _service.GetAll();
            if (zookeepers == null) return StatusCode(StatusCodes.Status500InternalServerError);

            return Ok(zookeepers);
        }

        // PostZookeeper

        [HttpPost]
        public async Task<ActionResult<IEnumerable<Zookeeper>>> PostZookeeper(Zookeeper zookeeper)
        {
            // On essaye de trouver le Post qui possède l'id fourni
            Zookeeper? zookeeper1 = await _service.Get(zookeeper.Id);

            // Aucun Post n'a été trouvé avec cet id ? On s'arrête ici, on ne veut pas créer un Comment incohérent
            if (zookeeper1 != null) return NotFound(new { Message = "Ce zookeeper existe déja." });

            // On l'ajoute à la base de données
            await _service.Create(zookeeper);

            // On retourne le nouveau commentaire créé à l'application client
            // On aurait aussi pu faire « return NoContent() », au choix !
            return Ok(zookeeper);
        }

        // DeleteZookeeper
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteZookeeper(int id)
        {
            // Chercher le post avec l'id fourni
            Zookeeper? zookeeper = await _context.Zookeeper.FindAsync(id);

            // Il n'existe pas ? On arrête ici
            if (zookeeper == null) return NotFound();

            if(zookeeper.Dinosaurs.Count() > 0)
            {
                foreach (Dinosaur d in zookeeper.Dinosaurs)
                {
                    if (d.Incidents.Count() > 0)
                    {
                        foreach (Incident i in d.Incidents)
                        {
                            if (i.InvolvedDinosaurs.Count == 1)
                            {
                                i.InvolvedDinosaurs.Remove(d);
                                await _incidentService.Delete(i.Id);
                            }
                            d.Incidents.Remove(i);
                        }
                    }
                    zookeeper.Dinosaurs.Remove(d);
                    await _dinosaurService.Delete(d.Id);
                }
            }


            // Supprimer le post et enfin, sauvegarder tous les changements
            await _service.Delete(zookeeper.Id);

            return Ok(new { Message = "Suppression du zookeeper complétée !" });
        }
    }
}
