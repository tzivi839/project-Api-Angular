import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, AbstractControl, ValidationErrors } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { CartService } from '../../services/cart-service'; 

@Component({
  selector: 'app-payment',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './payment.html',
  styleUrl: './payment.scss',
})
export class Payment implements OnInit {
  paymentForm!: FormGroup;

  constructor(
    private fb: FormBuilder, 
    private router: Router,
    private cartService: CartService 
  ) {}

  ngOnInit() {
    this.paymentForm = this.fb.group({
      cardHolder: ['', [Validators.required, Validators.minLength(2)]],
      // שימוש בוולידטור לון המותאם אישית
      cardNumber: ['', [Validators.required, this.luhnValidator]], 
      expiry: ['', [Validators.required, Validators.pattern('^(0[1-9]|1[0-2])\/([2-9][0-9])$')]],
      cvv: ['', [Validators.required, Validators.pattern('^[0-9]{3}$')]]
    });
  }

  // אלגוריתם לון לבדיקת תקינות מספר כרטיס אשראי
  luhnValidator(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
    if (!value) return null;

    const input = value.replace(/\s+/g, '');
    if (!/^\d{13,19}$/.test(input)) return { luhnInvalid: true };

    let sum = 0;
    let shouldDouble = false;

    for (let i = input.length - 1; i >= 0; i--) {
      let digit = parseInt(input.charAt(i));
      if (shouldDouble) {
        digit *= 2;
        if (digit > 9) digit -= 9;
      }
      sum += digit;
      shouldDouble = !shouldDouble;
    }

    return (sum % 10 === 0) ? null : { luhnInvalid: true };
  }

  submitPayment() {
    // 1. בדיקת וולידציות (כולל לון)
    if (this.paymentForm.invalid) {
      this.paymentForm.markAllAsTouched(); // צובע שדות אדומים
      alert('פרטי האשראי אינם תקינים. נא לבדוק את מספר הכרטיס והתוקף.');
      return;
    }

    // 2. שליפת משתמש
    const savedId = localStorage.getItem('userId');
    if (!savedId) {
      alert('שגיאה: לא נמצא משתמש מחובר');
      return;
    }

    const userId = parseInt(savedId);

    // 3. ביצוע התשלום ועדכון השרת (סטטוס 1)
    this.cartService.confirmPurchase(userId).subscribe({
      next: () => {
        alert('התשלום עבר בהצלחה! הרכישה עודכנה במערכת.');
        this.router.navigate(['/lottery']); 
      },
      error: (err) => {
        console.error('שגיאה בשרת:', err);
        alert('חלה שגיאה בתקשורת עם השרת בזמן ביצוע התשלום.');
      }
    });
  }
}