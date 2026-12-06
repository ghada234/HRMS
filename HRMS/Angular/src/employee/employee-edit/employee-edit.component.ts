import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { FileUploader } from 'ng2-file-upload';
import { ToastrService } from 'ngx-toastr';
import { Contract } from 'src/app/models/Contract';
import { Departmnet } from 'src/app/models/Department';
import { EmployeeDetail } from 'src/app/models/EmployeeDetail';
import { ContractType } from 'src/app/models/Enum/ContarctType';
import { JobTitle } from 'src/app/models/JobTitle';
import { Station } from 'src/app/models/Station';
import { ContractService } from 'src/contract/contract.service';
import { DepartementService } from 'src/departement/departement.service';
import { environment } from 'src/environments/environment';
import { JobTitleService } from 'src/job-title/job-title.service';
import { SecurityService } from 'src/security/security.service';
import { StationService } from 'src/station/station.service';
import { EmployeeService } from '../employee.service';

@Component({
  selector: 'app-employee-edit',
  templateUrl: './employee-edit.component.html',
  styleUrls: ['./employee-edit.component.css']
})
export class EmployeeEditComponent implements OnInit {

  editEmployeeForm:FormGroup;
  AddContractForm:FormGroup;
  EditContractForm:FormGroup;
  countrylist:any;
  stationList:Station[];
  departmnetList:Departmnet[];
  jobTitleList:JobTitle[]
  employee:EmployeeDetail;

  ///for image uploader

  uploader: FileUploader;
  hasBaseDropzoneOver = false;
  baseUrl = environment.apiUrl;
  id: number = +this.route.snapshot.paramMap.get('id');
  loading;
  contractList:Contract[]
  contract:Contract;
  jobtitlelist:JobTitle[];
  userId;
  @ViewChild('AddModal') addModal: ElementRef;
  constructor(private employeeservice:EmployeeService,private route:ActivatedRoute,private contractservice:ContractService
    ,private deparmnetservice:DepartementService,private stationservice:StationService,private jobtitleservice:JobTitleService,
    private toastr:ToastrService,private securityservice:SecurityService,private translate:TranslateService,private router:Router,
    private jobservice:JobTitleService
    
    ) {this.contractList=this.contractservice.getcontractlist() }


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
    this.CreateEditEmployeeForm();
    this.getJobTitleList()
    this.getCountries();
    this.GetEmployeeDetail(+this.route.snapshot.paramMap.get("id"))

    this.initializeUploader();
    this.GetContractToEmployee(+this.route.snapshot.paramMap.get("id"))

