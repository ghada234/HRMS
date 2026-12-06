import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { Attendance } from 'src/app/models/Attendance';
import { EmployeeBadge } from 'src/app/models/EmployeeBadge';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { IEmployeeOfTheMonth } from 'src/app/models/EmployeeOfMonth';
import { AttendanceService } from 'src/attendance/attendance.service';
import { EmployeebadgeService } from 'src/employee-badge/employeebadge.service';
import { EmployeeOfTheMontService } from 'src/employee-of-the-month/employee-of-the-mont.service';
import { EmployeeComponent } from 'src/employee/employee/employee.component';
import { SecurityService } from 'src/security/security.service';

import { CalendarOptions } from '@fullcalendar/core'; // useful for typechecking
import dayGridPlugin from '@fullcalendar/daygrid';


@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  userId: number;
  constructor(private empofmothService: EmployeeOfTheMontService, private badgeservice: EmployeebadgeService, private securirtservice: SecurityService, private translate: TranslateService
    , private attendanceservice: AttendanceService
  ) { }
  employee: IEmployeeOfTheMonth;
  employees: EmployeeBadge[];
  attendanceList: Attendance[]

  calendarOptions: CalendarOptions = {
    initialView: 'dayGridMonth',
    plugins: [dayGridPlugin],
    displayEventEnd: true



  };
  calendarEvents: any[] = [];

  transformCalendarToEvents(attendance: Attendance[]): any[] {
    return attendance.map(attend => ({
      title: "attendance",
      start: attend.signIn,
      end:attend.signOut,
      color: 'yellow',
      // Add other event properties as needed
    }));
  }

  ngOnInit(): void {

    this.securirtservice.currentlang$.subscribe(res => {
      if (res) {
        this.translate.use(res)
        console.log(res)


      }
    })
    this.securirtservice.curentUser$.subscribe(res => {
      if (res) {
        this.userId = res.Id;
      }
    })

    this.getEmpOfMonth();
    this.getEmployeeBadge()
    this.getattendancebyemp()
  }

  getEmpOfMonth() {
    this.empofmothService.getEmolyeeofTheMonth().subscribe(res => {
      if (res) {
        console.log(res)
        this.employee = res;
      }
    }, error => {
      console.log(error)
    })
  }

  getEmployeeBadge() {
    this.badgeservice.getBadge().subscribe(res => {
      if (res) {
        console.log(res)
        this.employees = res

      }
    }, error => {
      console.log(error)
    })
  }


  getattendancebyemp() {
    this.attendanceservice.getAttendanceListByEmoId(this.userId).subscribe(res => {


      if (res) {

        console.log(res)
        this.attendanceList = res;
        this.calendarEvents = this.transformCalendarToEvents(res);

      }
    }, error => {
      console.log(error)
    })


  }
}