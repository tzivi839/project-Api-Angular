import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { GiftService } from '../../services/gift-service';
import { DonorService } from '../../services/donor';
import { CartService } from '../../services/cart-service'; 
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-gift-componets',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './gift-componets.html',
  styleUrl: './gift-componets.scss',
})
export class GiftComponets implements OnInit {
  gifts: any[] = [];           
  filteredGifts: any[] = [];   
  donors: any[] = [];          
  isAdmin: boolean = false;    
  isEditMode: boolean = false; 

  newGift: any = { id: 0, name: '', price: 0, donorId: null, category: '', isDrawn: false };

  private donorService = inject(DonorService);
  private cartService = inject(CartService); 

  constructor(
    private giftService: GiftService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    const role = localStorage.getItem('userRole');
    this.isAdmin = (role === 'manager'); 
    
    this.loadDonors();
    this.loadGifts();
  }

  loadGifts() {
    this.giftService.getAll().subscribe({
      next: (data) => {
        this.gifts = data;
        this.filteredGifts = [...data];
        this.cdr.detectChanges();
      }
    });
  }

  loadDonors() {
    this.donorService.getDonors().subscribe(data => {
      this.donors = data;
      this.cdr.detectChanges();
    });
  }

  addToCart(gift: any) {
    if (gift.isDrawn) {
      alert('מצטערים, ההגרלה על מתנה זו כבר הסתיימה.');
      return;
    }

    const userId = localStorage.getItem('userId');
    if (!userId) {
      alert('עליך להתחבר כדי להוסיף לסל');
      return;
    }

    const purchase = {
      userId: parseInt(userId),
      giftId: gift.id,
      quantity: 1,
      status: 0 
    };

    this.cartService.addToCart(purchase).subscribe({
      next: () => {
        alert(`המתנה ${gift.name} נוספה לסל!`);
      },
      error: (err) => {
        if (err.status === 401) {
          alert('החיבור פג תוקף. אנא התחבר שוב.');
        } 
        else if (err.status === 400) {
          alert('ההגרלה הסתיימה ולא ניתן לרכוש כרטיסים נוספים.');
          this.loadGifts(); 
        } 
        else {
          alert('קרתה שגיאה לא צפויה.');
        }
      }
    });
  }

  searchByName(event: any) {
    const term = event.target.value.toLowerCase();
    this.filteredGifts = this.gifts.filter(g => 
      g.name.toLowerCase().includes(term)
    );
  }

  sortPrice() {
    this.filteredGifts.sort((a, b) => a.price - b.price);
  }

  sortCategory() {
    this.filteredGifts.sort((a, b) => a.category.localeCompare(b.category));
  }

  openAddGiftModal() {
    this.isEditMode = false;
    this.resetForm();
    this.showModal();
  }

  openEditModal(gift: any) {
    if (gift.isDrawn) {
      alert('לא ניתן לערוך מתנה שכבר הוגרלה!');
      return;
    }
    this.isEditMode = true;
    this.newGift = { ...gift };
    this.showModal();
  }

  private showModal() {
    const modalElement = document.getElementById('giftModal');
    if (modalElement) {
      const modal = new (window as any).bootstrap.Modal(modalElement);
      modal.show();
    }
  }

  saveGift() {
    const giftToSave = {
      ...this.newGift,
      price: Number(this.newGift.price),
      donorId: Number(this.newGift.donorId),
      donorName: "string",
      purchasersCount: this.newGift.purchasersCount || 0
    };

    if (this.isEditMode) {
      this.giftService.updateGift(giftToSave).subscribe({
        next: () => {
          alert('המתנה עודכנה בהצלחה!');
          this.loadGifts();
          this.closeModal();
        },
        error: () => alert('שגיאה בעדכון')
      });
    } else {
      giftToSave.id = 0;
      this.giftService.addGift(giftToSave).subscribe({
        next: () => {
          alert('המתנה נוספה בהצלחה!');
          this.loadGifts(); 
          this.closeModal();
        },
        error: () => alert('שגיאה בשמירה')
      });
    }
  }

  deleteGift(id: number) {
    const gift = this.gifts.find(g => g.id === id);
    if (gift && gift.isDrawn) {
      alert('לא ניתן למחוק מתנה שכבר הוגרלה!');
      return;
    }

    if (confirm('האם את בטוחה שברצונך למחוק את המתנה?')) {
      this.giftService.delete(id).subscribe({
        next: () => {
          alert('נמחק בהצלחה');
          this.loadGifts();
        },
        error: () => alert('שגיאה במחיקה')
      });
    }
  }

  closeModal() {
    const modalElement = document.getElementById('giftModal');
    const modal = (window as any).bootstrap.Modal.getInstance(modalElement);
    if (modal) modal.hide();
  }

  resetForm() {
    this.newGift = { id: 0, name: '', price: 0, donorId: null, category: '', isDrawn: false };
  }
}