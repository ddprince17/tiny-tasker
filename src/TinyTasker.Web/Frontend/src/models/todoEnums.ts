// These values intentionally mirror the backend C# enums in
// TinyTasker.Contracts/Todos/TodoStatus.cs and TodoPriority.cs.
export const TodoStatus = Object.freeze({
  Backlog: 1,
  InProgress: 2,
  Completed: 3,
  Archived: 4
} as const);

export const TodoPriority = Object.freeze({
  Low: 1,
  Medium: 2,
  High: 3,
  Critical: 4
} as const);

export type TodoStatusValue = (typeof TodoStatus)[keyof typeof TodoStatus];
export type TodoPriorityValue = (typeof TodoPriority)[keyof typeof TodoPriority];

export interface TodoOption<TValue extends number> {
  value: TValue;
  label: string;
}

export const todoStatusOptions: ReadonlyArray<TodoOption<TodoStatusValue>> = Object.freeze([
  { value: TodoStatus.Backlog, label: "Backlog" },
  { value: TodoStatus.InProgress, label: "In Progress" },
  { value: TodoStatus.Completed, label: "Completed" }
]);

export const todoStatusDisplayOptions: ReadonlyArray<TodoOption<TodoStatusValue>> = Object.freeze([
  ...todoStatusOptions,
  { value: TodoStatus.Archived, label: "Archived" }
]);

export const todoPriorityOptions: ReadonlyArray<TodoOption<TodoPriorityValue>> = Object.freeze([
  { value: TodoPriority.Low, label: "Low" },
  { value: TodoPriority.Medium, label: "Medium" },
  { value: TodoPriority.High, label: "High" },
  { value: TodoPriority.Critical, label: "Critical" }
]);
