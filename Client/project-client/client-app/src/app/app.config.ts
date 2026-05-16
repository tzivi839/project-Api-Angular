import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';

import { routes } from './app.routes';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { authInterceptor } from './auth.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    //מאזין לשיגאות שמגיעות מהמשתמש שמבקר באתר
    provideBrowserGlobalErrorListeners(),
    //מאפשר לעבור בין דפים לדפים אחראי על הניתוב
    provideRouter(routes),
    // כאן אנחנו אומרים לאנגולר להשתמש ב-Interceptor שיצרנו
    provideHttpClient(withInterceptors([authInterceptor])),
    //כאן אנחנו מוסיפים את היכולת לבצע קריאות שרת
    provideHttpClient()
  ]
};
