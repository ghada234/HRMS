import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Departmnet } from 'src/app/models/Department';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class DepartementService {
  baseUrl=environment.apiUrl;
  departmentList:Departmnet[]
  constructor(private http:HttpClient) { 

  }

    //getmenuitem
    getDepartmentList(){
      return this.http.get<any>(`${this.baseUrl}department`);
  
    }
    //get station by id
    getDepartmentByid(id:number){
      return this.http.get<any>(`${this.baseUrl}department/${id}`);
  
    }
  
    //addMenuItem
    AddDepartmnet(department){
      return this.http.post<any>(`${this.baseUrl}department`,department);
    }

    //update department
    UpdateDepartmnet(id:number,department){
      return this.http.put<any>(`${this.baseUrl}department/${id}`,department);
    }
    getdepartementList(){
return this.departmentList;
    }

    setdepartementList(depart){
  this.departmentList=depart;
          }
  }
  
    


