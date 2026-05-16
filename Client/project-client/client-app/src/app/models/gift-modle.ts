export class Gift {
    id: number = 0;
    name: string = '' ;
    donerName: string = '' ;
    category: string= '' ;
    price: number= 0;
    purchasersCount: number=0;
    winnerName?: string = ''; // סימן השאלה כי זה יכול להיות null אם עוד לא הוגרל
    isDrawn: boolean = false;      // חייב להיות תואם לשם בשרת
     

}