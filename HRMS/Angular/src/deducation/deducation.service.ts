
import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class DeducationService {
  baseUrl=environment.apiUrl;
  constructor(private http:HttpClient) { }



      //getmenuitem
      getdeducationList(){
        return this.http.get<any>(`${this.baseUrl}deducation`);
    
      }
      //get station by id
      getdeducationByid(id:number){
        return this.http.get<any>(`${this.baseUrl}deducation/${id}`);
    
      }
    
      //////////////////////////
      
      AddEmployeededucationL(deducation){
        return this.http.post<any>(`${this.baseUrl}deducation`,deducation);
      }
      EditEmployeededucation(id,deducation){
        return this.http.put<any>(`${this.baseUrl}deducation/${id}`,deducation);
      }
}
