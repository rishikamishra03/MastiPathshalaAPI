import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { StudentRoutingModule } from './student-routing.module';
import { DashboardComponent } from './dashboard/dashboard.component';
import { CoursesComponent } from './courses/courses.component';
import { LessonViewerComponent } from './lesson-viewer/lesson-viewer.component';
import { QuizComponent } from './quiz/quiz.component';
import { RewardsComponent } from './rewards/rewards.component';


@NgModule({
  declarations: [
    DashboardComponent,
    CoursesComponent,
    LessonViewerComponent,
    QuizComponent,
    RewardsComponent
  ],
  imports: [
    CommonModule,
    StudentRoutingModule
  ]
})
export class StudentModule { }
