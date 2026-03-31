import type { CreateTodoItemPayload, TodoFilters, TodoItem, TodoListPage, UpdateTodoItemPayload } from "../models/todoTypes";

async function ensureSuccess(response: Response): Promise<void> {
  if (response.ok) {
    return;
  }

  const payload = await response.json().catch(() => null as { detail?: string } | null);
  throw new Error(payload?.detail || "The request failed.");
}

async function send<TResponse>(url: string, options: RequestInit = {}): Promise<TResponse> {
  const response = await fetch(url, options);
  await ensureSuccess(response);

  if (response.status === 204) {
    return null as TResponse;
  }

  return response.json() as Promise<TResponse>;
}

export const todoApiClient = {
  getListPage(apiBaseUrl: string, filters: TodoFilters, cursor: string | null = null, pageSize = 10): Promise<TodoListPage> {
    const query = new URLSearchParams();

    if (filters.search) {
      query.set("search", filters.search);
    }

    for (const status of filters.statuses) {
      query.append("statuses", status.toString());
    }

    if (filters.priority) {
      query.set("priority", filters.priority.toString());
    }

    if (filters.includeArchived) {
      query.set("includeArchived", "true");
    }

    query.set("pageSize", pageSize.toString());

    if (cursor) {
      query.set("cursor", cursor);
    }

    return send<TodoListPage>(`${apiBaseUrl}?${query.toString()}`);
  },

  createItem(apiBaseUrl: string, payload: CreateTodoItemPayload): Promise<TodoItem> {
    return send<TodoItem>(apiBaseUrl, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload)
    });
  },

  updateItem(apiBaseUrl: string, id: string, payload: UpdateTodoItemPayload): Promise<TodoItem> {
    return send<TodoItem>(`${apiBaseUrl}/${id}`, {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload)
    });
  },

  toggleCompletion(apiBaseUrl: string, id: string): Promise<TodoItem> {
    return send<TodoItem>(`${apiBaseUrl}/${id}/toggle-complete`, { method: "PATCH" });
  },

  archiveItem(apiBaseUrl: string, id: string): Promise<TodoItem> {
    return send<TodoItem>(`${apiBaseUrl}/${id}/archive`, { method: "PATCH" });
  }
};
