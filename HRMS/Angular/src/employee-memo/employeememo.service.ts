import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';
import { EmployeeMemo } from 'src/app/models/EmployeeMemo';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class EmployeememoService {
EmployeeMemoList:EmployeeMemo[];
  baseUrl=environment.apiUrl;

  constructor(private http:HttpClient) { }

  //getmenuitem
  getEmployeeMemoList(){
    return this.http.get<any>(`${this.baseUrl}memo`);

  }
  //get station by id
  getEmployeeMemoByid(id:number){
    return this.http.get<any>(`${this.baseUrl}memo/${id}`);

  }

  //////////////////////////
  
  AddEmployeeMemo(exit){
    return this.http.post<any>(`${this.baseUrl}memo`,exit);
  }
  EditEmployeeMemo(id,exit){
    return this.http.put<any>(`${this.baseUrl}memo/${id}`,exit);
  }

  setemplyeememolist(memo){
  this.EmployeeMemoList=memo;
  }

  
  getemplyeememolis(){
   return this.EmployeeMemoList
    }

    getEmployees(id:number){
      return this.http.get<any>(`${this.baseUrl}getemployeesbymemo/${id}`);

    }
   


}
