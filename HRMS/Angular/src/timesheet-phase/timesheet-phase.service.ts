import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Timesheetphase } from 'src/app/models/TimeSheetPhase';
import { environment } from 'src/environments/environment';


@Injectable({
  providedIn: 'root'
})
export class TimesheetPhaseService {
  baseUrl=environment.apiUrl;
timesheetList:Timesheetphase[]=[]
  constructor(private http:HttpClient) { }

  //getmenuitem
  getimesheetList(){
    return this.http.get<any>(`${this.baseUrl}TimeSheet_Phase`);

  }
  //get station by id
  gettimesheetid(id:number){
    return this.http.get<any>(`${this.baseUrl}TimeSheet_Phase/${id}`);

  }

  //addMenuItem
  AddTimeSheet_Phase(timephase){
    return this.http.post<any>(`${this.baseUrl}TimeSheet_Phase`,timephase);
  }
  updateTimeSheetPhase(id,timephase){
    return this.http.put<any>(`${this.baseUrl}TimeSheet_Phase/${id}`,timephase);
  }

  setTimeSheet_PhaseList(timephaselist){
 this.timesheetList=timephaselist
  }

  
  getTimeSheet_PhaseList(){
   return this.timesheetList
    }
    deletetimephase(id:number){
      return this.http.delete<any>(`${this.baseUrl}TimeSheet_Phase/${id}`);
    }
  

}




