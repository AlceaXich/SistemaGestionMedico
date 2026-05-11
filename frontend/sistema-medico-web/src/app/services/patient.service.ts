import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';


@Injectable({
  providedIn: 'root',
})

export class PatientService {

  private apiUrl = 'http://localhost:5198/api/Patients';

  constructor(private http: HttpClient) {}

  getPatients() {
    return this.http.get<any[]>(this.apiUrl);
  }

  getPatientById(id: number) {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  createPatient(patient: any) {
    return this.http.post(this.apiUrl, patient);
  }

  updatePatient(patient: any) {
    return this.http.put(`${this.apiUrl}/${patient.id}`, patient);
  }

  deletePatient(id: number) {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}