    this.CreateContractForm();
    this.getStationList()
    this.getjobtitlelist()
    this.getdeparmentist()
    this.CreateContractEditForm()

    
  }

  CreateEditEmployeeForm(){
    this.editEmployeeForm=new FormGroup({
      firstName:new FormControl("",Validators.required),
      middleName:new FormControl("",Validators.required),
      lastName:new FormControl("",Validators.required),
      birthDate:new FormControl("",Validators.required),
      password:new FormControl("",Validators.required),
      email:new FormControl("",Validators.required),
      city:new FormControl("",Validators.required),
      address:new FormControl("",Validators.required),
      province:new FormControl("",Validators.required),
      homePhoneNumber:new FormControl("",Validators.required),
      mobileNumber:new FormControl("",Validators.required),
      officePhoneNumber:new FormControl("",Validators.required),
      emergancyContactPersonName:new FormControl("",Validators.required),
      emergancyContactPersonMobile:new FormControl("",Validators.required),
     
       JobTitleIds:new FormControl("", Validators.required),
      ///////////////
      gender:new FormControl("",Validators.required),
      martialStatus:new FormControl("",Validators.required),
      countryId:new FormControl("",Validators.required),
      


    })

  }

  genderList = [
    { name: 'Male', value: 1 },
    { name: 'Female', value: 2 },
    
  ];

  matrialStatusList = [
    { name: 'Single', value: 1 },
    { name: 'Married', value: 2 },
    { name: 'Divorced', value: 3 },
    { name: 'Separated', value: 4 },
    {name: 'In-relation-ship', value: 5 },
    { name: 'Engaged', value: 6 },
    
  ];

  //get countries

  getCountries(){
    this.employeeservice.GetCountries().subscribe(res=>{
      if(res){
        console.log(res)
        this.countrylist=res;
      }
    },error=>{
      console.log(error);
    });
    
  }

  //get Employee by id

  GetEmployeeDetail( id:number){
    this.employeeservice.getemployeeDetail(id).subscribe(res=>{
      if(res){
        console.log(res);
        this.employee=res;
        this.initlaizeForm();
      }
    },error=>{
      console.log(error)
    })
   }

   //
   initlaizeForm(){
   
    this.editEmployeeForm.get('firstName').reset(this.employee?.firstName);
   
     this.editEmployeeForm.get('middleName').reset(this.employee?.middleName);
     this.editEmployeeForm.get('lastName').reset(this.employee?.lastName);
     this.editEmployeeForm.get('password').reset(this.employee?.password);
     this.editEmployeeForm.get('email').reset(this.employee?.email);
     this.editEmployeeForm.get('address').reset(this.employee?.address);
     this.editEmployeeForm.get('province').reset(this.employee?.province);
     this.editEmployeeForm.get('martialStatus').reset(this.employee?.martialStatus);
     this.editEmployeeForm.get('emergancyContactPersonMobile').reset(this.employee?.emergancyContactPersonMobile);
     this.editEmployeeForm.get('gender').reset(this.employee?.gender);
     this.editEmployeeForm.get('homePhoneNumber').reset(this.employee?.homePhoneNumber);
     this.editEmployeeForm.get('officePhoneNumber').reset(this.employee?.officePhoneNumber);
     this.editEmployeeForm.get('emergancyContactPersonName').reset(this.employee?.emergancyContactPersonName);
     this.editEmployeeForm.get('birthDate').reset(new Date(this.employee?.birthDate)); 
     this.editEmployeeForm.get('countryId').reset(this.employee?.countryId);
     this.editEmployeeForm.get('mobileNumber').reset(this.employee.mobileNumber);
     this.editEmployeeForm.get('city').reset(this.employee?.city);
     if (this.employee?.jobTitleIds) {
      this.editEmployeeForm.get('JobTitleIds').reset(this.employee.jobTitleIds);
    } else {
      this.editEmployeeForm.get('JobTitleIds').reset([]);
    }
  
   }

   //for upload photo
   fileOverBase(event){
    this.hasBaseDropzoneOver = event;

   }



   initializeUploader() {
    this.uploader = new FileUploader({
      url: this.baseUrl +'EmployeePhoto/'+this.id,

      isHTML5: true,
      allowedFileType: ['image'],
      removeAfterUpload: true,
      autoUpload: false,
      maxFileSize: 10 * 1024 * 1024,
    });

    this.uploader.onAfterAddingFile = (file) => {


      file.withCredentials = false;
      
      this.uploader.onSuccessItem = (item, response, status, headers) => {
        if (response) {
          this.loading=false;
            console.log("success")
              const responseObject = JSON.parse(response);
            this.employee.photoPath = responseObject.photoPath;
          
        }
      };

      this.uploader.onProgressItem = (progress: any) => {
        console.log("loading")
     };
    };

    
  }
  getJobTitleList(){
    this.jobservice. getMenuItem().subscribe(res=>{
   if(res){
    console.log(res);
    this.jobtitlelist=res;
   }
    })
  }

   /// for upload photo
   onsubmit(){
    var emplist=this.employeeservice.getemployee();
    const employee = emplist.find(emp => emp.id === this.id);
   
      const updatedEmployee = { ...employee, ...this.editEmployeeForm.value };
    

    this.employeeservice.EditEmployee(this.id,this.editEmployeeForm.value).subscribe(res=>{
 

      if(res){
       
        var empList=this.employeeservice.getemployee();
    
        const index = empList.findIndex(emp => emp.id === +this.route.snapshot.paramMap.get("id"));
       empList[index]=res;
      
     this.employeeservice.setemployee(empList);
       
        

        this.toastr.success("Employee Edit Sccessfully")
        // this.router.navigateByUrl("layout/employee");


      }
    },error=>{
      console.log(error);
    })


   }

   GetContractToEmployee(id:number){
    this.contractservice.getContractsByEmolyeeId(id).subscribe(res=>{
      if(res){
       this.contractservice.setContractlist(res);
        this.contractList=this.contractservice.getcontractlist();
       console.log(res)
      }
    })
   }
   ///////////////////////Contract

   //create Contract Form


   CreateContractForm(){
    this.AddContractForm=new FormGroup({
      type:new FormControl("",Validators.required),
      contractTitle:new FormControl("",Validators.required),
      contractDescription:new FormControl("",Validators.required),
      employeeTitle:new FormControl("",Validators.required),
  
      hireDate:new FormControl("",Validators.required),
      isLastContract:new FormControl("",Validators.required),

       stationsId:new  FormControl("",Validators.required),
      jobTitleId:new FormControl("",Validators.required),
     
      departmentId:new  FormControl("",Validators.required),
    
  
    
    })

  }

