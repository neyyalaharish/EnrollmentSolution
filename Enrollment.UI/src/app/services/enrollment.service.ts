import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Enrollment } from '../models/enrollment';

@Injectable({ providedIn: 'root' })
export class EnrollmentService {
  // REST bridge endpoint that calls the SOAP service
  private base = 'http://localhost:5001/api/enrollments';

  constructor(private http: HttpClient) {}

  add(model: Enrollment): Observable<any> {
    return this.http.post(this.base, {
      firstName: model.firstName,
      lastName: model.lastName,
      dateOfBirth: model.dateOfBirth,
      state: model.state
    });
  }

  get(id: number): Observable<any> {
    return this.http.get(`${this.base}/${id}`);
  }
}
