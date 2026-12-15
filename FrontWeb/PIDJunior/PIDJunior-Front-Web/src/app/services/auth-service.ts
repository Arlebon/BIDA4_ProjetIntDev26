import { HttpClient } from '@angular/common/http';
import { computed, effect, inject, Service, Signal, signal } from '@angular/core';
import { environment } from '@env/environment';
import { LoginResponse, Token, UserLoginForm, UserRegisterForm } from '@models/auth';
import { Observable, tap } from 'rxjs';
import { jwtDecode } from 'jwt-decode';

@Service()
export class AuthService {
  private readonly _httpClient = inject(HttpClient);

  private _userId = signal<number | null>(null);
  userId = this._userId.asReadonly();

  private _role = signal<string | null>(null);
  role = this._role.asReadonly();

  isConnected: Signal<boolean> = computed(() => !!this.token());

  private _token = signal<string | null>(null);
  token = this._token.asReadonly();

  constructor() {
    const tokenStr = localStorage.getItem('token');

    if (tokenStr) {
      this._token.set(tokenStr);
    }

    effect(() => {
      const token = this._token();

      if (token == null) {
        localStorage.removeItem('token');
        this._role.set(null);
        this._userId.set(null);
      } else {
        localStorage.setItem('token', token);
        const tokenProp = jwtDecode<Token>(token);
        this._userId.set(
          Number(tokenProp['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/sid']),
        );
        this._role.set(tokenProp['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']);
      }
    });
  }

  login(form: UserLoginForm): Observable<LoginResponse> {
    return this._httpClient
      .post<LoginResponse>(environment.apiUrl + 'api/User/Login', form)
      .pipe(tap((response) => this._token.set(response.token)));
  }

  register(form: UserRegisterForm): Observable<void> {
    return this._httpClient.post<void>(environment.apiUrl + 'api/User/Register', form);
  }

  logout() {
    this._token.set(null);
  }
}
