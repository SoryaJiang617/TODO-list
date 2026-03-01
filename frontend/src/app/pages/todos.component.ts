import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TodoService, TodoItem } from '../services/todo.service';

@Component({
  selector: 'app-todos',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="wrap">
      <h1>TODO List</h1>

      <form (ngSubmit)="create()">
        <input
          [(ngModel)]="title"
          name="title"
          placeholder="Add a task..."
          required
        />
        <button type="submit">Add</button>
      </form>

      <ul>
        <li *ngFor="let t of list()">
          <span>{{ t.title }}</span>
          <button (click)="del(t.id)">Delete</button>
        </li>
      </ul>
    </div>
  `,
  styles: [`
    .wrap { max-width: 680px; margin: 2rem auto; padding: 0 1rem; }
    form { display: flex; gap: .5rem; margin-bottom: 1rem; }
    input { flex: 1; padding: .5rem .75rem; }
    button { padding: .5rem .9rem; cursor: pointer; }
    ul { list-style: none; padding: 0; }
    li { display: flex; justify-content: space-between; padding: .6rem 0; border-bottom: 1px solid #eee; }
  `]
})
export class TodosComponent implements OnInit {
  private api = inject(TodoService);
  list = signal<TodoItem[]>([]);
  title = '';

  ngOnInit() { this.refresh(); }

  refresh() {
    this.api.getAll().subscribe(res => this.list.set(res));
  }

  create() {
    const t = this.title.trim();
    if (!t) return;
    this.api.add(t).subscribe(() => {
      this.title = '';
      this.refresh();
    });
  }

  del(id: string) {
    this.api.remove(id).subscribe(() => this.refresh());
  }
}