/////////////////////contract edit form//////////////////////////

  CreateContractEditForm(){
    this.EditContractForm=new FormGroup({
      type:new FormControl("",Validators.required),
      contractTitle:new FormControl("",Validators.required),
      contractDescription:new FormControl("",Validators.required),
      employeeTitle:new FormControl("",Validators.required),
  
      hireDate:new FormControl("",Validators.required),
      isLastContract:new FormControl(true,Validators.required),

       stationsId:new  FormControl("",Validators.required),
      jobTitleId:new FormControl("",Validators.required),
     
      departmentId:new  FormControl("",Validators.required),
  
    
    })

  }

  get stationControl() {
    return this.AddContractForm.get('stationsId');
  }

  get jobtitleControl() {
    return this.AddContractForm.get('jobTitleId');
  }
  get departmentControl() {
    return this.AddContractForm.get('departmentId');
  }
//getContractByContractid
getContractById(id){
 this.contractservice.getContractsById(id).subscribe(res=>{
  if(res){
    console.log(res);
    this.contract=res;
    this.InitializeContractEditForm()
  }
 },error=>{
  console.log(error)
 })
}


  ////initalize ContractEdit form
  InitializeContractEditForm(){
     this.EditContractForm.get('type').reset(this.contract.type);

     this.EditContractForm.get('contractTitle').reset(this.contract.contractTitle);
     this.EditContractForm.get('contractDescription').reset(this.contract.contractDescription);
     this.EditContractForm.get('employeeTitle').reset(this.contract.employeeTitle);
     this.EditContractForm.get('isLastContract').reset(this.contract.isLastContract);
     this.EditContractForm.get('stationsId').reset(this.contract.stationsId);
     this.EditContractForm.get('jobTitleId').reset(this.contract.jobTitleId);
     this.EditContractForm.get('departmentId').reset(this.contract.departmentId);
     this.EditContractForm.get('hireDate').reset((new Date(this.contract.hireDate)));

  }

  //get station list
  getStationList(){
    this.stationservice.getStationList().subscribe(res=>{
      if(res){
        this.stationList=res;
      }
    },error=>{
      console.log(error)
    })
  }


  getdeparmentist(){
    this.deparmnetservice.getDepartmentList().subscribe(res=>{
      if(res){
        this.departmnetList=res;
      }
    },error=>{
      console.log(error)
    })
  }

  getjobtitlelist(){
    this.jobtitleservice.getMenuItem().subscribe(res=>{
      if(res){
        this.jobTitleList=res;
      }
    },error=>{
      console.log(error)
    })
  }

 
  onsubmitContract(){
    this.AddContractForm.value.addedBy=this.userId;
  
   this.contractservice.AddContractForEmployee(+this.route.snapshot.paramMap.get("id"),this.AddContractForm.value).subscribe(res=>{

    if(res){
      const contract=this.contractservice.getcontractlist();
      contract.push(res);
      console.log(res);
      this.contractservice.setContractlist(contract);
      this.addModal.nativeElement.classList.remove('show');
      this.addModal.nativeElement.style.display = 'none';
      document.body.classList.remove('modal-open');
      const modalBackdrop = document.querySelector('.modal-backdrop');
      modalBackdrop.parentNode.removeChild(modalBackdrop);
      this.toastr.success("contract added successfully")

    }
   },error=>{
    this.toastr.error("contract added faild")
   })

  }

  onsubmitEditContract(){
    const contractid=this.contract.id;
    this.contractservice.editContractBytId(contractid,this.EditContractForm.value).subscribe(res=>{
      if(res){
        var contarctList=this.contractservice.getcontractlist();
    
        const index = contarctList.findIndex(emp => emp.id === this.contract.id);
      contarctList[index]=res;
      
     this.contractservice.setContractlist(contarctList)
        this.toastr.success("Contrect Edited Successfully")
      }
    },error=>{
      this.toastr.error("Contrect Edited faild")
    });
    
  }

  /////forcontract type pipe

  getContactTypeValues(): ContractType[] {

   
    var contracttypes=Object.values(ContractType).filter(value => typeof value === 'number') as ContractType[];
    
    return contracttypes
        
       
      }

}
