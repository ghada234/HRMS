import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { BehaviorSubject, map, ReplaySubject } from 'rxjs';
import { UserDecoded } from 'src/app/models/UserDecoded';
import { JwtDecodeService } from 'src/Core/Services/jwt-decode.service';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class SecurityService {
  baseUrl=environment.apiUrl;


  private currentlang=new BehaviorSubject<string>(null);

  private currentUserSource=new ReplaySubject<UserDecoded>(1);

  //observable current user
  currentlang$=this.currentlang.asObservable();
  curentUser$=this.currentUserSource.asObservable();

  constructor(private http:HttpClient,private jwtservice:JwtDecodeService,private router:Router) { }

  setlanguage(lang){
    this.currentlang.next(lang);
  }
  getlanguage(){

  }


  login(loginParams){

    return this.http.post<any>(`${this.baseUrl}security`,loginParams).pipe(map((user:any)=>{
      localStorage.setItem('token-user',user.token);
      // this.currentAdminSource.next(admin);
      var DecodedUser:UserDecoded=this.jwtservice.DecodeToken(user.token);
      DecodedUser.permissionObject=JSON.parse(DecodedUser.Permission);
    
      this.currentUserSource.next(DecodedUser);
      

      // console.log(this.jwtservice.DecodeToken(user.token))



      
       
    }));

  }
  SetCurrentUser(user:UserDecoded){
    this.currentUserSource.next(user);
  }

  logout(){
    localStorage.removeItem("token-user");
    this.currentUserSource.next(null);
    this.router.navigate(["/security/login"]);
    
  }
}
