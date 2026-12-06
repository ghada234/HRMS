import { SalaryItem } from "./SalaryItem";

export interface SalaryPayslip {
    id: number;
    employeeId: number;
    startDate: Date;
    endDate: Date;
    addedBy: number;
    creationDate: Date;
    totalSalary: number;
    addedByFirstName?: string;
    addedByMiddleName?: string;
    addedByLastName?: string;
    employeeFirstName?: string;
    employeeMiddleName?: string;
    employeeLastName?: string;
    employeeEmail:string;
    employeeAddress:string
    employeeMobile:string
    salaryItems: SalaryItem[];
  }