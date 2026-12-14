import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';

@Service()
export class AuthService {
  private readonly _httpClient = inject(HttpClient);
}
