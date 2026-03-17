import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { DashboardComponent } from './dashboard/dashboard.component';
import { ChildProfileComponent } from './child-profile/child-profile.component';
import { ChildProgressComponent } from './child-progress/child-progress.component';

const routes: Routes = [
  { path: '', component: DashboardComponent },
  { path: 'dashboard', redirectTo: '', pathMatch: 'full' },
  { path: 'child/:id', component: ChildProfileComponent },
  { path: 'child/:id/progress', component: ChildProgressComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ParentRoutingModule { }
