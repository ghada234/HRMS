import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { JobTitle } from 'src/app/models/JobTitle';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class JobTitleService {
  baseUrl = environment.apiUrl;
  JobTitleList: JobTitle[] = []
  private jobTitleListSubject = new BehaviorSubject<JobTitle[]>([]);
  constructor(private http: HttpClient) { }

  //get jobtitleList

  getMenuItem() {
    return this.http.get<any>(`${this.baseUrl}JobTitle`);

  }

  GetMenuById(id: number) {
    return this.http.get<any>(`${this.baseUrl}JobTitle/${id}`);
  }


  AddJobTitle(title) {
    return this.http.post<any>(`${this.baseUrl}JobTitle`, title);
  }


  EditJobTitle(id,title){
    return this.http.put<any>(`${this.baseUrl}JobTitle/${id}`, title);
  }

//////////////////////////////////////////////////////////////////
  setJobTitleList(joblist) {
    this.JobTitleList = joblist;
  }


  getJobTitleList() {
    return this.JobTitleList
  }

  deleteJobTitle(id:number){
    return this.http.delete<any>(`${this.baseUrl}JobTitle/${id}`);
  }
  


}
