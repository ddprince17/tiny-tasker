import { computed, toValue, type MaybeRefOrGetter } from "vue";
import { useInfiniteQuery, useMutation, useQueryClient } from "@tanstack/vue-query";
import { storeToRefs } from "pinia";
import { TodoStatus } from "../models/todoEnums";
import type { CreateTodoItemPayload, TodoFilters, TodoItem, TodoSummary, UpdateTodoItemPayload } from "../models/todoTypes";
import { todoApiClient } from "../services/todoApiClient";
import { useTodoDashboardStore } from "../stores/useTodoDashboardStore";

function buildSummary(items: TodoItem[]): TodoSummary {
  return {
    total: items.length,
    backlog: items.filter((item) => item.status === TodoStatus.Backlog).length,
    inProgress: items.filter((item) => item.status === TodoStatus.InProgress).length,
    completed: items.filter((item) => item.status === TodoStatus.Completed).length,
    overdue: items.filter((item) => item.isOverdue).length
  };
}

function createTodoListQueryKey(apiBaseUrl: string, filters: TodoFilters, pageSize: number): readonly unknown[] {
  return [
    "todo-items",
    apiBaseUrl,
    filters.search,
    [...filters.statuses].sort((left, right) => left - right).join(","),
    filters.priority ?? "any",
    filters.includeArchived,
    pageSize
  ] as const;
}

export function useTodoListQuery() {
  const store = useTodoDashboardStore();
  const { apiBaseUrl, filters, pageSize } = storeToRefs(store);

  const queryKey = computed(() => createTodoListQueryKey(apiBaseUrl.value, filters.value, pageSize.value));

  const query = useInfiniteQuery({
    queryKey,
    enabled: computed(() => Boolean(apiBaseUrl.value)),
    initialPageParam: null as string | null,
    queryFn: ({ pageParam }) => todoApiClient.getListPage(apiBaseUrl.value, filters.value, pageParam, pageSize.value),
    getNextPageParam: (lastPage) => lastPage.nextCursor ?? undefined
  });

  const items = computed(() => query.data.value?.pages.flatMap((page) => page.items) ?? []);
  const summary = computed(() => buildSummary(items.value));
  const hasMoreItems = computed(() => Boolean(query.hasNextPage.value));
  const liveTaskCount = computed(() => summary.value.backlog + summary.value.inProgress);
  const errorMessage = computed(() => query.error.value instanceof Error ? query.error.value.message : "");

  return {
    queryKey,
    items,
    summary,
    liveTaskCount,
    hasMoreItems,
    isLoading: computed(() => query.isPending.value),
    isLoadingMore: computed(() => query.isFetchingNextPage.value),
    errorMessage,
    loadMore: async (): Promise<void> => {
      if (!query.hasNextPage.value) {
        return;
      }

      await query.fetchNextPage();
    }
  };
}

export function useTodoListMutations(apiBaseUrl: MaybeRefOrGetter<string>) {
  const queryClient = useQueryClient();

  async function invalidateTodoQueries(): Promise<void> {
    const resolvedApiBaseUrl = toValue(apiBaseUrl);
    await queryClient.invalidateQueries({ queryKey: ["todo-items", resolvedApiBaseUrl] });
  }

  const createItemMutation = useMutation({
    mutationFn: (payload: CreateTodoItemPayload) => todoApiClient.createItem(toValue(apiBaseUrl), payload),
    onSuccess: invalidateTodoQueries
  });

  const updateItemMutation = useMutation({
    mutationFn: ({ id, payload }: { id: string; payload: UpdateTodoItemPayload }) =>
      todoApiClient.updateItem(toValue(apiBaseUrl), id, payload),
    onSuccess: invalidateTodoQueries
  });

  const toggleCompletionMutation = useMutation({
    mutationFn: (id: string) => todoApiClient.toggleCompletion(toValue(apiBaseUrl), id),
    onSuccess: invalidateTodoQueries
  });

  const archiveItemMutation = useMutation({
    mutationFn: (id: string) => todoApiClient.archiveItem(toValue(apiBaseUrl), id),
    onSuccess: invalidateTodoQueries
  });

  return {
    createItem: async (payload: CreateTodoItemPayload): Promise<void> => {
      await createItemMutation.mutateAsync(payload);
    },
    updateItem: async (id: string, payload: UpdateTodoItemPayload): Promise<void> => {
      await updateItemMutation.mutateAsync({ id, payload });
    },
    toggleCompletion: async (id: string): Promise<void> => {
      await toggleCompletionMutation.mutateAsync(id);
    },
    archiveItem: async (id: string): Promise<void> => {
      await archiveItemMutation.mutateAsync(id);
    },
    isSaving: computed(
      () =>
        createItemMutation.isPending.value
        || updateItemMutation.isPending.value
        || toggleCompletionMutation.isPending.value
        || archiveItemMutation.isPending.value),
    errorMessage: computed(() => {
      const mutationError = createItemMutation.error.value
        ?? updateItemMutation.error.value
        ?? toggleCompletionMutation.error.value
        ?? archiveItemMutation.error.value;

      return mutationError instanceof Error ? mutationError.message : "";
    })
  };
}
