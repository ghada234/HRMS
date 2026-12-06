export interface TimeSheetRecord {
    id:                    number;
    date:                  Date;
    note:                  string;
    requiredTimeInMinuts:  number;
    timeSheet_PhaseId:     number;
    employeeId:            number;
    creationDate:          Date;
    projectsId:            number;
    employeeFirstName:     string;
    employeeMiddleName:    string;
    employeeLastName:      string;
    timeSheet_PhaseName:   string;
    timeSheet_ProjectName: string;
}
