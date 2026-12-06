import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LayoutComponent } from 'src/Core/Components/layout/layout.component';
import { UnauthorizedComponent } from 'src/Core/Components/unauthorized/unauthorized.component';
import { PermissionAuthGuard } from './Shared/Guards/permission-auth.guard';


const routes: Routes = [

  { path: '', redirectTo: 'security/login', pathMatch: 'full' },


  { path: "security", loadChildren: () => import("src/security/security.module").then(mod => mod.SecurityModule) },

  { path: 'unauthorized', component: UnauthorizedComponent },


  {
    path: 'layout', component: LayoutComponent, children: [
      { path: "employee", loadChildren: () => import("src/employee/employee.module").then(mod => mod.EmployeeModule) },

      { path: "permission", loadChildren: () => import("src/permission/permission.module").then(mod => mod.PermissionModule) },
      { path: "menu", loadChildren: () => import("src/menu/menu.module").then(mod => mod.MenuModule) },
      { path: "jobtitle", loadChildren: () => import("src/job-title/job-title.module").then(mod => mod.JobTitleModule) },
      { path: "contract", loadChildren: () => import("src/contract/contract.module").then(mod => mod.ContractModule) },
      { path: "station", loadChildren: () => import("src/station/station.module").then(mod => mod.StationModule) },
      { path: "department", loadChildren: () => import("src/departement/departement.module").then(mod => mod.DepartementModule) },
      { path: "project", loadChildren: () => import("src/project/project.module").then(mod => mod.ProjectModule) },
      { path: "timesheetphase", loadChildren: () => import("src/timesheet-phase/timesheet-phase.module").then(mod => mod.TimesheetPhaseModule) },

      { path: "timesheetrecord", loadChildren: () => import("src/time-sheet-record/time-sheet-record.module").then(mod => mod.TimeSheetRecordModule) },

      { path: "employeexit", loadChildren: () => import("src/employee-exit/employee-exit.module").then(mod => mod.EmployeeExitModule) },

      { path: "employeememo", loadChildren: () => import("src/employee-memo/employee-memo.module").then(mod => mod.EmployeeMemoModule) },

      { path: "termination", loadChildren: () => import("src/employee-termination/employee-termination.module").then(mod => mod.EmployeeTerminationModule) },

      { path: "warning", loadChildren: () => import("src/employee-warning/employee-warning.module").then(mod => mod.EmployeeWarningModule) },

      { path: "complaint", loadChildren: () => import("src/employee-complaint/employee-complaint.module").then(mod => mod.EmployeeComplaintModule) },

      {
        path: "dashboard", canActivate: [PermissionAuthGuard],
        data: { menuURL: 'dashboard', permissionType: 'View' }
        , loadChildren: () => import("src/dash-board/dash-board.module").then(mod => mod.DashBoardModule)
      },
      { path: "empofmonth", loadChildren: () => import("src/employee-of-the-month/employee-of-the-month.module").then(mod => mod.EmployeeOfTheMonthModule) },

      {
        path: "empbadge", canActivate: [PermissionAuthGuard],
        data: { menuURL: 'empbadge', permissionType: 'View' }
        , loadChildren: () => import("src/employee-badge/employee-badge.module").then(mod => mod.EmployeeBadgeModule)
      },
      {
        path: "attendance", canActivate: [PermissionAuthGuard],
        data: { menuURL: 'attendance', permissionType: 'View' }
        , loadChildren: () => import("src/attendance/attendance.module").then(mod => mod.AttendanceModule)
      },

      {
        path: "loan", canActivate: [PermissionAuthGuard],
        data: { menuURL: 'loan', permissionType: 'View' }
        , loadChildren: () => import("src/loan/loan.module").then(mod => mod.LoanModule)
      },


      {
        path: "commission", canActivate: [PermissionAuthGuard],
        data: { menuURL: 'commission', permissionType: 'View' }
        , loadChildren: () => import("src/commission/commission.module").then(mod => mod.CommissionModule)
      },

      {
        path: "salary", canActivate: [PermissionAuthGuard],
        data: { menuURL: 'salary', permissionType: 'View' }
        , loadChildren: () => import("src/salary/salary.module").then(mod => mod.SalaryModule)
      },

      {
        path: "salarypayslip", canActivate: [PermissionAuthGuard],
        data: { menuURL: 'salarypayslip', permissionType: 'View' }
        , loadChildren: () => import("src/salarypayslip/salarypayslip.module").then(mod => mod.SalarypayslipModule)
      },


      {
        path: "deducation", canActivate: [PermissionAuthGuard],
        data: { menuURL: 'deducation', permissionType: 'View' }
        , loadChildren: () => import("src/deducation/deducation.module").then(mod => mod.DeducationModule)
      },

      {
        path: "bonus", canActivate: [PermissionAuthGuard],
        data: { menuURL: 'bonus', permissionType: 'View' }
        ,loadChildren: () => import("src/bonus/bonus.module").then(mod => mod.BonusModule)
      },



    ]
  }



];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})

export class AppRoutingModule { }
