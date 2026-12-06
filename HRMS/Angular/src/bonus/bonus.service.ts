import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class BonusService {

  baseUrl=environment.apiUrl;
  constructor(private http:HttpClient) { }



      //getmenuitem
      getBonusList(){
        return this.http.get<any>(`${this.baseUrl}bonus`);
    
      }
      //get station by id
      getBonusByid(id:number){
        return this.http.get<any>(`${this.baseUrl}bonus/${id}`);
    
      }
    
      //////////////////////////
      
      AddEmployeeBonusL(Bonus){
        return this.http.post<any>(`${this.baseUrl}bonus`,Bonus);
      }
      EditEmployeeBonus(id,Bonus){
        return this.http.put<any>(`${this.baseUrl}bonus/${id}`,Bonus);
      }
}
