import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ComissionService {
  baseUrl=environment.apiUrl;
  constructor(private http:HttpClient) { }

     //getmenuitem
     getComList(){
      return this.http.get<any>(`${this.baseUrl}Comission`);
  
    }
    //get station by id
    getComByid(id:number){
      return this.http.get<any>(`${this.baseUrl}Comission/${id}`);
  
    }
  
    //////////////////////////
    
    AddEmployeeComL(com){
      return this.http.post<any>(`${this.baseUrl}Comission`,com);
    }
    EditEmployeeCom(id,com){
      return this.http.put<any>(`${this.baseUrl}Comission/${id}`,com);
    }
  
}
