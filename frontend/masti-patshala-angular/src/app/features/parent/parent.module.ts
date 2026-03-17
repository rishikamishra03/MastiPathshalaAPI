import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';

import { ParentRoutingModule } from './parent-routing.module';
import { DashboardComponent } from './dashboard/dashboard.component';
import { ChildProfileComponent } from './child-profile/child-profile.component';
import { ChildProgressComponent } from './child-progress/child-progress.component';

@NgModule({
  declarations: [
    DashboardComponent,
    ChildProfileComponent,
    ChildProgressComponent
  ],
  imports: [
    CommonModule,
    ParentRoutingModule,
    FormsModule,
    ReactiveFormsModule
  ]
})
export class ParentModule { }
