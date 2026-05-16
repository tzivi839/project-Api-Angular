export class OrderDto {
    id: number = 0;           // מזהה ייחודי של ההזמנה (Primary Key)
    userId: number = 0;       // קוד המשתמש שביצע את הרכישה
    userName: string = '';    // השם המלא של המשתמש (מגיע מה-Join בשרת)
    giftId: number = 0;       // קוד המתנה שנרכשה
    giftName: string = '';    // שם המתנה (למשל: "מקרר", "חופשה")
    giftPrice: number = 0;    // מחיר כרטיס בודד למתנה הזו
    quantity: number = 0;     // כמות הכרטיסים שהמשתמש קנה בהזמנה זו
    purchaseDate?: Date;      // תאריך ושעת ביצוע הרכישה (אופציונלי)
}