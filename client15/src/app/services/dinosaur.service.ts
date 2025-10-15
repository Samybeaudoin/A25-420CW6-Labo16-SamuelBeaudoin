import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { lastValueFrom } from 'rxjs';
import { Dinosaur } from '../models/dinosaur';
import { Zookeeper } from '../models/zookeeper';
import { Incident } from '../models/incident';
import { DomSanitizer } from '@angular/platform-browser';

const domain = "https://localhost:7298/";

@Injectable({
  providedIn: 'root'
})
export class DinosaurService {

  constructor(public http : HttpClient) { }

  async postDinosaur(name : string, specie : string, id : number) : Promise<Dinosaur>{

    // À compléter
        let dinosaurDTO = {
          Name : name,
          ZookeeperId : id,
          Specie : specie
        };
    let x = await lastValueFrom(this.http.post<any>(`${domain}api/Dinosaurs/PostDinosaur`, dinosaurDTO));
    console.log(x);

    // À retirer
    return x;


  }

  async getDinosaurs() : Promise<Dinosaur[]>{

    let x = await lastValueFrom(this.http.get<Dinosaur[]>(domain + "api/Dinosaurs/GetDinosaur"));
    console.log(x);
    return x;

  }

  async deleteDinosaur(id : number){

    // À compléter
            let x = await lastValueFrom(this.http.delete<any>(`${domain}api/Dinosaurs/DeleteDinosaur/${id}`));
    console.log(x);

  }

  async postZookeeper(name : string) : Promise<Zookeeper>{

    // À compléter
        let zookeeper = new Zookeeper(0,name);
    let x = await lastValueFrom(this.http.post<any>(`${domain}api/Zookeepers/PostZookeeper`, zookeeper));
    console.log(x);

    // À retirer
    return x;

  }

  async getZookeepers() : Promise<Zookeeper[]>{

    let x = await lastValueFrom(this.http.get<any>(domain + "api/Zookeepers/GetZookeeper"));
    console.log(x);
    return x;

  }

  async deleteZookeeper(id : number){

    // À compléter
        let x = await lastValueFrom(this.http.delete<any>(`${domain}api/Zookeepers/DeleteZookeeper/${id}`));
    console.log(x);

  }

  async postIncident(description : string, nbCasualties : number, ids : number[]) : Promise<void>{

        // À compléter
        let IncidentDTO = {
          NbCasualties : nbCasualties,
          Description : description,
          DinosaursId : ids
        };
    let x = await lastValueFrom(this.http.post<any>(`${domain}api/Incidents/PostIncident`, IncidentDTO));
    console.log(x);



  }

}
