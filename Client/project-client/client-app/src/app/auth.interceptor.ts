import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  // 1. ננסה להוציא את הטוקן ששמרת בלוגין
  const token = localStorage.getItem('token');

  // 2. אם מצאנו טוקן, נשכפל את הבקשה ונוסיף לה את ה-Header
  if (token) {
    const cloned = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
    return next(cloned); // שולח את הבקשה עם הטוקן
  }

  // 3. אם אין טוקן (למשל בדף הלוגין), נשלח את הבקשה כמו שהיא
  return next(req);
};