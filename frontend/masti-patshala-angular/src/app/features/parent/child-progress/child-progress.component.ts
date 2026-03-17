import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ChildService, Child } from '../../../core/services/child.service';

@Component({
  selector: 'app-child-progress',
  standalone: false,
  templateUrl: './child-progress.component.html',
  styleUrls: ['./child-progress.component.scss']
})
export class ChildProgressComponent implements OnInit {
  childId: string | null = null;
  child: Child | null = null;
  isLoading = true;

  // Mock analytics arrays
  recentScores: any[] = [
    { subject: 'Math: Addition', score: 95, date: new Date() },
    { subject: 'Science: Planets', score: 80, date: new Date(Date.now() - 86400000) },
    { subject: 'Reading: Phonics', score: 100, date: new Date(Date.now() - 172800000) }
  ];

  constructor(
    private route: ActivatedRoute,
    private childService: ChildService
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const idParam = params.get('id');
      if (idParam) {
        this.childId = idParam;
        this.loadChildProgress();
      }
    });
  }

  loadChildProgress(): void {
    if (!this.childId) return;
    this.isLoading = true;
    this.childService.getChildById(this.childId).subscribe({
      next: (data) => {
        this.child = data ? data : null;
        this.isLoading = false;
      },
      error: () => this.isLoading = false
    });
  }
}
