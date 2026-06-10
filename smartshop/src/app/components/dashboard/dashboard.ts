import { Component } from '@angular/core';
import { User } from '../../Models/user.model';
import { AuthService } from '../../services/auth.service';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard {
  user:User |null = null;
  constructor(private authService:AuthService, private router:Router){
    this.authService.user$.subscribe( user =>{
      this.user = user;});
}
}