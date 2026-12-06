export interface UserDecoded{
    Id:number;
    DisplayName:string;
    Email:string;
    Permission:any
    permissionObject:PermissionDecoded[];
}


export interface PermissionDecoded{

    Id:number;
    View:boolean
    Insertion:boolean
    Edit:boolean
    Delete:boolean
    MenuURL:string
}
