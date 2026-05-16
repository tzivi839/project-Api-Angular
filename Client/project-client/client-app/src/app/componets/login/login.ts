import { Component, inject } from '@angular/core';
import { AuthService } from '../../services/auth-service';
import { Router } from '@angular/router';
import { FormControl, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  standalone: true, // ודאי שזה standalone אם את משתמשת ב-imports ישירות
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {
  private authService = inject(AuthService);
  private router = inject(Router);

  errorMessage: string = '';

  loginForm = new FormGroup({
    email: new FormControl('', [Validators.required, Validators.email]),
    password: new FormControl('', [Validators.required, Validators.minLength(4)])
  });

 onSubmit() {
  // 1. בדיקה אם המשתמש בכלל מילא הכל נכון
  if (this.loginForm.invalid) {
    if (this.loginForm.get('email')?.invalid) {
      alert("היי! המייל שכתבת לא תקין 📧");
    } else if (this.loginForm.get('password')?.invalid) {
      alert("הסיסמה חייבת להיות לפחות 4 תווים 🔒");
    }
    return; // עוצרים כאן ולא שולחים לשרת
  }

  // 2. אם הכל תקין בטופס - שולחים לשרת
  this.authService.login(this.loginForm.value).subscribe({
    next: (response: any) => {
     if (response && response.token) {
      console.log(response);
      
        localStorage.setItem('token', response.token.token);
        localStorage.setItem('userRole', response.role);
        localStorage.setItem('userName', response.token.name);
        localStorage.setItem('userId', response.token.id.toString());
      }

      alert("התחברת בהצלחה! 🎉");

      // 2. מעבר לדף המתנות (ודאי שהנתיב תואם למה שהגדרת ב-app.routes.ts)
      this.router.navigate(['/gifts']);
    },
    error: (err) => {
      // 3. אם השרת אומר שהפרטים לא נכונים
      let msg = "אופס! המייל או הסיסמה לא נכונים";
      if (err.status === 0) msg = "אין חיבור לשרת, בדקי שה-Backend פועל";
      
      alert("שגיאת התחברות: " + msg);
    }
  });
}

  goToRegister() {
    this.router.navigate(['/Register']); // שימי לב אם זה register או Register ב-Routes
  }
}