export interface IEmployeeOfTheMonth {
    id: number;
    toEmployeeId: number;
    creationDate: string;
    addedBy: number;
    addedByFirstName: string;
    addedByMiddleName: string;
    addedByLastName: string;
    employeeFirstName: string;
    employeeMiddleName: string;
    employeeLastName: string;
    photoPath:string;
    email:string;
}

export class EmployeeOfTheMonth {
  
    toEmployeeId: number;
 
    addedBy: number;

    addedByFirstName: string="";
    addedByMiddleName: string="";
    addedByLastName: string="";
    employeeFirstName: string=""
    employeeMiddleName: string=""
    employeeLastName: string=""

    creationDate: string;
    
}