import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { TimeSheetRecord } from 'src/app/models/TimeSheetRecord';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TimesheetRecordService {
  baseUrl=environment.apiUrl;
timesheetRecordList:TimeSheetRecord[]=[]
  constructor(private http:HttpClient) { }

    //getmenuitem
    getimesheetList(){
      return this.http.get<any>(`${this.baseUrl}TimeSheet_Record`);
  
    }
    //get station by id
    gettimesheetid(id:number){
      return this.http.get<any>(`${this.baseUrl}TimeSheet_Record/${id}`);
  
    }
  
    //addMenuItem
    AddTimeSheet_record(timerecord){
      return this.http.post<any>(`${this.baseUrl}TimeSheet_Record`,timerecord);
    }

    EditTimeSheet_record(id,timerecord){
      return this.http.put<any>(`${this.baseUrl}TimeSheet_Record/${id}`,timerecord);
    }
  
    setTimeSheet_recordList(timerecordlist){
   this.timesheetRecordList=timerecordlist
    }
  
    
    getTimeSheet_recordList(){
     return this.timesheetRecordList
      }
      deletetimerecord(id:number){
        return this.http.delete<any>(`${this.baseUrl}TimeSheet_Record/${id}`);
      }
    
    


}
