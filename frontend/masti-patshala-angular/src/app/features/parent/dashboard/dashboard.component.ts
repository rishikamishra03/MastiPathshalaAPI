import { Component, OnInit } from '@angular/core';
import { ChildService, Child } from '../../../core/services/child.service';
import { AuthService } from '../../../core/services/auth.service';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { User } from '../../../core/models/user.interface';

@Component({
  selector: 'app-dashboard',
  standalone: false,
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  children: Child[] = [];
  isLoading = true;
  showAddForm = false;
  addChildForm: FormGroup;

  constructor(
    private childService: ChildService,
    private authService: AuthService,
    private fb: FormBuilder
  ) {
    this.addChildForm = this.fb.group({
      nickname: ['', [Validators.required, Validators.minLength(2)]],
      dateOfBirth: [''],
      avatarUrl: ['']
    });
  }

  ngOnInit(): void {
    this.loadChildren();
  }

  loadChildren(): void {
    this.authService.currentUser$.subscribe((user: User | null) => {
      if (user && user.id) {
        this.childService.getChildrenForParent(user.id).subscribe({
          next: (data: Child[]) => {
            this.children = data;
            this.isLoading = false;
          },
          error: () => this.isLoading = false
        });
      }
    });
  }

  toggleAddForm(): void {
    this.showAddForm = !this.showAddForm;
    if (!this.showAddForm) {
      this.addChildForm.reset();
    }
  }

  onAddChild(): void {
    if (this.addChildForm.invalid) {
      this.addChildForm.markAllAsTouched();
      return;
    }

    this.authService.currentUser$.subscribe(user => {
      if (user && user.id) {
        const payload = {
          ...this.addChildForm.value,
          userId: 0, // This is for the child's own user record which might not exist yet
          parentId: user.id
        };

        this.childService.createChild(payload).subscribe({
          next: () => {
            this.toggleAddForm();
            this.loadChildren();
          },
          error: (err: any) => {
            console.error('Error adding child', err);
          }
        });
      }
    });
  }
}
