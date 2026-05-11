import { Component, Inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AppointmentService } from '../../../services/appointment.service';
import { PatientService } from '../../../services/patient.service';

@Component({
  selector: 'app-appointment-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule,
    MatDatepickerModule,
    ReactiveFormsModule
  ],
  templateUrl: './appointment-dialog.component.html',
  styleUrls: ['./appointment-dialog.component.css']
})
export class AppointmentDialogComponent implements OnInit {
  form: FormGroup;
  isEdit: boolean;
  patients: any[] = [];
  statuses = [
    { value: 5, label: 'Pendiente' },
    { value: 1, label: 'Confirmada' },
    { value: 3, label: 'Completada' },
    { value: 2, label: 'Cancelada' },
    { value: 4, label: 'No asistió' }
  ];

  constructor(
    private fb: FormBuilder,
    private appointmentService: AppointmentService,
    private patientService: PatientService,
    public dialogRef: MatDialogRef<AppointmentDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any
  ) {
    this.isEdit = !!data.id;
    
    // Parse date and time from the ISO string
    const dateObj = data.appointmentDate ? new Date(data.appointmentDate) : new Date();
    const datePart = dateObj;
    const timePart = dateObj.toTimeString().substring(0, 5);

    this.form = this.fb.group({
      id: [data.id || 0],
      patientId: [data.patientId || '', Validators.required],
      doctorName: [data.doctorName || '', Validators.required],
      date: [datePart, Validators.required],
      time: [timePart, Validators.required],
      status: [data.status || 5, Validators.required],
      reason: [data.reason || ''],
      diagnosis: [data.diagnosis || ''],
      treatment: [data.treatment || '']
    }, { validators: this.futureDateValidator });
  }

  futureDateValidator(group: FormGroup) {
    const date = group.get('date')?.value;
    const time = group.get('time')?.value;
    if (!date || !time) return null;
    
    const combinedDate = new Date(date);
    const [hours, minutes] = time.split(':');
    combinedDate.setHours(parseInt(hours), parseInt(minutes));
    
    return combinedDate > new Date() ? null : { pastDate: true };
  }

  ngOnInit(): void {
    this.loadPatients();
  }

  loadPatients() {
    this.patientService.getPatients().subscribe(data => {
      this.patients = data;
    });
  }

  onSave() {
    if (this.form.valid) {
      const val = this.form.value;
      const combinedDate = new Date(val.date);
      const [hours, minutes] = val.time.split(':');
      combinedDate.setHours(parseInt(hours), parseInt(minutes));

      const appointment = {
        ...val,
        appointmentDate: combinedDate.toISOString()
      };
      
      delete appointment.date;
      delete appointment.time;

      if (this.isEdit) {
        this.appointmentService.updateAppointment(appointment).subscribe(() => {
          this.dialogRef.close(true);
        });
      } else {
        this.appointmentService.createAppointment(appointment).subscribe(() => {
          this.dialogRef.close(true);
        });
      }
    }
  }

  onCancel() {
    this.dialogRef.close(false);
  }
}
