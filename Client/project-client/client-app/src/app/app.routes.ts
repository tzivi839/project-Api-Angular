import { Routes } from '@angular/router';
import {Login} from './componets/login/login'
import{Register}from"./componets/register/register"
import { ManagerDonors } from './componets/manager-donors/manager-donors';
import { GiftComponets } from './componets/gift-componets/gift-componets';
import { Cart } from './componets/cart/cart';
import { Reports } from './componets/reports/reports';
import { Lottery } from './componets/lottery/lottery';
import { Payment } from './componets/payment/payment';
export const routes: Routes = [
    { path: '', redirectTo: 'login', pathMatch: 'full' },
    { path: 'login', component: Login },
    { path: 'Register', component: Register},
    { path: 'gifts', component: GiftComponets },
    { path: 'cart', component: Cart },
   { path: 'payment', component: Payment },



    { path: 'donors', component: ManagerDonors },
    { path: 'reports', component: Reports },
    { path: 'lottery', component: Lottery },
    { path: 'manage-gifts', component: GiftComponets }, 
];
