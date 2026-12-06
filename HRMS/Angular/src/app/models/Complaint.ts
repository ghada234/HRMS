export interface Complaint {
    id: number;
    fromEmployeeId: number;
    title: string;
    date: string;
    describtion: string;
    empIds: number[];
    creationDate: string;
    addedBy: number;
    addedByFirstName: string;
    addedByMiddleName: string;
    addedByLastName: string;
    fromEmployeeFirstName: string;
    fromEmployeeMiddleName: string;
    fromEmployeeLastName: string;
}