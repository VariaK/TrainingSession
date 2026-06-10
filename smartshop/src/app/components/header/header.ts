import { Component } from '@angular/core';
import { User } from '../../Models/user.model';
import { AuthService } from '../../services/auth.service';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-header',
  imports: [RouterLink,RouterLinkActive],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header {
  user: User | null = null;

  constructor(public authService: AuthService) {

    this.authService.user$
      .subscribe(user => {

        this.user = user;
      });
  }

  logout() {
    this.authService.logout();
  }
}
