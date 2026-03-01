import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

export interface TodoItem {
  id: string;
  title: string;
  isDone: boolean;
}

const API_BASE = 'http://localhost:5099/api/todos'; 

@Injectable({ providedIn: 'root' })
export class TodoService {
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<TodoItem[]>(API_BASE);
  }

  add(title: string) {
    return this.http.post<TodoItem>(API_BASE, { title });
  }

  remove(id: string) {
    return this.http.delete(`${API_BASE}/${id}`);
  }
}

