import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { PatientService } from '../../../services/patient.service';


@Component({
  selector: 'app-patient-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule,
    ReactiveFormsModule
  ],
  templateUrl: './patient-dialog.component.html',
  styleUrls: ['./patient-dialog.component.css']
})
export class PatientDialogComponent {
  form: FormGroup;
  isEdit: boolean;
  genders: string[] = ['Masculino', 'Femenino', 'Otro'];

  constructor(
    private fb: FormBuilder,
    private patientService: PatientService,
    public dialogRef: MatDialogRef<PatientDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any
  ) {
    this.isEdit = !!data.id;
    this.form = this.fb.group({
      id: [data.id || 0],
      firstName: [data.firstName || '', Validators.required],
      lastName: [data.lastName || '', Validators.required],
      birthDate: [data.birthDate || '', Validators.required],
      gender: [data.gender || ''],
      address: [data.address || ''],
      phone: [data.phone || ''],
      email: [data.email || '', [Validators.email]]
    });
  }

  onSave() {
    if (this.form.valid) {
      const patient = this.form.value;
      if (this.isEdit) {
        this.patientService.updatePatient(patient).subscribe(() => {
          this.dialogRef.close(true);
        });
      } else {
        this.patientService.createPatient(patient).subscribe(() => {
          this.dialogRef.close(true);
        });
      }
    }
  }

  onCancel() {
    this.dialogRef.close(false);
  }
}
