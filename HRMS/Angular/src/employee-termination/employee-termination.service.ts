import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Termination } from 'src/app/models/Termination';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class EmployeeTerminationService {
  baseUrl=environment.apiUrl;
  terminationList:Termination[]=[]
  constructor(private http:HttpClient) { }

  
   //getmenuitem
   getTerminationist(){
    return this.http.get<any>(`${this.baseUrl}termination`);

  }
  //get station by id
  getTerminationByid(id:number){
    return this.http.get<any>(`${this.baseUrl}termination/${id}`);

  }

  //////////////////////////
  
  AddTerminationt(termination){
    return this.http.post<any>(`${this.baseUrl}termination`,termination);
  }
  EditEmployeeTermination(id,termination){
    return this.http.put<any>(`${this.baseUrl}termination/${id}`,termination);
  }

  settermination(terminationList){
  this.terminationList=terminationList
  }

  
  geterminationlist(){
   return this.terminationList
    }

    getEmployees(id:number){
      return this.http.get<any>(`${this.baseUrl}getemployeesbytermination/${id}`);

    }
   

}
