import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../auth.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'lib-login',
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class LoginComponent { // Renamed to LoginComponent for clarity
  username = '';
  private authService = inject(AuthService);
  private router = inject(Router);

  onLogin() {
    const role = this.username.toLowerCase().trim();
    if (role === 'admin' || role === 'user') {
      this.authService.login(role);
      this.router.navigate(['/dashboard']);
    } else {
      alert('Use "admin" or "user"');
    }
  }
}
