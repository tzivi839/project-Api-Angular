import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import {  Router, RouterModule } from '@angular/router';

@Component({
  selector: 'app-nav-bar',
  imports: [RouterModule, CommonModule],
  templateUrl: './nav-bar.html',
  styleUrl: './nav-bar.scss',
})
export class NavBar {
 constructor(private router: Router){}

 ngOnInit(): void{}
//בדיקה האם המשתמש מחובר
 isLoggedIn():boolean{
  return !!localStorage.getItem('token');
 }
 //בדיקה האם המשתמש הוא מנהל
 isAdmin(): boolean{
  return localStorage.getItem('userRole')=== 'manager';
 }

 getUserName(): string {
  const name = localStorage.getItem('userName');
  return name ? name : 'אורח'; 
}

 logout(){
  localStorage.removeItem('token');
  localStorage.removeItem('userRole');
  this.router.navigate(['/login'])
 }
}
