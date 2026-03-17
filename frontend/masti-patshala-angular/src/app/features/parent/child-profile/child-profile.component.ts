import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ChildService, Child } from '../../../core/services/child.service';

@Component({
  selector: 'app-child-profile',
  standalone: false,
  templateUrl: './child-profile.component.html',
  styleUrls: ['./child-profile.component.scss']
})
export class ChildProfileComponent implements OnInit {
  childId: string | null = null;
  child: Child | null = null;
  isLoading = true;
  isEditing = false;

  editNickname = '';
  editAvatarUrl = '';

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private childService: ChildService
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const idParam = params.get('id');
      if (idParam && idParam !== 'new') {
        this.childId = idParam;
        this.loadChildProfile();
      } else {
        this.isEditing = true;
        this.isLoading = false;
      }
    });
  }

  loadChildProfile(): void {
    if (!this.childId) return;
    this.isLoading = true;
    this.childService.getChildById(this.childId).subscribe({
      next: (data) => {
        this.child = data;
        this.editNickname = data.nickname;
        this.editAvatarUrl = data.avatarUrl || '';
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
      }
    });
  }

  toggleEdit(): void {
    this.isEditing = !this.isEditing;
  }

  saveProfile(): void {
    if (this.child) {
      this.child.nickname = this.editNickname;
      this.child.avatarUrl = this.editAvatarUrl;
      this.isEditing = false;
    } else {
      console.log('Creating new child', { nickname: this.editNickname });
      this.router.navigate(['/parent']);
    }
  }

  deleteProfile(): void {
    if (confirm('Are you sure you want to remove this child profile?')) {
      if (this.childId) {
        this.childService.deleteChild(this.childId).subscribe({
          next: () => this.router.navigate(['/parent']),
          error: () => this.router.navigate(['/parent'])
        });
      }
    }
  }
}
