import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth-service';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule],
  standalone: true,
  templateUrl: './register.html',
  styleUrl: './register.scss',
})
export class Register {
  private authService = inject(AuthService);
  private router = inject(Router);

  errorMessage: string = ''; // משתנה שיחזיק את השגיאה להצגה ב-HTML

  registerForm = new FormGroup({
    name: new FormControl('', [Validators.required, Validators.minLength(2)]),
    email: new FormControl('', [Validators.required, Validators.email]),
    phone: new FormControl('', [Validators.required, Validators.pattern('^[0-9]*$')]),
    password: new FormControl('', [Validators.required, Validators.minLength(6)]),
  });

  onRegister() {
    if (this.registerForm.valid) {
      this.errorMessage = ''; // איפוס הודעת השגיאה בכל לחיצה
      
      this.authService.register(this.registerForm.value).subscribe({
        next: (res) => {
          console.log("סוף סוף הצלחנו!", res);
          this.router.navigate(['/login']);
        },
     error: (err) => {
  console.log("מה השרת שלח לי?", err.error); // זה בשבילנו ב-Console

  // אם יש רשימת שגיאות (כמו שראינו בסרטון)
  if (err.error && err.error.errors) {
    const allErrors = Object.values(err.error.errors).flat();
    this.errorMessage = allErrors.join(' | ');
  } 
  // אם זו שגיאה פשוטה (סטרינג)
  else if (typeof err.error === 'string') {
    this.errorMessage = err.error;
  }
  // אם זה אובייקט עם שדה message
  else if (err.error && err.error.message) {
    this.errorMessage = err.error.message;
  }
  else {
    this.errorMessage = "שגיאה לא ידועה - בדקי את ה-Console";
  }
  
  // שורת המחץ: זה יקפיץ לך הודעה על המסך גם אם ה-HTML לא עובד!
  alert("הודעת השגיאה היא: " + this.errorMessage);
}
      });
    }
  }

    goToLogin() {
    this.router.navigate(['/login']); // שימי לב אם זה register או Register ב-Routes
  }
}