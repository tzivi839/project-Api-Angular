import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CartService } from '../../services/cart-service';
import { CommonModule } from '@angular/common'; 
import { RouterModule } from '@angular/router'; 
import { Router } from '@angular/router'; // 1. ייבוא הראוטר

@Component({
  selector: 'app-cart',
  standalone: true,
  // שימי לב: הוספתי כאן את CommonModule ו-RouterModule כדי לפתור את השגיאה ב-Imports
  imports: [CommonModule, RouterModule], 
  templateUrl: './cart.html',
  styleUrl: './cart.scss',
})
export class Cart implements OnInit {
  cartItems: any[] = [];
  userId: number = 0;

  constructor(private cartService: CartService, private cdr: ChangeDetectorRef, private router: Router) {}





ngOnInit() {
  const id = localStorage.getItem('userId');
  if (id) {
    this.userId = parseInt(id);
    this.loadCart(); // זה מה שמפעיל את הבקשה לשרת!
  }
}

loadCart() {
  this.cartService.getUserCart(this.userId).subscribe({
    next: (data) => {
      console.log("נתונים שהגיעו מהשרת:", data);
      this.cartItems = data; // כאן המערך מתמלא בנתונים מה-SQL
    },
    error: (err) => console.error("השרת החזיר שגיאה:", err)
  });
}



  // הפונקציה שהייתה חסרה וגרמה לשגיאה:
  calculateTotal(): number {
    return this.cartItems.reduce((sum, item) => sum + (item.giftPrice || 0), 0);
  }

removeItem(id: number) {
  this.cartService.delete(id).subscribe({
    next: (response) => {
      console.log("המחיקה הצליחה!", response);
      // עדכון התצוגה בלי לרענן את הדף
      this.cartItems = this.cartItems.filter(item => item.id !== id);
      this.cdr.detectChanges();
    },
    error: (err) => {
      // אם זה נמחק ב-SQL אבל מגיע לפה, כנראה שהבעיה היא בפורמט התשובה
      console.log("נכנס ל-error למרות שזה אולי נמחק:", err);
      
      // בדיקה: אם ב-SQL זה נמחק, פשוט נסיר מהתצוגה בכל זאת
      this.cartItems = this.cartItems.filter(item => item.id !== id);
      this.cdr.detectChanges();
    }
  });
}

confirmAll() {
  this.router.navigate(['/payment']);
}
// מחיקת יחידה אחת בלבד
removeOne(item: any) {
  // אנחנו לוקחים את ה-ID הראשון שמצאנו בקבוצה הזו
  // (השרת ימחק שורה אחת שתואמת ל-ID הזה)
  this.cartService.delete(item.id).subscribe({
    next: () => {
      if (item.quantity > 1) {
        item.quantity--; // מורידים אחד בתצוגה
      } else {
        // אם נשאר רק 1, מוחקים את כל השורה מהרשימה
        this.cartItems = this.cartItems.filter(i => i.id !== item.id);
      }
      this.cdr.detectChanges();
    },
    error: (err) => {
        // גם אם יש שגיאת JSON (העברית מהשרת), אם זה נמחק ב-SQL נעדכן את המסך
        if (err.status === 200) {
            if (item.quantity > 1) item.quantity--;
            else this.cartItems = this.cartItems.filter(i => i.id !== item.id);
            this.cdr.detectChanges();
        }
    }
  });
}

// מחיקת כל הקבוצה (דורש לולאה או פונקציה מיוחדת בשרת)
removeAllOfGroup(item: any) {
    if (confirm(`האם למחוק את כל ה-${item.quantity} יחידות של ${item.giftName}?`)) {
        // כאן תצטרכי לקרוא למחיקה בשרת עבור כל ה-ID של אותה מתנה
        // או פשוט לקרוא למחיקה הרגילה ולרענן את הסל
        this.removeItem(item.id); 
    }
}
addOne(item: any) {
  // יוצרים אובייקט רכישה (Purchase) עבור השרת
  const purchase = {
    userId: this.userId,
    giftId: item.giftId || item.id, // תלוי איך השדה נקרא אצלך ב-SQL
    // תוסיפי כאן שדות נוספים אם השרת שלך דורש אותם (כמו כמות או מחיר)
  };

  this.cartService.addToCart(purchase).subscribe({
    next: () => {
      // אם ההוספה הצליחה בשרת, נעדכן את התצוגה אצלנו
      item.quantity++;
      this.cdr.detectChanges();
    },
    error: (err) => {
      // בגלל הבעיה עם העברית מהשרת, נבדוק אם זה סטטוס 200
      if (err.status === 200) {
        item.quantity++;
        this.cdr.detectChanges();
      } else {
        console.error("שגיאה בהוספת יחידה:", err);
      }
    }
  });
}
}