import { Component, OnInit } from '@angular/core';
import { SecurityService } from 'src/security/security.service';

@Component({
  selector: 'app-unauthorized',
  templateUrl: './unauthorized.component.html',
  styleUrls: ['./unauthorized.component.css']
})
export class UnauthorizedComponent implements OnInit {

  authorized:boolean=false
  constructor(private securityservice:SecurityService) { }

  ngOnInit(): void {
    this.securityservice.curentUser$.subscribe(res=>{
      if(res){
        this.authorized=true;
      }
    })
  }

}
