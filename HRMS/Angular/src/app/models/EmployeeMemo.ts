export interface EmployeeMemo {
    id: number;
    title: string;
    date: string;
    describtion: string;
    fromEmployeeId: number;
    creationDate: string;
    addedBy: number;
    addedByFirstName: string;
    addedByMiddleName: string;
    addedByLastName: string;
    fromEmployeeFirstName: string;
    fromEmployeeMiddleName: string;
    fromEmployeeLastName: string;
    empIds: number[];
}