export interface Attendance {
    id: number;
    employeeId: number;
    calenderId: number;
    signIn: Date
    signInDescribtion: string | null;
    signInStatus: number | null;
    signOut: Date;
    signOutDescribtion: string | null;
    signOutStatus: number | null;
    creationDate: Date;
    signOutDuration: number | null;
    employeeFirstName: string | null;
    employeeMiddleName: string | null;
    employeeLastName: string | null;
    calenderDate: string | null;
}