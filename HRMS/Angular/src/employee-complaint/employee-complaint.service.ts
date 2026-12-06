import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Complaint } from 'src/app/models/Complaint';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class EmployeeComplaintService {


  ComplaintList:Complaint[]=[];
  baseUrl=environment.apiUrl;
  constructor(private http:HttpClient) { 

  }

   //getmenuitem
   getEmployeeComplaintList(){
    return this.http.get<any>(`${this.baseUrl}compilaints`);

  }
  //get station by id
  getEmployeeComplaintByid(id:number){
    return this.http.get<any>(`${this.baseUrl}compilaints/${id}`);

  }

  //////////////////////////
  
  AddEmployeeComplaint(Complaint){
    return this.http.post<any>(`${this.baseUrl}compilaints`,Complaint);
  }
  EditEmployeeComplaint(id,complaint){
    return this.http.put<any>(`${this.baseUrl}compilaints/${id}`,complaint);
  }

  setemplyeecomplaintList(Complaint){
  this.ComplaintList=Complaint;
  }

  
  getemplyeecomplaintist(){
   return this.ComplaintList
    }

    getEmployees(id:number){
      return this.http.get<any>(`${this.baseUrl}getemployeesbycompilaints/${id}`);

    }


}
