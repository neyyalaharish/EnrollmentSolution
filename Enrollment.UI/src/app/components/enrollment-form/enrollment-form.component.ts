import { Component } from '@angular/core';
import { EnrollmentService } from '../../services/enrollment.service';
import { Enrollment } from '../../models/enrollment';

@Component({
  selector: 'app-enrollment-form',
  template: `
  <form (ngSubmit)="submit()" #f="ngForm">
    <label>First Name <input name="firstName" [(ngModel)]="model.firstName"></label><br>
    <label>Last Name <input name="lastName" [(ngModel)]="model.lastName"></label><br>
    <label>DOB <input type="date" name="dob" [(ngModel)]="model.dateOfBirth"></label><br>
    <label>State <input name="state" maxlength="2" [(ngModel)]="model.state"></label><br>
    <button type="submit">Submit</button>
  </form>

  <div *ngIf="result">
    <h3>Result</h3>
    <pre>{{ result | json }}</pre>
  </div>
  `
})
export class EnrollmentFormComponent {
  model: Enrollment = { firstName: '', lastName: '', dateOfBirth: '', state: ''};
  result: any;

  constructor(private api: EnrollmentService) {}

  submit() {
    this.api.add(this.model).subscribe(res => this.result = res, err => this.result = err);
  }
}
