import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { Router } from '@angular/router';
import { User } from '../Models/user.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl = 'https://dummyjson.com/auth/login';
  private userSubject =
    new BehaviorSubject<User | null>(null);

  user$ = this.userSubject.asObservable();

  constructor(
    private http: HttpClient,
    private router: Router
  ) {

    const storedUser = sessionStorage.getItem('user');

    if (storedUser) {
      this.userSubject.next(JSON.parse(storedUser));
    }
  }

  login(credentials: { username: string; password: string }): Observable<any> {

    return this.http.post<any>(this.apiUrl, credentials).pipe(

      tap(response => {

        this.setSession(response);
        const user = Object.assign(new User(), response);
        this.userSubject.next(user);
      })
    );
  }

  private setSession(authResult: any) {

    sessionStorage.setItem(
      'token',
      authResult.accessToken
    );

    sessionStorage.setItem(
      'user',
      JSON.stringify(authResult)
    );
  }

  logout() {

    sessionStorage.clear();

    this.userSubject.next(null);

    this.router.navigate(['/login']);
  }

  isLoggedIn(): boolean {

    return !!sessionStorage.getItem('token');
  }

  getCurrentUser() {

    return this.userSubject.value;
  }
}