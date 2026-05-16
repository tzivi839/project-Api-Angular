import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { DataService } from './data-service';
import { Observable, map } from 'rxjs'; // הוספתי רק את ה-map לכאן

@Injectable({
  providedIn: 'root',
})
export class CartService extends DataService<any> {
  constructor(http: HttpClient) {
    // שולחים לאבא את הכתובת של הCONTROLLER משם נקבל את הנתונים
    super(http);
    this.url = 'https://localhost:7006/api/Orders';
  }

  // הוספת פריט חדש לסל - נשאר בדיוק אותו דבר!
  addToCart(Purchase: any): Observable<any> {
    return this.http.post(`${this.url}/add-to-cart`, Purchase, { responseType: 'text' as 'json' });
  }

  // קבלת כל הטיוטות של הסל - כאן הוספתי את הלוגיקה של האיחוד
  getUserCart(userId: number): Observable<any[]> {
    console.log("הסרביס שולח בקשה עבור ID:", userId);
    return this.http.get<any[]>(`${this.url}/cart/${userId}`).pipe(
      map((items: any[]) => {
        const groupedItems: any[] = [];

        items.forEach(newItem => {
          // בודקים אם המתנה כבר קיימת ברשימה זמנית
          const existingItem = groupedItems.find(item => item.giftName === newItem.giftName);

          if (existingItem) {
            // אם קיימת - מעלים כמות
            existingItem.quantity = (existingItem.quantity || 1) + 1;
          } else {
            // אם חדשה - מוסיפים עם כמות 1
            groupedItems.push({ ...newItem, quantity: 1 });
          }
        });

        return groupedItems;
      })
    );
  }

  // אישור רכישה - נשאר בדיוק אותו דבר!
  confirmPurchase(userId: number): Observable<any> {
    return this.http.post<any>(`${this.url}/confirm/${userId}`, {}, { responseType: 'text' as 'json' });
  }

  
}