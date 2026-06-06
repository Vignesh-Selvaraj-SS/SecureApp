import { Component } from '@angular/core';
import { UsersService } from './users.service';

@Component({
  selector: 'app-users',
  templateUrl: './users.component.html',
  styleUrls: ['./users.component.css']
})
export class UsersComponent {
  token = '';
  message = '';
  users: any[] = [];

  constructor(private usersService: UsersService) {}

  loadUsers(): void {
    this.usersService.getAll().subscribe({
      next: (res: any) => {
        this.users = res?.data?.items ?? res?.data ?? [];
        this.message = 'Users list fetched from the ASP.NET API.';
      },
      error: () => this.message = 'Unable to fetch users. Start the API on http://localhost:5248.'
    });
  }

  loadProfile(): void {
    this.usersService.getProfile(this.token).subscribe({
      next: () => this.message = 'Profile fetched from the ASP.NET API.',
      error: () => this.message = 'Invalid token or backend unavailable.'
    });
  }
}
