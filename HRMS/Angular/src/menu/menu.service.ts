import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { MenuItem } from 'src/app/models/MenuItem';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class MenuService {
  menuItems:MenuItem[]=[]

  baseUrl=environment.apiUrl;
  constructor(private http:HttpClient) { 


  }

  //getmenuitem
  getMenuItem(){
    return this.http.get<any>(`${this.baseUrl}menuitem`);

  }

  getMenuItemBy(id){
    return this.http.get<any>(`${this.baseUrl}menuitem/${id}`);

  }
  //addMenuItem
  AddMenuItem(menuitem){
    return this.http.post<any>(`${this.baseUrl}menuitem`,menuitem);
  }
  EditMenuItem(id,menu){
    return this.http.put<any>(`${this.baseUrl}menuitem/${id}`,menu);
  }


  getmenuitems(){
    return this.menuItems;
  }
setmenuitems(items){
  this.menuItems=items;
}

}
