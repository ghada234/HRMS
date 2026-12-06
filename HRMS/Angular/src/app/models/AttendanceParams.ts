export class AttendanceParms{

    
    employeeId:number=1;
    public month:number;
    public year :number;

    constructor() {
        const currentDate = new Date();
        this.month = currentDate.getMonth() + 1;
        this.year = currentDate.getFullYear();
      }
}