import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { OrderDto } from '../models/order.model'; // הנתיב למודל שלך

@Injectable({
  providedIn: 'root'
})
export class Order {
  // הפורט שלך הוא 7006. ודאי שה-URL הזה בדיוק מופיע בשוואגר כשזה עובד
  private apiUrl = 'https://localhost:7006/api/Orders/'; 
  private http = inject(HttpClient);

  getAllOrders(): Observable<OrderDto[]> {
    const token = localStorage.getItem('token'); 

    // יצירת Headers בצורה הכי מפורשת שיש
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`,
      'Accept': 'application/json',
      'Content-Type': 'application/json'
    });

    // פנייה לשרת - בלי שום פרמטרים נוספים ב-URL
    return this.http.get<OrderDto[]>(this.apiUrl, { headers: headers });
  }
}