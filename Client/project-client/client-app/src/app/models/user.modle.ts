import { Base } from './base.model';

export class User extends Base {
  userName: string = '';
  password: string = '';
  email: string = '';   
  phone: string = '';    
  role: string = '';     // יכיל 'manager' או 'customer' [cite: 13]
}