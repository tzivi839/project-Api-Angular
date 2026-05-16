import { Component, inject } from '@angular/core';
import { Donor, Donor as DonorModel } from '../../models/donor.modles';
import { DonorService } from '../../services/donor';
import { FormsModule } from '@angular/forms';
import { GiftService } from '../../services/gift-service';

declare var bootstrap: any;
@Component({
  selector: 'app-manager-donors',
  imports: [FormsModule],
  templateUrl: './manager-donors.html',
  styleUrl: './manager-donors.scss',
})
export class ManagerDonors {
  donors: DonorModel[] = [];
  filteredDonors: DonorModel[] = [];
  searchTerm: string = '';
  gifts: any[]=[];
  selectedGiftId: number = 0;
  // אובייקט זמני למתנה בתוך ה-Component
tempGift = { name: '', price: 0 };

  private donorService = inject(DonorService)
  private giftService = inject(GiftService)

  ngOnInit(): void {
    this.loadDonors();

    
  
    
  }

  loadGifts(){
     this.giftService.getGifts().subscribe(data => {
    this.gifts = data;
  });
  }

  loadDonors() {
    this.donorService.getDonors().subscribe({
      next: (data) => {
        this.donors = data;
        this.filteredDonors = data;
      },
      error: (err) => console.error('שגיאה בטעינת תורמים:', err)

    });
  }

  // filter() {
  //   const term = this.searchTerm.toLowerCase();
  //   this.filteredDonors = this.donors.filter(d =>
  //     d.firstName.toLowerCase().includes(term) ||
  //     d.lastName.toLowerCase().includes(term) ||
  //     d.email.toLowerCase().includes(term) ||
  //     d.giftNames?.some(gift => gift.toLowerCase().includes(term))
  //   );
  // }
  filter() {
  // אם אין searchTerm, פשוט תציגי את כל התורמים
  if (!this.searchTerm) {
    this.filteredDonors = [...this.donors];
    return;
  }

  const term = this.searchTerm.toLowerCase().trim();

  this.filteredDonors = this.donors.filter(d => {
    // 1. חיפוש בשם מלא (name), שם פרטי או שם משפחה
    const nameMatch = 
      (d.name?.toLowerCase().includes(term)) ||
      (d.firstName?.toLowerCase().includes(term)) ||
      (d.lastName?.toLowerCase().includes(term));

    // 2. חיפוש באימייל
    const emailMatch = d.email?.toLowerCase().includes(term);

    // 3. חיפוש ברשימת המתנות (בדיקה בטוחה ש-giftNames קיים)
    const giftMatch = d.giftNames?.some(gift => 
      gift && gift.toLowerCase().includes(term)
    );

    // מחזיר true אם אחד מהם מתאים
    return nameMatch || emailMatch || giftMatch;
  });
}

  onDelete(id: number) {
    if (confirm('בטוח שברצונך למחוק תורם זה ?')) {
      this.donorService.deleteDonor(id).subscribe(() => this.loadDonors());
    }
  }

  newDonor: Donor={id: 0,firstName:'', lastName: '', email: '', giftNames: []};

 openDonorForm() {
    this.newDonor = { id: 0, firstName: '', lastName: '', email: '', giftNames: [] };
    const modalElement = document.getElementById('donorModal');
    if (modalElement) {
        const modal = new bootstrap.Modal(modalElement); // שימוש נקי ופשוט
        modal.show();
    }

    }
saveDonor() {
  // 1. הכנת האובייקט לשליחה (כולל ה-ID!)
  const donorData = {
    id: this.newDonor.id, 
    name: `${this.newDonor.firstName} ${this.newDonor.lastName}`,
    email: this.newDonor.email,
    giftNames: [] //giftNames לבדוק שלא צריך לשונת לזה-
  };

  // 2. בדיקה: האם זה תורם חדש (0) או קיים?
  if (this.newDonor.id === 0) {
    // --- מצב הוספה ---
    this.donorService.addDonor(donorData as any).subscribe({
      next: (res) => {
        this.loadDonors();
        this.finishSave('התורם נוסף בהצלחה!');
      },
      error: (err) => console.error('שגיאה בהוספה:', err)
    });
  } else {
    // --- מצב עדכון ---
    // כאן אנחנו קוראים ל-updateDonor ושולחים גם את ה-ID וגם את האובייקט
    this.donorService.updateDonor(this.newDonor.id, donorData as any).subscribe({
      next: () => {
        this.loadDonors();
        this.finishSave('התורם עודכן בהצלחה!');
      },
      error: (err) => console.error('שגיאה בעדכון:', err)
    });
  }
}

// פונקציית עזר לסגירת המודאל והודעה למשתמש
finishSave(message: string) {
  alert(message);
  const modalElement = document.getElementById('donorModal');
  if (modalElement) {
    const modal = bootstrap.Modal.getInstance(modalElement);
    if (modal) modal.hide();
  }
}
openEditModal(donor: any) {
  // 1. ממלאים את האובייקט בנתונים של התורם שנבחר
  this.newDonor = { 
    id: donor.id, 
    firstName: donor.name.split(' ')[0], // מפרק את השם הפרטי מהשם המלא בשרת
    lastName: donor.name.split(' ')[1] || '', 
    email: donor.email 
  };

  // 2. פקודה לפתיחת המודאל של Bootstrap
  const modalElement = document.getElementById('donorModal');
  if (modalElement) {
    const modal = new bootstrap.Modal(modalElement);
    modal.show();
  }
}
}
