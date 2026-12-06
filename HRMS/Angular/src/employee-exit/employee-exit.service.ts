import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { EmployeeExit } from 'src/app/models/EmployeeExit';
import { environment } from 'src/environments/environment';


@Injectable({
  providedIn: 'root'
})
export class EmployeeExitService {
  baseUrl=environment.apiUrl;
  employeeExitList:EmployeeExit[]=[]
  constructor(private http:HttpClient) { 

  }


   //getmenuitem
   getEmployeeExitList(){
    return this.http.get<any>(`${this.baseUrl}exit`);

  }
  //get station by id
  getEmployeeExitByid(id:number){
    return this.http.get<any>(`${this.baseUrl}exit/${id}`);

  }

  //////////////////////////
  
  AddEmployeeExit(exit){
    return this.http.post<any>(`${this.baseUrl}exit`,exit);
  }
  EditEmployeeExit(id,exit){
    return this.http.put<any>(`${this.baseUrl}exit/${id}`,exit);
  }

  setemplyeeexitlist(employeeexitlist){
  this.employeeExitList=employeeexitlist
  }

  
  getemplyeeexitlis(){
   return this.employeeExitList
    }


   
  


}
