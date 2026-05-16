import { Base } from "./base.model";

export class Donor extends Base{
    name?: string;     
    firstName: string="";
    lastName: string="";
    email: string="";
    phone?: string="";
    giftNames?: string[]//רשימת שמות המתנות 

}