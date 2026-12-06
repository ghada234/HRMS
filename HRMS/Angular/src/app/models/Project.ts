export interface Project {
    id:                 number;
    name:               string;
    startDate:          Date;
    endDate:            Date;
    projectDescription: string;
    contactPerson:      string;
    contactTele:        string;
    creationDate:       Date;
    addedBy:            number;
    addedByFirstName:   string;
    addedByMiddleName:  string;
    addedByLastName:    string;
    empIds:number[]
}
