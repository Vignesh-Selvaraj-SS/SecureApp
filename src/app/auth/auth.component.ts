import { Component } from '@angular/core';
import { AuthService } from './auth.service';

@Component({
  selector: 'app-auth',
  templateUrl: './auth.component.html',
  styleUrls: ['./auth.component.css']
})
export class AuthComponent {
  model = { email: 'admin@example.com', password: 'Admin@123', firstName: 'Admin', lastName: 'User' };
  message = '';
  token = '';

  constructor(private authService: AuthService) {}

  login(): void {
    this.authService.login({ email: this.model.email, password: this.model.password }).subscribe({
      next: (res: any) => {
        this.token = res?.data?.token ?? '';
        this.message = 'Login request sent to the ASP.NET API.';
      },
      error: () => this.message = 'Login request failed. Verify the backend is running on http://localhost:5248.'
    });
  }

  register(): void {
    this.authService.register(this.model).subscribe({
      next: () => this.message = 'Register request sent to the ASP.NET API.',
      error: () => this.message = 'Registration request failed. Verify the backend is running on http://localhost:5248.'
    });
  }

  loadMe(): void {
    this.authService.me(this.token).subscribe({
      next: () => this.message = 'Current user loaded from the API.',
      error: () => this.message = 'Unable to fetch current user. Provide a valid token.'
    });
  }
}
