import { Component, OnInit } from '@angular/core';
import { Contract } from 'src/app/models/Contract';
import { ContractService } from '../contract.service';

@Component({
  selector: 'app-contract',
  templateUrl: './contract.component.html',
  styleUrls: ['./contract.component.css']
})
export class ContractComponent implements OnInit {


  contractList:Contract[];
  constructor(private contrctservice:ContractService) { }

  ngOnInit(): void {
    this.getContractList();
  }


  getContractList(){
    this.contrctservice.getContractsList().subscribe(res=>{
      if(res){
        this.contractList=res;
        console.log(res)

      }
    },error=>{
      console.log(error)
    })
  }
}
