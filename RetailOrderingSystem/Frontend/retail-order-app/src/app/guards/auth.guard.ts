import { inject } from '@angular/core';
import { Router, CanActivateFn } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.currentUserValue) {
    // check if route is restricted by role
    if (route.data['roles'] && route.data['roles'].indexOf(authService.currentUserValue.role) === -1) {
      // role not authorized so redirect to home page
      router.navigate(['/']);
      return false;
    }
    // authorized so return true
    return true;
  }

  // not logged in so redirect to login page with the return url
  router.navigate(['/login'], { queryParams: { returnUrl: state.url } });
  return false;
};
