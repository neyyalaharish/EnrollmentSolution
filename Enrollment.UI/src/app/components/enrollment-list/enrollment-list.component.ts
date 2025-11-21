import { Component, OnInit } from '@angular/core';
import { EnrollmentService } from '../../services/enrollment.service';
import { Enrollment } from '../../models/enrollment';
import { Router } from '@angular/router';

@Component({
  selector: 'app-enrollment-list',
  template: `
    <h2>All Enrollments</h2>

    <div *ngIf="enrollments.length === 0">No enrollments yet. <a routerLink="/add">Add one</a>!</div>

    <table *ngIf="enrollments.length > 0">
      <thead>
        <tr>
          <th>ID</th>
          <th>Name</th>
          <th>Date of Birth</th>
          <th>State</th>
          <th>Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr *ngFor="let e of enrollments">
          <td>{{ e.id }}</td>
          <td>{{ e.firstName }} {{ e.lastName }}</td>
          <td>{{ e.dateOfBirth | date:'mediumDate' }}</td>
          <td>{{ e.state }}</td>
          <td>
            <button (click)="edit(e.id!)">Edit</button>
            <button (click)="remove(e.id!)" style="margin-left: 8px; background: #d32f2f;">
              Delete
            </button>
          </td>
        </tr>
      </tbody>
    </table>
  `,
  styles: [`
    table { width: 100%; border-collapse: collapse; margin-top: 1rem; }
    th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
    th { background-color: #f5f5f5; }
    tr:nth-child(even) { background-color: #fafafa; }
    button { padding: 6px 12px; cursor: pointer; }
    button:hover { opacity: 0.9; }
  `]
})
export class EnrollmentListComponent implements OnInit {
  enrollments: Enrollment[] = [];

  constructor(private api: EnrollmentService, private router: Router) {}

  ngOnInit(): void {
    this.loadAll();
  }

  loadAll(): void {
    this.api.getAll().subscribe({
      next: (data) => this.enrollments = data,
      error: (err) => alert('Failed to load enrollments: ' + err.message)
    });
  }

  edit(id: number): void {
    this.router.navigate(['/edit', id]);
  }

  remove(id: number): void {
    if (confirm('Are you sure you want to delete this enrollment?')) {
      this.api.delete(id).subscribe({
        next: () => {
          this.enrollments = this.enrollments.filter(e => e.id !== id);
          alert('Deleted successfully');
        },
        error: () => alert('Delete failed')
      });
    }
  }
}