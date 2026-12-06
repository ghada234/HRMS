import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { Calender } from 'src/app/models/Calender';
import { AttendanceType } from 'src/app/models/Enum/AttendanceType';
import { SecurityService } from 'src/security/security.service';
import { AttendanceService } from '../attendance.service';

@Component({
  selector: 'app-leave',
  templateUrl: './leave.component.html',
  styleUrls: ['./leave.component.css']
})
export class LeaveComponent implements OnInit {
  userId:number;
  leaveForm:FormGroup;
  calenders:Calender[]
  attendid:number;
  isSignOut:boolean=false
  signOutStatus = [
    { name: 'Regular', value: 1 },
    { name: ' Casual', value: 2 },
    { name: ' Meeting', value: 2 },

  ];

  constructor(private attendance:AttendanceService,private securityservice:SecurityService,private translate:TranslateService,private toatr:ToastrService) { }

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
this.getCalender()
    this.getAttendanceByDay()
    this.CreateAttendanceForm()


  }
 
  getAttendanceByDay(){
    this.attendance.getAttendanceOfEmployeeOfToday(this.userId).subscribe(res=>{
      if(res){
        console.log(res)
        this.attendid=res.id;
        if(res.signOut){
          this.isSignOut=true;
        }
      }
    },error=>{
      console.log(error)
    })
  }

  CreateAttendanceForm() {
    this.leaveForm = new FormGroup({
      // calenderId: new FormControl("", Validators.required),
      signOutStatus: new FormControl("",Validators.required),
      signOutDescribtion: new FormControl("", Validators.required),
      signOutDuration:new FormControl("", Validators.required),
     



    })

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
  onsubmit(){
    this.attendance.UpadteAttendance(this.attendid,this.leaveForm.value).subscribe(res=>{
      if(res){
        this.toatr.success("leave suceess")
      }
    },error=>{
      this.toatr.error('leave failed')
    })
    
  }

  getAttendTypeValues(): AttendanceType[] {

   
    var exittypes=Object.values(AttendanceType).filter(value => typeof value === 'number') as AttendanceType[];
    
    return exittypes
        
       
      }

      get signoutControl() {
        return this.leaveForm.get('signOutStatus');
      }
}
