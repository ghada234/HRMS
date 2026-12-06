import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { map } from 'rxjs';
import { Employees } from 'src/app/models/Employee';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';

import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class EmployeeService {
  baseUrl = environment.apiUrl;
  employees: EmployeeDetail[] = [];
  employeeDetail: EmployeeDetail;


  constructor(private http: HttpClient) { }

  // get employee methods
  getEmployees() {
    return this.http.get<EmployeeDetail[]>(`${this.baseUrl}employee`).pipe(
      map((response) => {
        this.employees = response;
        return response;
      })
    );
  }
  //get employee by id
  getemployeeDetail(id: number) {
    return this.http.get<EmployeeDetail>(`${this.baseUrl}employee/${id}`).pipe(
      map((response) => {

        return response;
      })
    );

  }
  //insert Employee
  InsertNewEmployee(emp: EmployeeDetail) {
    return this.http.post<EmployeeDetail>(`${this.baseUrl}employee`, emp);
  }
  //get countries 
  GetCountries() {
    return this.http.get<any>(`${this.baseUrl}country`);
  }
  //update employee
  EditEmployee(id: number, employee) {
    return this.http.put<EmployeeDetail>(`${this.baseUrl}employee/${id}`, employee);
  }

  deleteEmployee(id: number) {
    return this.http.delete<any>(`${this.baseUrl}employee/${id}`);
  }



  getemployee() {
    return this.employees
  }

  setemployee(emp) {
    this.employees = emp;
  }
///
//getJobtitlesforevery employee
getJobTitleByEmployeeiD(id){
  return this.http.get<any>(`${this.baseUrl}employee/jobtitle/${id}`);
}


getprojectByEmployeeiD(id){
  return this.http.get<any>(`${this.baseUrl}employee/project/${id}`);
}

}