export interface Contract {
    id:number;
    type:number;
    hireDate:            Date;
    contractTitle:       string;
    employeeTitle:       string;
    contractDescription: string;
    employeeId:          number;
    jobTitleId:          number;
    creationDate:        Date;
    addedBy:             number;
    stationsId:          number;
    departmentId:        number;
    isLastContract:      boolean;
    salary_Id:           number;
    jobTitleName:        string;
    employeeFirstName:   string;
    employeeMiddleName:  string;
    employeeLastName:    string;
    stationsName:        string;
    departmentName:      string;
    addedByFirstName:    string;
    addedByMiddleName:   string;
    addedByLastName:     string;
}
