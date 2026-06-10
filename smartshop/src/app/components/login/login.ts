import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { Router, RouterLink } from '@angular/router';
import { form, FormField, minLength, required } from '@angular/forms/signals';
import { LoginModel } from '../../Models/login.model';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule,FormField],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  progress = signal(false);

  loginModel = signal(new LoginModel());

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  loginForm = form(this.loginModel, (path) => {

    required(path.username, {message: 'Username is required'});
    minLength(path.username, 4, {message: 'Username must be at least 4 characters'});
    required(path.password, {message: 'Password is required'});
    minLength(path.password, 4, {message: 'Password must be at least 4 characters'});

  });

  onLogin() {

    if (this.loginForm().invalid()) {
      return;
    }

    this.progress.set(true);

    this.authService.login(this.loginModel())
      .subscribe({
        next: () => {
          this.progress.set(false);
          this.router.navigate(['/dashboard']);
        },

        error: () => {
          this.progress.set(false);
          alert('Invalid credentials');
        }
      });
    }
}
