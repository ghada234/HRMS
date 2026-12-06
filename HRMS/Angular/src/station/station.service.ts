import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Station } from 'src/app/models/Station';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class StationService {
  baseUrl=environment.apiUrl;
  StationList:Station[]=[]
  constructor(private http:HttpClient) { }

  //getmenuitem
  getStationList(){
    return this.http.get<any>(`${this.baseUrl}station`);

  }
  //get station by id
  getStationByid(id:number){
    return this.http.get<any>(`${this.baseUrl}station/${id}`);

  }

  //addMenuItem
  AddStation(station){
    return this.http.post<any>(`${this.baseUrl}station`,station);
  }
  Editstation(id,station){
    return this.http.put<any>(`${this.baseUrl}station/${id}`,station);
  }

  setStationList(stationlist){
  this.StationList=stationlist;
  }

  
  getstationList(){
   return this.StationList
    }
   
    deletestation(id:number){
      return this.http.delete<any>(`${this.baseUrl}station/${id}`);
    }
  
  
}



