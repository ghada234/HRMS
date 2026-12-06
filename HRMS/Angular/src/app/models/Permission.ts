
export interface Permssion
    {
        id:number;
        canView: boolean,
        canInsert: boolean,
        canEdit: boolean,
        canDelete: boolean,
        menuItemsId:number
        toEmployeeId: number
        addedBy: number;
        creationDate: Date,
        menuItemName:string;
        addedByFirstName:string;
        addedByLastName:string;
        employeeFirstName:string;
        employeeLastName:string

    }
