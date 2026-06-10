import { Component } from '@angular/core';
import { User } from '../../Models/user.model';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-profile',
  imports: [],
  templateUrl: './profile.html',
  styleUrl: './profile.css',
})
export class Profile {

  user: User | null = null;
  constructor(private authService: AuthService){
    this.authService.user$.subscribe(user => {
      this.user = user;
    });
  }

}
