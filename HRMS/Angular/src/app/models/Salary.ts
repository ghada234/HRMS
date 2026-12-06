import { SalaryDetail } from "./SalaryDetail";

export interface Salary{
    id: number;
    currencyType: number;
    taxDeductions: number;
    annualGrossSalary: number;
    estimatedMonthlySalary: number;
    salaryDetails: SalaryDetail[];
}