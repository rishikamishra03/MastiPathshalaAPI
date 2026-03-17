import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../../core/services/auth.service';
import { ChildService, Child } from '../../../core/services/child.service';
import { ProgressService, Progress } from '../../../core/services/progress.service';
import { CourseService, Course } from '../../../core/services/course.service';
import { QuizService, Quiz } from '../../../core/services/quiz.service';
import { User } from '../../../core/models/user.interface';

@Component({
  selector: 'app-dashboard',
  standalone: false,
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  child: Child | null = null;
  progressRecords: Progress[] = [];
  courses: Course[] = [];
  quizzes: Quiz[] = [];
  isLoading = true;

  studentName = 'Learner';
  level = 1;
  currentXP = 0;
  nextLevelXP = 1000;
  dailyStreak = 0;
  
  categories = [
    { name: 'Alphabets', icon: '🔤', color: 'bg-primary-500' },
    { name: 'Numbers', icon: '🔢', color: 'bg-secondary' },
    { name: 'Stories', icon: '📖', color: 'bg-accent' },
    { name: 'Rhymes', icon: '🎶', color: 'bg-success' },
    { name: 'Maths', icon: '➗', color: 'bg-warning' },
    { name: 'Physics', icon: '🧪', color: 'bg-purple-500' }
  ];

  constructor(
    private authService: AuthService,
    private childService: ChildService,
    private progressService: ProgressService,
    private courseService: CourseService,
    private quizService: QuizService
  ) {}

  ngOnInit(): void {
    this.authService.currentUser$.subscribe((user: User | null) => {
      if (user && user.childId) {
        this.loadChildData(user.childId);
        this.loadCourses();
        this.loadQuizzes();
      }
    });
  }

  loadCourses(): void {
    this.courseService.getAllCourses().subscribe((data: Course[]) => {
      this.courses = data;
    });
  }

  loadQuizzes(): void {
    this.quizService.getQuizzes().subscribe((data: Quiz[]) => {
      this.quizzes = data;
    });
  }

  loadChildData(childId: string): void {
    this.childService.getChildById(childId).subscribe((child: Child) => {
      this.child = child;
      this.studentName = child.nickname;
      this.loadProgress(childId);
    });
  }

  loadProgress(childId: string): void {
    this.progressService.getProgressForChild(childId).subscribe((records: Progress[]) => {
      this.progressRecords = records;
      this.calculateStats(records);
      this.isLoading = false;
    });
  }

  getCoursesByCategory(category: string): Course[] {
    return this.courses.filter(c => c.category === category);
  }

  calculateStats(records: Progress[]): void {
    const completedCount = records.filter(p => p.status === 2).length;
    this.currentXP = completedCount * 100;
    this.level = Math.floor(this.currentXP / 1000) + 1;
    this.nextLevelXP = this.level * 1000;
    this.dailyStreak = records.length > 0 ? 1 : 0;
  }

  getProgressPercentage(): number {
    return (this.currentXP / this.nextLevelXP) * 100;
  }
}
