import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Enrollment } from '../models/enrollment';

@Injectable({ providedIn: 'root' })
export class EnrollmentService {
  private base = 'http://localhost:5001/api/enrollments';

  constructor(private http: HttpClient) {}

  add(model: Enrollment): Observable<any> {
    return this.http.post(this.base, model);
  }

  get(id: number): Observable<any> {
    return this.http.get(`${this.base}/${id}`);
  }

  getAll(): Observable<Enrollment[]> {
    return this.http.get<Enrollment[]>(this.base);
  }

  update(id: number, model: Enrollment): Observable<any> {
    return this.http.put(`${this.base}/${id}`, model);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.base}/${id}`);
  }
}