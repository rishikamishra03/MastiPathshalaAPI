import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { DashboardComponent } from './dashboard/dashboard.component';
import { CoursesComponent } from './courses/courses.component';
import { LessonViewerComponent } from './lesson-viewer/lesson-viewer.component';
import { QuizComponent } from './quiz/quiz.component';
import { RewardsComponent } from './rewards/rewards.component';

const routes: Routes = [
  { path: '', component: DashboardComponent },
  { path: 'dashboard', redirectTo: '', pathMatch: 'full' },
  { path: 'courses', component: CoursesComponent },
  { path: 'courses/:id', component: LessonViewerComponent },
  { path: 'quiz/:id', component: QuizComponent },
  { path: 'rewards', component: RewardsComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class StudentRoutingModule { }
