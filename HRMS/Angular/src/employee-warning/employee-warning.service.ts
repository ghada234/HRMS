import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Warning } from 'src/app/models/Warning';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class EmployeeWarningService {
  baseUrl=environment.apiUrl;
  WarningList:Warning[]=[]
  constructor(private http:HttpClient) { }


    //getmenuitem
    getWarningList(){
      return this.http.get<any>(`${this.baseUrl}warning`);
  
    }
    //get station by id
    getWarningByid(id:number){
      return this.http.get<any>(`${this.baseUrl}warning/${id}`);
  
    }
  
    //////////////////////////
    
    AddWarning(warning){
      return this.http.post<any>(`${this.baseUrl}warning`,warning);
    }
    EditWarning(id,warning){
      return this.http.put<any>(`${this.baseUrl}warning/${id}`,warning);
    }
  
    setwarning(warningList){
       this.WarningList=warningList;
    }
  
    
    getwarninglist(){
     return this.WarningList;
      }

      getEmployees(id:number){
        return this.http.get<any>(`${this.baseUrl}getemployeesbywarning/${id}`);
  
      }
  
  
}
