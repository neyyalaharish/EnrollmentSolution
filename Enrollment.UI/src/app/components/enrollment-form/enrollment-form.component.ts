import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { EnrollmentService } from '../../services/enrollment.service';
import { Enrollment } from '../../models/enrollment';

@Component({
  selector: 'app-enrollment-form',
  template: `
    <h2>{{ isEditMode ? 'Edit' : 'Add New' }} Enrollment</h2>

    <form (ngSubmit)="submit()" #f="ngForm">
      <div>
        <label>First Name <br>
          <input required name="firstName" [(ngModel)]="model.firstName">
        </label>
      </div>
      <div>
        <label>Last Name <br>
          <input required name="lastName" [(ngModel)]="model.lastName">
        </label>
      </div>
      <div>
        <label>Date of Birth <br>
          <input type="date" required name="dob" [(ngModel)]="model.dateOfBirth">
        </label>
      </div>
      <div>
        <label>State (2 letters) <br>
          <input required name="state" maxlength="2" [(ngModel)]="model.state" style="text-transform: uppercase;">
        </label>
      </div>

      <button type="submit" [disabled]="!f.valid">
        {{ isEditMode ? 'Update' : 'Create' }}
      </button>
      <button type="button" (click)="cancel()" style="margin-left: 10px;">
        Cancel
      </button>
    </form>

    <div *ngIf="error" style="color: red; margin-top: 1rem;">
      {{ error }}
    </div>
  `,
  styles: [`div { margin: 1rem 0; } input { width: 100%; padding: 8px; }`]
})
export class EnrollmentFormComponent implements OnInit {
  model: Enrollment = { firstName: '', lastName: '', dateOfBirth: '', state: '' };
  isEditMode = false;
  editId?: number;
  error = '';

  constructor(
    private api: EnrollmentService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      const id = params['id'];
      if (id) {
        this.isEditMode = true;
        this.editId = +id;
        this.api.get(this.editId).subscribe({
          next: (data: any) => {
            this.model = data;
            // Ensure date is in YYYY-MM-DD format for input[type=date]
            if (this.model.dateOfBirth) {
              this.model.dateOfBirth = this.model.dateOfBirth.substring(0, 10);
            }
          },
          error: () => this.error = 'Failed to load enrollment'
        });
      }
    });
  }

  submit(): void {
    const obs = this.isEditMode && this.editId
      ? this.api.update(this.editId, this.model)
      : this.api.add(this.model);

    obs.subscribe({
      next: () => this.router.navigate(['/']),
      error: (err) => this.error = 'Operation failed: ' + (err.error?.message || err.message)
    });
  }

  cancel(): void {
    this.router.navigate(['/']);
  }
}