import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '@services/auth-service';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { FloatLabelModule } from 'primeng/floatlabel';
import { InputTextModule } from 'primeng/inputtext';
import { PasswordModule } from 'primeng/password';

@Component({
  imports: [
    CardModule,
    ReactiveFormsModule,
    FloatLabelModule,
    InputTextModule,
    PasswordModule,
    ButtonModule,
  ],
  selector: 'app-register-page',
  styleUrl: './register-page.scss',
  templateUrl: './register-page.html',
})
export class RegisterPage {
  private readonly _fb = inject(FormBuilder);
  private readonly _authService = inject(AuthService);
  private readonly _router = inject(Router);

  username = new FormControl('', [Validators.required, Validators.maxLength(50)]);
  email = new FormControl('', [Validators.required, Validators.maxLength(255), Validators.email]);
  password = new FormControl('', [Validators.required, Validators.maxLength(255)]);

  registerForm = this._fb.group({
    username: this.username,
    email: this.email,
    password: this.password,
  });

  registerError = signal<string>('');

  async onSubmit() {
    if (this.registerForm.valid) {
      this._authService
        .register({
          username: this.registerForm.value.username!,
          email: this.registerForm.value.email!,
          password: this.registerForm.value.password!,
        })
        .subscribe({
          next: () => {
            this._router.navigate(['/auth/login']);
          },
          error: (err) => {
            console.error(err);
            this.registerError.set("Echec de l'inscription");
          },
        });
    }
  }
}
