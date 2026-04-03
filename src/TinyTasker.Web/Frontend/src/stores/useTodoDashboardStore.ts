import { defineStore } from "pinia";
import type { TodoFilters } from "../models/todoTypes";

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
  filters: TodoFilters;
  pageSize: number;
  initialized: boolean;
}

export const useTodoDashboardStore = defineStore("todoDashboard", {
  state: (): TodoDashboardState => ({
    apiBaseUrl: "",
    filters: createDefaultFilters(),
    pageSize: 10,
    initialized: false
  }),

  actions: {
    configureApi(apiBaseUrl: string): void {
      if (!apiBaseUrl) {
        throw new Error("Missing required apiUrl custom element property.");
      }

      this.apiBaseUrl = apiBaseUrl;
    },

    initialize(options: { includeArchivedByDefault?: boolean } = {}): void {
      if (this.initialized) {
        return;
      }

      if (options.includeArchivedByDefault) {
        this.filters.includeArchived = true;
      }

      this.initialized = true;
    },

    setFilters(nextFilters: Partial<TodoFilters>): void {
      this.filters = {
        ...this.filters,
        ...nextFilters,
        priority: nextFilters.priority === undefined ? this.filters.priority : nextFilters.priority
      };
    }
  }
});
