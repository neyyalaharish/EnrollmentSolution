export interface Enrollment {
  id?: number;                  // Optional for creation, required after fetch
  firstName: string;
  lastName: string;
  dateOfBirth: string;          // ISO string like "1990-01-01"
  state: string;
}
