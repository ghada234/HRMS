import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class EmployeeOfTheMontService {
  baseUrl=environment.apiUrl;
  constructor(private http:HttpClient) { }


  AddEmployeeOfMonth(empofmonth){
    return this.http.post<any>(`${this.baseUrl}EmployeeOfTheMonth`,empofmonth);
  }

  getEmolyeeofTheMonth(){
    return this.http.get<any>(`${this.baseUrl}EmployeeOfTheMonth`);
  }


}

