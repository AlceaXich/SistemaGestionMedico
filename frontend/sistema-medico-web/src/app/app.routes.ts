import { Routes } from '@angular/router';
import { PatientsComponent } from './pages/patients/patients.component';
import { AppointmentsComponent } from './pages/appointments/appointments.component';


export const routes: Routes = [
  {
    path: 'patients',
    component: PatientsComponent
  },
  {
    path: 'appointments',
    component: AppointmentsComponent
  },
  {
    path: '',
    redirectTo: 'patients',
    pathMatch: 'full'
  }
];
