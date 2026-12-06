import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class EmployeebadgeService {
  baseUrl = environment.apiUrl;
  constructor(private http:HttpClient) { }


  Addbadge(badge){
    return this.http.post<any>(`${this.baseUrl}badges`,badge);
  }

  getBadge(){
    return this.http.get<any>(`${this.baseUrl}badges`);
  }

  getBadgebyid(id){
    return this.http.get<any>(`${this.baseUrl}badges/${id}`);
  }

  editBadgebyid(id,badge){
    return this.http.put<any>(`${this.baseUrl}badges/${id}`,badge);
  }
}
