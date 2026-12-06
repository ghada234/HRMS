import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class LoanService {
  baseUrl=environment.apiUrl;
  constructor(private http:HttpClient) { }


   //getmenuitem
   getLoanList(){
    return this.http.get<any>(`${this.baseUrl}loan`);

  }
  //get station by id
  getloanByid(id:number){
    return this.http.get<any>(`${this.baseUrl}loan/${id}`);

  }

  //////////////////////////
  
  AddEmployeeloan(loan){
    return this.http.post<any>(`${this.baseUrl}loan`,loan);
  }
  EditEmployeeLoan(id,loan){
    return this.http.put<any>(`${this.baseUrl}loan/${id}`,loan);
  }


}
