import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class SalarypayslipService {
  baseUrl=environment.apiUrl;
  constructor(private http:HttpClient) { }


  getSalaryList(){
    return this.http.get<any>(`${this.baseUrl}SalaryPayslip`);

  }
  //get station by id
  getSalaryByid(id:number){
    return this.http.get<any>(`${this.baseUrl}SalaryPayslip/${id}`);

  }

  //addMenuItem
  AddSalary(Salary){
    return this.http.post<any>(`${this.baseUrl}SalaryPayslip`,Salary);
  }

  Editsalary(id,salary){
    return this.http.put<any>(`${this.baseUrl}SalaryPayslip/${id}`,salary);
  }


}
