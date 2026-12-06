import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { Contract } from 'src/app/models/Contract';
import { ContractService } from 'src/contract/contract.service';
import { SecurityService } from 'src/security/security.service';

@Component({
  selector: 'app-contract-detail',
  templateUrl: './contract-detail.component.html',
  styleUrls: ['./contract-detail.component.css']
})
export class ContractDetailComponent implements OnInit {

  constructor(private contractservice:ContractService, private route:ActivatedRoute,private securityservice:SecurityService,private translate:TranslateService) { }
 contract:Contract
  ngOnInit(): void {
    this.securityservice.currentlang$.subscribe(res=>{
      if(res){
        this.translate.use(res)
      }
    })
    
    this.getcontractDetail()
  }
  getcontractDetail(){
    this.contractservice.getContractsById(+this.route.snapshot.paramMap.get("id")).subscribe(res=>{
      if(res){
        console.log(res)
        this.contract=res
      }
    })
  }

}
