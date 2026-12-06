  
  
  
  
  export interface EmployeeDetail {
    id: number;
    firstName: string;
    middleName: string;
    lastName: string;
    // genderType: string | null;
    gender: number;
    // matrialSatusType: number;

    martialStatus:number 
    photoPath: string;
    birthDate: Date;
    password: string;
    email: string;
    city: string;
    countryName: string;
    countryId: number;
    address: string;
    province: string;
    homePhoneNumber: string;
    mobileNumber: string;
    officePhoneNumber: string;
    emergancyContactPersonName: string;
    emergancyContactPersonMobile: string;
    creationDate:Date;
    addedByFirstName:string;
    addedByLastName:string;
    IsEmployeeOfMonth?:boolean;
    jobTitleIds:number[]
}