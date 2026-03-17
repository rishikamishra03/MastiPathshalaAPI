import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-dashboard',
  standalone: false,
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  totalStudents = 142;
  totalParents = 89;
  activeCourses = 15;
  recentRegistrations = [
    { name: 'Rishika Mishra', role: 'Parent', date: new Date() }
  ];

  constructor() { }

  ngOnInit(): void {
  }
}
