import { defineStore } from "pinia";
import type { TodoFilters, TodoItem, TodoListPage, TodoSummary, UpdateTodoItemPayload } from "../models/todoTypes";
import { TodoPriority, TodoStatus, type TodoPriorityValue } from "../models/todoEnums";
import { todoApiClient } from "../services/todoApiClient";

function createEmptyPage(): TodoListPage {
  return {
    items: [],
    summary: {
      total: 0,
      backlog: 0,
      inProgress: 0,
      completed: 0,
      overdue: 0
    },
    nextCursor: null
  };
}

function buildSummary(items: TodoItem[]): TodoSummary {
  return {
    total: items.length,
    backlog: items.filter((item) => item.status === TodoStatus.Backlog).length,
    inProgress: items.filter((item) => item.status === TodoStatus.InProgress).length,
    completed: items.filter((item) => item.status === TodoStatus.Completed).length,
    overdue: items.filter((item) => item.isOverdue).length
  };
}

function createDefaultFilters(): TodoFilters {
  return {
    search: "",
    statuses: [],
    priority: null,
    includeArchived: false
  };
}

interface TodoDashboardState {
  apiBaseUrl: string;
  initialized: boolean;
  loading: boolean;
  loadingMore: boolean;
  saving: boolean;
  error: string;
  listPage: TodoListPage;
  filters: TodoFilters;
  pendingFetch: Promise<void> | null;
  pageSize: number;
}

export const useTodoDashboardStore = defineStore("todoDashboard", {
  state: (): TodoDashboardState => ({
    apiBaseUrl: "",
    initialized: false,
    loading: false,
    loadingMore: false,
    saving: false,
    error: "",
    listPage: createEmptyPage(),
    filters: createDefaultFilters(),
    pendingFetch: null,
    pageSize: 10
  }),

  getters: {
    liveTaskCount: (state): number => state.listPage.summary.backlog + state.listPage.summary.inProgress,
    hasMoreItems: (state): boolean => Boolean(state.listPage.nextCursor)
  },

  actions: {
    configureApi(apiBaseUrl: string): void {
      if (!apiBaseUrl) {
        throw new Error("Missing required apiUrl custom element property.");
      }

      if (this.apiBaseUrl && this.apiBaseUrl !== apiBaseUrl) {
        this.initialized = false;
        this.listPage = createEmptyPage();
      }

      this.apiBaseUrl = apiBaseUrl;
    },

    getRequiredApiBaseUrl(): string {
      if (!this.apiBaseUrl) {
        throw new Error("The todo dashboard store was used before apiUrl was configured.");
      }

      return this.apiBaseUrl;
    },

    async fetchListPage({ append = false }: { append?: boolean } = {}): Promise<void> {
      if (this.pendingFetch) {
        return this.pendingFetch;
      }

      if (append) {
        this.loadingMore = true;
      } else {
        this.loading = true;
      }

      this.error = "";

      this.pendingFetch = todoApiClient
        .getListPage(this.getRequiredApiBaseUrl(), this.filters, append ? this.listPage.nextCursor : null, this.pageSize)
        .then((page) => {
          const items = append ? [...this.listPage.items, ...page.items] : page.items;

          this.listPage = {
            items,
            summary: buildSummary(items),
            nextCursor: page.nextCursor
          };
          this.initialized = true;
        })
        .catch((error: unknown) => {
          this.error = error instanceof Error ? error.message : "The request failed.";
          throw error;
        })
        .finally(() => {
          this.loading = false;
          this.loadingMore = false;
          this.pendingFetch = null;
        });

      return this.pendingFetch;
    },

    async initialize(options: { includeArchivedByDefault?: boolean } = {}): Promise<void> {
      if (options.includeArchivedByDefault) {
        this.filters.includeArchived = true;
      }

      if (!this.initialized) {
        await this.fetchListPage();
      }
    },

    async createItem(payload: {
      title: string;
      description: string | null;
      dueDate: string | null;
      priority: TodoPriorityValue;
    }): Promise<void> {
      this.saving = true;
      this.error = "";

      try {
        await todoApiClient.createItem(this.getRequiredApiBaseUrl(), payload);
        await this.fetchListPage();
      } catch (error: unknown) {
        this.error = error instanceof Error ? error.message : "The request failed.";
        throw error;
      } finally {
        this.saving = false;
      }
    },

    async updateWorkflow(id: string, payload: UpdateTodoItemPayload): Promise<void> {
      this.error = "";

      try {
        await todoApiClient.updateItem(this.getRequiredApiBaseUrl(), id, payload);
        await this.fetchListPage();
      } catch (error: unknown) {
        this.error = error instanceof Error ? error.message : "The request failed.";
        throw error;
      }
    },

    async toggleCompletion(id: string): Promise<void> {
      this.error = "";

      try {
        await todoApiClient.toggleCompletion(this.getRequiredApiBaseUrl(), id);
        await this.fetchListPage();
      } catch (error: unknown) {
        this.error = error instanceof Error ? error.message : "The request failed.";
        throw error;
      }
    },

    async archiveItem(id: string): Promise<void> {
      this.error = "";

      try {
        await todoApiClient.archiveItem(this.getRequiredApiBaseUrl(), id);
        await this.fetchListPage();
      } catch (error: unknown) {
        this.error = error instanceof Error ? error.message : "The request failed.";
        throw error;
      }
    },

    setFilters(nextFilters: Partial<TodoFilters>): void {
      this.filters = {
        ...this.filters,
        ...nextFilters,
        priority: nextFilters.priority === undefined ? this.filters.priority : nextFilters.priority
      };
    },

    resetPriorityFilter(): void {
      this.filters.priority = null as TodoPriorityValue | null;
    },

    async loadMore(): Promise<void> {
      if (!this.hasMoreItems) {
        return;
      }

      await this.fetchListPage({ append: true });
    }
  }
});
