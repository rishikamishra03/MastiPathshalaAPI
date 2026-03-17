import { Injectable } from '@angular/core';
import { CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot, Router, UrlTree } from '@angular/router';
import { Observable } from 'rxjs';
import { AuthService } from '../services/auth.service';

@Injectable({
  providedIn: 'root'
})
export class RoleGuard implements CanActivate {
  
  constructor(private authService: AuthService, private router: Router) {}

  canActivate(
    route: ActivatedRouteSnapshot,
    state: RouterStateSnapshot): Observable<boolean | UrlTree> | Promise<boolean | UrlTree> | boolean | UrlTree {
    
    const requiredRole = route.data['role'] as string;
    const currentUserRole = this.authService.getUserRole();

    if (this.authService.isAuthenticated() && currentUserRole === requiredRole) {
      return true;
    }

    // Redirect to login or unauthorized page if role doesn't match
    return this.router.createUrlTree(['/auth/login']);
  }
}
