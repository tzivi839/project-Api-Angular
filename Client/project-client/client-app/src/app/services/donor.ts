import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Donor } from '../models/donor.modles';

@Injectable({
  providedIn: 'root',
})
export class DonorService {
  private apiUrl = 'https://localhost:7006/api/Donors';
  private http=inject(HttpClient);
  
  //שליפת כל התורמים
  getDonors(): Observable<Donor[]>{
    
    return this.http.get<Donor[]>(this.apiUrl);
  }

  //הוספת תורם חדש
  addDonor(donor : Donor): Observable<Donor>{
    return this.http.post<Donor>(this.apiUrl,donor,{ responseType: 'text' as any});
  }

  //עדכון תורם קיים
// בתוך donor.service.ts
updateDonor(id: number, donor: any): Observable<void> {
  // כאן אנחנו משתמשים ב-ID כדי לבנות את הכתובת המדויקת של התורם
  return this.http.put<void>(`${this.apiUrl}/${id}`, donor,{ responseType: 'text' as any});
}
   
  //מחיקת תורם
  deleteDonor(id: number):Observable<void>{
    return this.http.delete<void>(`${this.apiUrl}/${id}`,{ responseType: 'text' as any});
  }



}
