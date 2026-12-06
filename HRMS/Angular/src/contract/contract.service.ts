import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Contract } from 'src/app/models/Contract';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ContractService {
  baseUrl=environment.apiUrl;
  contractList:Contract[]

  constructor(private http:HttpClient) { 

  }

    //getmenuitem
    getContractsList(){
      return this.http.get<any>(`${this.baseUrl}contract`);
  
    }
    //GetContractByemployee id

    getContractsByEmolyeeId(id:number){
      return this.http.get<any>(`${this.baseUrl}contract/employee/${id}`);
  
    }


       //GetContractid
       getContractsById(id:number){
        return this.http.get<any>(`${this.baseUrl}contract/${id}`);
    
      }

      AddContractForEmployee(id:number,contract){

        return this.http.post<any>(`${this.baseUrl}contract/employee/${id}`,contract);
      }

      /////
  
    editContractBytId(id:number,contract){
      return this.http.put<any>(`${this.baseUrl}contract/${id}`,contract);
    } 
    getcontractlist(){
      return this.contractList
    }

    setContractlist(list){
this.contractList=list;
    }

  
  }




