import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { User } from '../models/user.modle';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private httpClient = inject(HttpClient);
  private apiUrl = "https://localhost:7006/api/Users";
  // פונקציית התחברות (למנהל וללקוח קיים)
  login(data: any): Observable<any> {
   // יצירת הפרמטרים בצורה נקייה
  const url = `${this.apiUrl}/login?email=${data.email}&password=${data.password}`;

  // שליחה לשרת - אנגולר יוסיף לבד את ה-? וה-& בצורה מושלמת
  return this.httpClient.post<any>(url, {}).pipe(
      tap(response => {
        if (response && response.token) {
          localStorage.setItem('token', response.token);
        }
      })
      // catchError(error => {
      //     // רישום לוג של השגיאה (דרישה מסעיף 48) 
      //     console.error('ארעה שגיאה בתהליך ההתחברות:', error);

      //     // אנחנו מחזירים את השגיאה לקומפוננטה כדי שהיא תוכל להגיד למשתמש "אתה לא קיים"
      //     return throwError(() => error);
      //   })
    );
  }
  // פונקציית רישום (עבור לקוח חדש - שם, טלפון, מייל)
// register(userData: any) {
//   console.log({userData});
  
//   const url = `${this.apiUrl}/register?password=${userData.password}`;
//   return this.httpClient.post(url, userData);
// }

register(userData: any): Observable<any>{
  // בניית ה-URL עם ה-password מהטופס
  const url = `${this.apiUrl}/register?password=${userData.password}`;
  
  // אנחנו יוצרים אובייקט נקי לשליחה ב-Body עם כל השדות שה-DTO דורש
  const body = {
    id: 0,
    name: userData.name,
    email: userData.email,
    phone: userData.phone,
    token: "" // השדה הבעייתי
  };

  return this.httpClient.post(url, body,{responseType:'text'});
}

  isLoggedIn(): boolean {
    return !!localStorage.getItem('token');
  }

  logout() {
    localStorage.removeItem('token');
  }
}
