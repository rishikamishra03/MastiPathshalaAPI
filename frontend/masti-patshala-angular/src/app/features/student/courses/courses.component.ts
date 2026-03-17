import { Component, OnInit } from '@angular/core';

export interface Course {
  id: number;
  title: string;
  category: string;
  thumbnail: string;
  progress: number;
  totalLessons: number;
  completedLessons: number;
  color: string;
}

@Component({
  selector: 'app-courses',
  standalone: false,
  templateUrl: './courses.component.html',
  styleUrls: ['./courses.component.scss']
})
export class CoursesComponent implements OnInit {
  courses: Course[] = [
    {
      id: 1,
      title: 'Space Adventure: The Solar System',
      category: 'Science',
      thumbnail: '🪐',
      progress: 60,
      totalLessons: 5,
      completedLessons: 3,
      color: 'bg-primary-500'
    },
    {
      id: 2,
      title: 'Math Wizards: Addition & Subtraction',
      category: 'Math',
      thumbnail: '🔢',
      progress: 20,
      totalLessons: 10,
      completedLessons: 2,
      color: 'bg-secondary'
    },
    {
      id: 3,
      title: 'Reading Magic: Phonics Level 1',
      category: 'Reading',
      thumbnail: '📖',
      progress: 100,
      totalLessons: 8,
      completedLessons: 8,
      color: 'bg-accent'
    },
    {
      id: 4,
      title: 'Dinosaur Discoveries',
      category: 'History',
      thumbnail: '🦖',
      progress: 0,
      totalLessons: 4,
      completedLessons: 0,
      color: 'bg-green-500'
    }
  ];

  filteredCourses: Course[] = [];
  activeFilter: string = 'All';
  categories = ['All', 'Math', 'Science', 'Reading', 'History'];

  constructor() {}

  ngOnInit(): void {
    this.filteredCourses = this.courses;
  }

  filterByCategory(cat: string): void {
    this.activeFilter = cat;
    if (cat === 'All') {
      this.filteredCourses = this.courses;
    } else {
      this.filteredCourses = this.courses.filter(c => c.category === cat);
    }
  }
}
