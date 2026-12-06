import { Component, OnInit } from '@angular/core';
import { ResolveEnd, Router } from '@angular/router';
import { JwtDecodeService } from 'src/Core/Services/jwt-decode.service';
import { SecurityService } from 'src/security/security.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'my-app';

  constructor(private securityservice:SecurityService,private jwtservice:JwtDecodeService,private router:Router){


  }
  ngOnInit(): void {
    this.setCurrentUser()
  }

  setCurrentUser(){
     var token=localStorage.getItem("token-user");
     if(token){
    
      var DecodedUser=this.jwtservice.DecodeToken(token);
      DecodedUser.permissionObject=JSON.parse(DecodedUser.Permission);
      this.securityservice.SetCurrentUser(DecodedUser);
      this.router.events.subscribe((routerData) => {
        if(routerData instanceof ResolveEnd){ 
          console.log(routerData.url)
          
           if(routerData.url === '/security/login'){
            
            this.router.navigateByUrl("layout/dashboard")
           }
      } 
  })

    
      console.log("hi")
    


     }



  }

  
}
