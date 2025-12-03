import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html'
})
export class LoginComponent {
  username = '';
  password = '';
  error = '';

  constructor(private auth: AuthService, private router: Router) {}

  login() {
    this.error = '';
    this.auth.login(this.username, this.password).subscribe({
      next: () => {
        // on success navigate to protected route
        this.router.navigate(['/dashboard']);
      },
      error: err => {
        this.error = err?.error?.message || 'Login failed';
      }
    });
  }
}
