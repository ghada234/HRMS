import { Component, OnInit, ViewChild } from '@angular/core';
import { LangChangeEvent, TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';

import { Employees } from 'src/app/models/Employee';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { PermissionDecoded } from 'src/app/models/UserDecoded';
import { ConfirmationDialougeService } from 'src/app/Shared/ConfirmationDialouge/confirmation-dialouge.service';
import { SecurityService } from 'src/security/security.service';
import { EmployeeService } from '../employee.service';
import { DatatableComponent } from '@swimlane/ngx-datatable';
import { FormControl } from '@angular/forms';
import { debounceTime, distinctUntilChanged } from 'rxjs';

@Component({
  selector: 'app-employee',
  templateUrl: './employee.component.html',
  styleUrls: ['./employee.component.css']
})
export class EmployeeComponent implements OnInit {

  employees:EmployeeDetail[];
  permissions:PermissionDecoded[]
  datatableClass = 'ngx-datatable material';
  firstNameFilter = new FormControl('');
  lastNameFilter = new FormControl('');
  @ViewChild(DatatableComponent) table: DatatableComponent;
  

  ////////////////////////////

  options = {}
  data = [];
  columns: any = {};

  optionsBasicNoData = {}
  dataBasicNoData = [];
  columnsBasicNoData: any = {};

  optionsWithCaption = {}
  dataWithCaption = [];
  columnsWithCaption: any = {};

  columnsWithFeatures:any
  optionsWithFeatures: any
  dataWithFeatures: any
  
  optionsWithoutClass = {}
  dataWithoutClass = [];
  columnsWithoutClass: any = {};


  ////////////////////////
  constructor(private employeesevice:EmployeeService,private confirmaionBox:ConfirmationDialougeService
    ,private toastr:ToastrService,private translate:TranslateService,private securityservice:SecurityService
    ) { 
 
      // this.employees=this.employeesevice.getemployee();
    
    }

  ngOnInit(): void {
    this.getEmployees();
    //get language and set it 
    this.getcurrentloginuser()

    console.log(this.translate.currentLang);
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
        console.log(res)
        this.datatableClass = res === 'arabic' ? 'ngx-datatable material rtl-datatable' : 'ngx-datatable material';
        
      }
    })

    //filter by firstname and lastname


    this.firstNameFilter.valueChanges.pipe(
      debounceTime(300), // Add a debounce time to avoid frequent search requests
      distinctUntilChanged() // Only trigger search if the value has changed
    ).subscribe(() => {
      this.search();
    });

    this.lastNameFilter.valueChanges.pipe(
      debounceTime(300),
      distinctUntilChanged()
    ).subscribe(() => {
      this.search();
    });
    

   

    /////////////////

    this.columns = [
      { prop: 'firstName', name: 'First Name', flexGrow: 2 },
      { prop: 'lastName', name: 'Last Name', flexGrow: 2 },
      { prop: 'genderType', name: 'Gender Type', flexGrow: 2 },
      { prop: 'mobileNumber', name: 'Mobile Number', flexGrow: 2 },
      { prop: 'email', name: 'Email', flexGrow: 2 },
      { prop: 'creationDate', name: 'Creation Date', flexGrow: 2 },
      {
        name: 'Actions',
        prop: 'actions',
        flexGrow: 2,
        cellTemplate: `
          <div class="dropdown">
            <button class="btn btn-primary dropdown-toggle" type="button" data-toggle="dropdown">
              Actions
            </button>
            <div class="dropdown-menu">
              <a class="dropdown-item" href="#" (click)="editEmployee(row)">Edit</a>
              <a class="dropdown-item" href="#" (click)="deleteEmployee(row)">Delete</a>
            </div>
          </div>
        `
      },
    ];
  
    ///////////////////
    
  }
  getEmployees():any{
    this.employeesevice.getEmployees().subscribe(res=>{
      if(res){
        console.log(res)
        // this.employees=res;
        this.data=this.employeesevice.getemployee();
        this.employeesevice.setemployee(res)
           
      

      }
     
    },error=>{
      console.log(error)
    })
  }

  ////////confirmation dialouge

  openConfirmationDialog(empid: number) {
    this.confirmaionBox
      .confirm('Confirm please' ,'Do you want to delete employee')
      .then((confirmed) => {
        this.employeesevice.deleteEmployee(empid).subscribe(
          (res) => {

            this.toastr.success("employee deleted suceesfuly")
            console.log(res);
        
            // this.employees = this.employees.filter((x) => x.i !== productid);
          
          },
          (error) => {
            this.toastr.error("Can not delete employee")
          }
        );
      })
      .catch(() =>
        console.log(
          'User dismissed the dialog (e.g., by using ESC, clicking the cross icon, or clicking outside the dialog)'
        )
      );
  }

  //get currentloginuser
  getcurrentloginuser(){
    this.securityservice.curentUser$.subscribe(res=>{
      console.log("useris")
      console.log(res)
     
     if(res){
      this.permissions=res.permissionObject;
      console.log(this.permissions)

     }

    })
  }

  hasEditPermission(): boolean {
    const menuPermission = this.permissions.find(permission => permission.MenuURL == "employee");
    console.log(menuPermission.Edit)
    return menuPermission.Edit;
   

  }

  
  getCellAlignmentClass() {
    return this.translate.currentLang === 'arabic' ? 'rtl-text' : '';
  }

  
  search(): void {
    if(this.firstNameFilter.value.trim()===""&& this.lastNameFilter.value.trim()===""){
      this.getEmployees()

    }

    else{

      const filteredData = this.data.filter((row: any) =>
      row.firstName.toLowerCase().includes(this.firstNameFilter.value.toLowerCase()) &&
      row.lastName.toLowerCase().includes(this.lastNameFilter.value.toLowerCase())
    );

    // Update the 'rows' property of the datatable with the filtered data
    this.data = filteredData;

    }

  }

  // Other component code...
}


