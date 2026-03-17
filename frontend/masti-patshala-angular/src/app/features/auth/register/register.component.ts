import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: false,
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss']
})
export class RegisterComponent implements OnInit {
  registerForm: FormGroup;
  errorMessage = '';
  isLoading = false;

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private authService: AuthService
  ) {
    this.registerForm = this.fb.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      role: ['Parent', Validators.required]
    });
  }

  ngOnInit(): void {}

  onSubmit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }
    
    this.errorMessage = '';
    this.isLoading = true;

    // Map to RegisterRequestDto
    const formVals = this.registerForm.value;
    const payload = {
      email: formVals.email,
      fullName: `${formVals.firstName} ${formVals.lastName}`.trim(),
      password: formVals.password,
      role: formVals.role === 'Parent' ? 2 : 3 // 2 = Parent, 3 = Child in UserRole enum
    };

    // Use the correct register API endpoint
    this.authService.register(payload).subscribe({
      next: (res) => {
        this.isLoading = false;
        // On success, navigate to the login page so they can authenticate and get a token
        this.router.navigate(['/auth/login']);
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = err?.error?.error || err?.error?.message || 'Registration failed. Please check your details.';
        console.error('Registration error', err);
      }
    });
  }
}
