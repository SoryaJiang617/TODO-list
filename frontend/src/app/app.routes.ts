import { Routes } from '@angular/router';
import { TodosComponent } from './pages/todos.component';

export const routes: Routes = [
  { path: '', component: TodosComponent },
  { path: '**', redirectTo: '' }
];
