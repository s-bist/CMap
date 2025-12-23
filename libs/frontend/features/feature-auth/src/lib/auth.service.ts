import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class AuthService {
  // Signals are the modern way to handle state in Angular 18+
  currentUser = signal<string | null>(null);

  login(username: string) {
    this.currentUser.set(username);
  }

  logout() {
    this.currentUser.set(null);
  }
}