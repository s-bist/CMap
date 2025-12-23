import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'lib-create-client',
  imports: [
    CommonModule, 
    ReactiveFormsModule
  ],
  templateUrl: './create-client.html',
  styleUrl: './create-client.css',
})
export class CreateClientComponent {
  // Injecting modern Angular services
  private fb = inject(FormBuilder);
  private http = inject(HttpClient);

  // Status variables for the UI
  isSubmitting = false;
  successMessage = '';
  errorMessage = '';

  // Defining the form structure with validation
  clientForm = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3)]],
    industry: ['', [Validators.required]]
  });

  onSubmit() {
    if (this.clientForm.valid) {
      this.isSubmitting = true;
      this.successMessage = '';
      this.errorMessage = '';

      // This URL must match your .NET API port (likely 5127 or 5000)
      const apiUrl = 'http://localhost:5127/api/Identity/clients';

      this.http.post(apiUrl, this.clientForm.value).subscribe({
        next: (response) => {
          this.successMessage = 'Client created successfully in the database!';
          this.clientForm.reset();
          this.isSubmitting = false;
        },
        error: (err) => {
          console.error('API Error:', err);
          this.errorMessage = 'Could not save client. Is the .NET API running?';
          this.isSubmitting = false;
        }
      });
    }
  }
}
