import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root',
})
export class AppointmentService {
  private apiUrl = 'http://localhost:5198/api/appointments';

  constructor(private http: HttpClient) {}

  getAppointments() {
    return this.http.get<any[]>(this.apiUrl);
  }

  getAppointmentById(id: number) {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  createAppointment(appointment: any) {
    return this.http.post(this.apiUrl, appointment);
  }

  updateAppointment(appointment: any) {
    return this.http.put(`${this.apiUrl}/${appointment.id}`, appointment);
  }

  deleteAppointment(id: number) {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
