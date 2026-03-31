import type { TodoPriorityValue, TodoStatusValue } from "./todoEnums";

export interface TodoSummary {
  total: number;
  backlog: number;
  inProgress: number;
  completed: number;
  overdue: number;
}

export interface TodoItem {
  id: string;
  title: string;
  description: string | null;
  dueDate: string | null;
  priority: TodoPriorityValue;
  status: TodoStatusValue;
  createdAtUtc: string;
  updatedAtUtc: string;
  completedAtUtc: string | null;
  isOverdue: boolean;
}

export interface TodoListPage {
  items: TodoItem[];
  summary: TodoSummary;
  nextCursor: string | null;
}

export interface TodoFilters {
  search: string;
  statuses: TodoStatusValue[];
  priority: TodoPriorityValue | null;
  includeArchived: boolean;
}

export interface CreateTodoItemPayload {
  title: string;
  description: string | null;
  dueDate: string | null;
  priority: TodoPriorityValue;
}

export interface UpdateTodoItemPayload extends CreateTodoItemPayload {
  status: TodoStatusValue;
}
