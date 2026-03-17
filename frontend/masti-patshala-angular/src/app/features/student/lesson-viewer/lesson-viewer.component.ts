import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, ParamMap } from '@angular/router';
import { CourseService, Course } from '../../../core/services/course.service';
import { LessonService, Lesson } from '../../../core/services/lesson.service';
import { ProgressService } from '../../../core/services/progress.service';
import { AuthService } from '../../../core/services/auth.service';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';

@Component({
  selector: 'app-lesson-viewer',
  standalone: false,
  templateUrl: './lesson-viewer.component.html',
  styleUrls: ['./lesson-viewer.component.scss']
})
export class LessonViewerComponent implements OnInit {
  courseId: string | null = null;
  course: Course | null = null;
  lessons: Lesson[] = [];
  currentLesson: Lesson | null = null;
  safeUrl: SafeResourceUrl | null = null;
  isLoading = true;

  constructor(
    private route: ActivatedRoute,
    private courseService: CourseService,
    private lessonService: LessonService,
    private progressService: ProgressService,
    private authService: AuthService,
    private sanitizer: DomSanitizer
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe((params: ParamMap) => {
      this.courseId = params.get('id');
      if (this.courseId) {
        this.loadCourse(this.courseId);
      }
    });
  }

  loadCourse(id: string): void {
    this.courseService.getCourseById(id).subscribe((course: Course) => {
      this.course = course;
      this.loadLessons(id);
    });
  }

  loadLessons(courseId: string): void {
    this.lessonService.getLessonsByCourse(courseId).subscribe((lessons: Lesson[]) => {
      this.lessons = lessons;
      if (lessons.length > 0) {
        this.selectLesson(lessons[0]);
      }
      this.isLoading = false;
    });
  }

  selectLesson(lesson: Lesson): void {
    this.currentLesson = lesson;
    this.safeUrl = null;
    if (lesson.contentUrl) {
      if (this.isVideo()) {
        this.safeUrl = this.sanitizer.bypassSecurityTrustResourceUrl(lesson.contentUrl);
      }
    }
    // Auto-complete lesson when viewed
    this.markAsCompleted(lesson.id);
  }

  markAsCompleted(lessonId: string): void {
    const user = this.authService.currentUserValue;
    if (user && user.childId && this.courseId) {
      const payload = {
        childId: user.childId,
        courseId: this.courseId,
        lessonId: lessonId,
        status: 2, // Completed
        percentComplete: 100
      };
      // For now, we update progress. Ideally we create if not exists.
      this.progressService.updateProgress(lessonId, payload as any).subscribe();
    }
  }

  isAlphabet(): boolean { return this.course?.category === 'Alphabets'; }
  isNumber(): boolean { return this.course?.category === 'Numbers'; }
  isMaths(): boolean { return this.course?.category === 'Maths'; }
  isPhysics(): boolean { return this.course?.category === 'Physics'; }
  
  isCardView(): boolean { 
    return ['Alphabets', 'Numbers', 'Maths'].includes(this.course?.category || ''); 
  }

  isVideo(): boolean { 
    return ['Stories', 'Rhymes', 'Physics'].includes(this.course?.category || ''); 
  }
}
