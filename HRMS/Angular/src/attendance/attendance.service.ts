import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { map } from 'rxjs';
import { AttendanceParms } from 'src/app/models/AttendanceParams';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AttendanceService {
  baseUrl = environment.apiUrl;
 
  constructor(private http:HttpClient) { }
  attendanceparams=new AttendanceParms();

   //getmenuitem
   getCalender(){
    return this.http.get<any>(`${this.baseUrl}calender`);

  }


    //post attendance
    AddAttendance(attendance){
      return this.http.post<any>(`${this.baseUrl}attendance`,attendance);
  
    }

    getAttendanceListByEmoId(id){
      return this.http.get<any>(`${this.baseUrl}attendance/${id}`);
  
    }
    //i use it to get attendance tp signout
    getAttendanceOfEmployeeOfToday( id:number){
      return this.http.get<any>(`${this.baseUrl}attendance/date/${id}`);

    }

    //add signout to leave
   UpadteAttendance(attendanceid:number,attendance){
    return this.http.put<any>(`${this.baseUrl}attendance/${attendanceid}`,attendance);
   }

   getAttendanceByMonthEmpid(){

    var params=new HttpParams();

    if(this.attendanceparams.employeeId !=0){
      params=params.append("employeeId",this.attendanceparams.employeeId.toString())
    }
    if(this.attendanceparams.month !=0){
      params=params.append("month",this.attendanceparams.month.toString())
    }

    if(this.attendanceparams.year !=0){
      params=params.append("year",this.attendanceparams.year.toString())
    }
    return this.http.get<any>(`${this.baseUrl}attendance/date`, {
      observe: 'response',
      params,
    }).pipe(map((res)=>{
      return res.body;
    }))


   }
   setAttendanceparams(params){
    this.attendanceparams=params
   }
   getattendanceParams(){
    return this.attendanceparams;
   }


}
