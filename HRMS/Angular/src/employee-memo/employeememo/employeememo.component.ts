import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { EmployeeMemo } from 'src/app/models/EmployeeMemo';
import { SecurityService } from 'src/security/security.service';
import { EmployeememoService } from '../employeememo.service';

@Component({
  selector: 'app-employeememo',
  templateUrl: './employeememo.component.html',
  styleUrls: ['./employeememo.component.css']
})
export class EmployeememoComponent implements OnInit {
 
  memoList:EmployeeMemo[]=[]
  constructor(private memoservice:EmployeememoService,private route:ActivatedRoute,private securityservice:SecurityService,private translate:TranslateService) { 

    this.memoList=this.memoservice.getemplyeememolis();
  }

  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    this.getEmployeeList()

  }

getEmployeeList(){
  this.memoservice.getEmployeeMemoList().subscribe(res=>{
    if(res){
      console.log(res)
      this.memoservice.setemplyeememolist(res);
      this.memoList=this.memoservice.getemplyeememolis();


    }
  },error=>{
    console.log(error)
  })
}

}
