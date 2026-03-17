import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

const routes: Routes = [
  { path: '', loadChildren: () => import('./features/home/home.module').then(m => m.HomeModule) },
  { path: 'auth', loadChildren: () => import('./features/auth/auth.module').then(m => m.AuthModule) },
  { path: 'admin', loadChildren: () => import('./features/admin/admin.module').then(m => m.AdminModule) },
  { path: 'parent', loadChildren: () => import('./features/parent/parent.module').then(m => m.ParentModule) },
  { path: 'student', loadChildren: () => import('./features/student/student.module').then(m => m.StudentModule) },
  { path: '**', redirectTo: '/auth/login' } // Fallback generic route
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
