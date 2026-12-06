import { Component, OnInit } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { ContractService } from '../contract.service';

@Component({
  selector: 'app-contract-add',
  templateUrl: './contract-add.component.html',
  styleUrls: ['./contract-add.component.css']
})
export class ContractAddComponent implements OnInit {
 AddContractForm:FormGroup;
  constructor(private contractService:ContractService,private router:Router) { }

  ngOnInit(): void {
  }

}
