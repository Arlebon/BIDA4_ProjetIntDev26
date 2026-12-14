import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { CardModule } from 'primeng/card';
import { FloatLabelModule } from 'primeng/floatlabel';
import { InputTextModule } from 'primeng/inputtext';
import { PasswordModule } from 'primeng/password';
import { ButtonModule } from 'primeng/button';
import { MessageModule } from 'primeng/message';
import { AuthService } from '@services/auth-service';
import { Router } from '@angular/router';

@Component({
  imports: [
    CardModule,
    ReactiveFormsModule,
    FloatLabelModule,
    InputTextModule,
    PasswordModule,
    ButtonModule,
    MessageModule,
  ],
  selector: 'app-login-page',
  styleUrl: './login-page.scss',
  templateUrl: './login-page.html',
})
export class LoginPage {
  private readonly _fb = inject(FormBuilder);
  private readonly _authService = inject(AuthService);
  private readonly _router = inject(Router);

  login = new FormControl('', [Validators.required, Validators.maxLength(255)]);
  password = new FormControl('', [Validators.required, Validators.maxLength(255)]);

  loginForm = this._fb.group({
    login: this.login,
    password: this.password,
  });

  loginError = signal<string>('');

  async onSubmit() {
    if (this.loginForm.valid) {
      this._authService
        .login({
          login: this.loginForm.value.login!,
          password: this.loginForm.value.password!,
        })
        .subscribe({
          next: () => {
            this._router.navigate(['/']);
          },
          error: (err) => {
            console.error(err);
            this.loginError.set('Echec de la connexion');
          },
        });
    }
  }
}
