import { inject, Injectable, input } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Gift } from '../models/gift-modle';//המודל שיצרתי:)
import { DataService } from './data-service';



@Injectable({
  providedIn: 'root',
})
export class GiftService extends DataService<Gift> {
  //הזרקת 
  //כותבת ה api שלי 
  private apiUrl = 'https://localhost:7006/api/Gifts';

  // ה-super שולח לאבא את ה-HttpClient ואת כתובת ה-API של המתנות
  constructor(http: HttpClient) {
    super(http);
    this.url = 'https://localhost:7006/api/Gifts';
  }


  // הפונקציה שתמשוך את הזוכים מה-C#
  getWinners() {
    // הנתיב מורכב משם הקונטרולר (raffle) והפעולה (winners)
    return this.http.get<any[]>('https://localhost:7006/api/Raffles/winners');
  }


  // // זו הפונקציה שחסרה לך - היא מחזירה את כל רשימת המתנות
  // getGifts(): Observable<any[]> {
  //   // בזכות ה-Interceptor שבנינו, הטוקן יישלח כאן אוטומטית!
  //   return this.http.get<any[]>(this.apiUrl);
  // }
addGift(gift: any) {
  // ודאי שהנתיב (Gifts) תואם למה שמופיע אצלך ב-Swagger
  return this.http.post(`${this.apiUrl}/`, gift ,{ responseType: 'text' as 'json' });
}

updateGift(gift: any): Observable<any> {
    // בדרך כלל ה-API מצפה ל-ID בתוך ה-URL או בתוך האובייקט
    return this.http.put(`${this.apiUrl}/${gift.id}`, gift,{ responseType: 'text' as 'json' });
  }

  // // 4. מחיקת מתנה (DELETE)
  // // הפונקציה מקבלת רק את ה-ID של המתנה שרוצים למחוק
  // deleteGift(id: number): Observable<any> {
  //   return this.http.delete(`${this.apiUrl}/${id}`);
  // }

}
