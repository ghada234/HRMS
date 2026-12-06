import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Project } from 'src/app/models/Project';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ProjectService {
  baseUrl=environment.apiUrl;
  ProjecstList:Project[]=[]
  constructor(private http:HttpClient) { }
  //getmenuitem
  getProjectList(){
    return this.http.get<any>(`${this.baseUrl}project`);

  }
  //get station by id
  getProjectByid(id:number){
    return this.http.get<any>(`${this.baseUrl}project/${id}`);

  }

  //addMenuItem
  AddProject(project){
    return this.http.post<any>(`${this.baseUrl}project`,project);
  }

  setprojectList(project){
    this.ProjecstList=project;
    }
  
    
    getprojectList(){
     return this.ProjecstList
      }
     
      deleteproject(id:number){
        return this.http.delete<any>(`${this.baseUrl}project/${id}`);
      }
      EditProject(id,project){
        return this.http.put<any>(`${this.baseUrl}project/${id}`,project);
       } 
    

       //getemployeelistof every project
       getEmployeesProjetc(id:number){
        return this.http.get<any>(`${this.baseUrl}project/employees/${id}`);
       }

}
