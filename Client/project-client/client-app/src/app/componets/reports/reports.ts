import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Order } from '../../services/order'; // הנתיב לסרוויס שלך
import { OrderDto } from '../../models/order.model'; // הנתיב למודל שלך
@Component({
  selector: 'app-reports',
  imports: [CommonModule],
  templateUrl: './reports.html',
  styleUrl: './reports.scss',
})
export class Reports {



  // --- משתנים ---
  orders: OrderDto[] = [];      // מערך שיחזיק את כל ההזמנות מהשרת
  totalRevenue: number = 0;    // משתנה לסיכום הכנסות בשקלים
  totalTickets: number = 0;    // משתנה לסיכום כמות כרטיסים כוללת

  // הזרקת הסרוויס
  private Order = inject(Order);

  ngOnInit(): void {
    this.loadOrders(); // ברגע שהדף נטען, נביא את הנתונים
  }

  // פונקציה שטוענת את ההזמנות (עם אפשרות למיון)
loadOrders() {
  this.Order.getAllOrders().subscribe(data => {
    // יצירת מפה (Map) כדי לקבץ את ההזמנות לפי שם משתמש ושם מתנה
    const groupedData = new Map<string, OrderDto>();

    data.forEach(order => {
      // יוצרים מפתח ייחודי לשילוב של הלקוח והמתנה
      const key = `${order.userName}-${order.giftName}`;

      if (groupedData.has(key)) {
        // אם השילוב כבר קיים - רק מעלים את הכמות ב-1
        const existing = groupedData.get(key)!;
        existing.quantity += 1;
      } else {
        // אם זה פעם ראשונה שרואים את השילוב - מוסיפים אותו עם כמות 1
        groupedData.set(key, { ...order, quantity: 1 });
      }
    });

    // הפיכת המפה חזרה למערך לצורך תצוגה בטבלה
    this.orders = Array.from(groupedData.values());
    
    // עדכון הסיכומים למעלה
    this.calculateTotals();
  });
}

  // פונקציה לחישוב סך הכל
  calculateTotals() {
    this.totalRevenue = this.orders.reduce((sum, o) => sum + (o.quantity * o.giftPrice), 0);
    this.totalTickets = this.orders.reduce((sum, o) => sum + o.quantity, 0);
  }
}