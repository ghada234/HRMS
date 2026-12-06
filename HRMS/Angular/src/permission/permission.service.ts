import { HttpBackend, HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Permssion } from 'src/app/models/Permission';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PermissionService {
  baseUrl=environment.apiUrl;
  permission:Permssion[]=[]
 

  constructor(private http:HttpClient) { }

  getPermission(){
   return this.http.get<any>(`${this.baseUrl}permission`);
  }
  getPermissionById(id:number){
    return this.http.get<any>(`${this.baseUrl}permission/${id}`);
   }
   AddPermission(permission){
    return this.http.post<any>(`${this.baseUrl}permission`,permission);
   }

   EditPermission(id,permission){
    return this.http.put<any>(`${this.baseUrl}permission/${id}`,permission);
   }

   deletepermission(id:number){
    return this.http.delete<any>(`${this.baseUrl}permission/${id}`);
  }

getpermission(){
  return this.permission
}

setpermission(per){
  this.permission=per;
}

   
}
