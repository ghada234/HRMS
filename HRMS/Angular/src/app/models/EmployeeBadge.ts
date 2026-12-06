export interface EmployeeBadge {
    id: number;
    toEmployeeId: number;
    addedBy: number;
    creationDate: string;
    addedByFirstName: string;
    addedByMiddleName: string;
    addedByLastName: string;
    type: number;
    employeeFirstName: string;
    employeeMiddleName: string;
    employeeLastName: string;
    photoPath:string;
    email:string
}