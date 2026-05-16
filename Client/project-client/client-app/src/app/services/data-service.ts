import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class DataService<T> {
  // כתובת הבסיס של ה-API שלך
  protected baseUrl: string = 'https://localhost:7006/api'; 
 // 2. הוסיפי את הפונקציה הזו שחסרה לך:
getGifts(): Observable<any[]> {
  return this.http.get<any[]>(`${this.baseUrl}/Gifts`);
}
  protected url: string = '';

  constructor(protected http: HttpClient) {}

  // פונקציות גנריות קיימות
  getAll(): Observable<T[]> {
    return this.http.get<T[]>(this.url);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.url}/${id}`,{ responseType: 'text' as 'json' });
  }

  // --- פונקציות חדשות עבור ההגרלות (Raffles) ---

  // 1. הרצת הגרלה למתנה ספציפית
  // הפונקציה מקבלת ID של מתנה ושולחת בקשת POST לנתיב Raffles/run/{id}
runRaffle(giftId: number): Observable<string> {
  return this.http.post(`${this.baseUrl}/Raffles/run/${giftId}`, {}, { 
    responseType: 'text' 
  });
}

  // 2. קבלת דוח זוכים מלא
  getWinnersReport(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/Raffles/winners`);
  }

  // 3. קבלת דוח הכנסות
  getIncomeReport(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/Raffles/income-report`);
  }
}