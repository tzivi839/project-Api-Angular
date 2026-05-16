import { Component, OnInit } from '@angular/core';
import { DataService } from '../../services/data-service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-lottery',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './lottery.html',
  styleUrl: './lottery.scss',
})
export class Lottery implements OnInit {
  gifts: any[] = [];
  winners: any[] = [];

  constructor(private dataService: DataService<any>) {}

  ngOnInit() {
    this.loadAllData();
  }

  loadAllData() {
    this.dataService.getGifts().subscribe(res => {
      this.gifts = res;
      console.log("מתנות שנטענו:", res);
    });

    this.dataService.getWinnersReport().subscribe(res => {
      this.winners = res;
      console.log("זוכים שנטענו:", res);
    });
  }

// בתוך ה-Class של הקומפוננטה
runRaffle(giftId: number) {
  this.dataService.runRaffle(giftId).subscribe({
    next: (res: any) => {
      // ברגע שההגרלה הצליחה, אנחנו פשוט מרעננים את הנתונים
      // השרת כבר עדכן את השדה ל-true, אז הטעינה מחדש תסדר את ה-UI
      this.loadAllData();
      alert("ההגרלה בוצעה בהצלחה!");
    },
    error: (err) => console.error("שגיאה בביצוע ההגרלה", err)
  });
}

  // פונקציית העזר שבודקת אם המתנה כבר הוגרלה
  isAlreadyDrawn(giftId: number): boolean {
    if (!this.winners) return false;
    // מחפשים אם ה-ID של המתנה מופיע ברשימת הזוכים
    return this.winners.some(w => w.giftId === giftId);
  }
}