import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Calendar } from '@fullcalendar/core';
import { TranslateService } from '@ngx-translate/core';
import { BsDatepickerConfig } from 'ngx-bootstrap/datepicker';
import { ToastrService } from 'ngx-toastr';
import { Calender } from 'src/app/models/Calender';
import { AttendanceType } from 'src/app/models/Enum/AttendanceType';
import { SecurityService } from 'src/security/security.service';
import { AttendanceService } from '../attendance.service';

@Component({
  selector: 'app-attend-me',
  templateUrl: './attend-me.component.html',
  styleUrls: ['./attend-me.component.css']
})
export class AttendMeComponent implements OnInit {
  calenders:Calender[]
  attenMeForm:FormGroup;
  isSignIn:boolean=false;

  public selectedDate: Date = new Date();
  public bsConfig: Partial<BsDatepickerConfig> = {
    containerClass: 'theme-dark',
    showWeekNumbers: false,
    dateInputFormat: 'YYYY-MM-DD HH:mm:ss'
  };


  calendarHeader = {
    left: 'prev,next today',
    center: 'title',
    right: 'dayGridMonth,listMonth'
  };
 
  signInStatus = [
    { name: 'Regular عادى', value: 1 },
    { name: ' Casual عارضى', value: 2 },
    { name: ' Meeting اجتماع', value: 2 },

  ];
  // Assign the calendar events retrieved from the API to this array

  constructor(private attendance:AttendanceService,private securityservice:SecurityService,private translate:TranslateService,private toatr:ToastrService) { }
userId;
  ngOnInit(): void {

    
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.securityservice.curentUser$.subscribe(res=>{
      if(res){
        this.userId=res.Id;
      }
    })
     this.getCalender();
    
    this.CreateAttendanceForm();
    this.getAttendanceByDay()
  }
  


  getCalender(){
    this.attendance.getCalender().subscribe(res=>{
      if(res){
        console.log(res)
        this.calenders=res;
       
    
      }
    },error=>{
      console.log(error)
    })
  }

  CreateAttendanceForm() {
    this.attenMeForm = new FormGroup({
      // calenderId: new FormControl("", Validators.required),
      signInStatus: new FormControl("",Validators.required),
      signInDescribtion: new FormControl("", Validators.required),
    
     



    })

  }

  onsubmit(){
    this.attenMeForm.value.EmployeeId=this.userId;
    this.attendance.AddAttendance(this.attenMeForm.value).subscribe(res=>{
      if(res){
        this.toatr.success("attendence added sucssfully")
      }
    },error=>{
      this.toatr.error("attendance faild")
    })
  }

  
  getAttendanceByDay(){
    this.attendance.getAttendanceOfEmployeeOfToday(this.userId).subscribe(res=>{
      if(res){
        console.log(res)
       if(res.signIn){
        this.isSignIn=true;
       }
      }
    },error=>{
      console.log(error)
    })
  }

  getAttendTypeValues(): AttendanceType[] {

   
    var exittypes=Object.values(AttendanceType).filter(value => typeof value === 'number') as AttendanceType[];
    
    return exittypes
        
       
      }

      get signinControl() {
        return this.attenMeForm.get('signInStatus');
      }
    

}
