using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using serveur15.Data;
using serveur15.Models;
using serveur15.Models.DTOs;
using serveur15.Services;
//using serveur15.Models.DTOs;

namespace serveur15.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class IncidentsController : ControllerBase
    {
       
        private readonly IncidentService _Incidentservice;

        private readonly DinosaurService _DinosaurService;


        public IncidentsController(IncidentService service, DinosaurService dinosaurService)
        {
            
            _Incidentservice = service;
            _DinosaurService = dinosaurService;
        }

        // PostIncident
        [HttpPost]
        public async Task<ActionResult<Incident>> PostIncident(IncidentDTO incidentDTO)
        {
            // On préparer une liste pour tous les ingrédients de la recette
            List<Dinosaur> dinosaurs = new List<Dinosaur>();

            // On tente de trouver chacun des ingrédients avec les ids fournis
            foreach (int id in incidentDTO.DinosaursId)
            {

                Dinosaur? d = await _DinosaurService.Get(id);

                // Ingrédient inexistant ? On arrête tout ! On ne veut pas créer une recette incohérente.
                if (d == null) return NotFound(new { Message = "Aucun dinosaur n'existe avec l'id " + id + "." });

                dinosaurs.Add(d);
            }

            // On crée la Recipe en se servant de la liste d'ingrédients préaprées
            Incident incident = new Incident { Id = 0, Date = incidentDTO.Date, Description = incidentDTO.Description, NbCasualties = incidentDTO.NbCasualties, InvolvedDinosaurs = dinosaurs };

            // On l'ajoute à la base de données
             await _Incidentservice.Create(incident);

            // On retourne la nouvelle Recipe créée à l'application client
            // On aurait aussi pu faire « return NoContent() », au choix !
            return Ok(incident);

        }
    }
}
