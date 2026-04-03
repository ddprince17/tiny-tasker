<script setup lang="ts">
import { computed, onMounted, onBeforeUnmount, reactive, ref, watch } from "vue";
import { TodoPriority, type TodoPriorityValue, type TodoStatusValue, TodoStatus, todoPriorityOptions, todoStatusDisplayOptions, todoStatusOptions } from "../models/todoEnums";
import type { CreateTodoItemPayload, TodoFilters, TodoItem, UpdateTodoItemPayload } from "../models/todoTypes";
import { useTodoListMutations, useTodoListQuery } from "../queries/useTodoDashboardQuery";
import { useTodoDashboardStore } from "../stores/useTodoDashboardStore";

const props = defineProps({
  apiUrl: {
    type: String,
    required: true
  },
  includeArchivedByDefault: {
    type: Boolean,
    default: false
  }
});

const store = useTodoDashboardStore();
const todoListQuery = useTodoListQuery();
const todoListMutations = useTodoListMutations(computed(() => store.apiBaseUrl));

interface TodoCreatorForm {
  title: string;
  description: string;
  dueDate: string;
  priority: TodoPriorityValue;
}

const filters = reactive<TodoFilters>({
  search: "",
  statuses: [],
  priority: null,
  includeArchived: false
});

const selectedItem = ref<TodoItem | null>(null);
const isCreateModalOpen = ref(false);
const createForm = reactive<TodoCreatorForm>({
  title: "",
  description: "",
  dueDate: "",
  priority: TodoPriority.Medium
});

const statusLabelMap = new Map<TodoStatusValue, string>(todoStatusDisplayOptions.map((option) => [option.value, option.label]));
const priorityLabelMap = new Map<TodoPriorityValue, string>(todoPriorityOptions.map((option) => [option.value, option.label]));

const rows = computed<TodoItem[]>(() => todoListQuery.items.value);
let searchDebounceHandle: number | null = null;
let originalBodyOverflow = "";

function openDetails(item: TodoItem): void {
  selectedItem.value = item;
}

function closeDetails(): void {
  selectedItem.value = null;
}

function openCreateModal(): void {
  isCreateModalOpen.value = true;
}

function closeCreateModal(): void {
  isCreateModalOpen.value = false;
}

function resetCreateForm(): void {
  createForm.title = "";
  createForm.description = "";
  createForm.dueDate = "";
  createForm.priority = TodoPriority.Medium;
}

function toggleStatusFilter(status: TodoStatusValue): void {
  filters.statuses = filters.statuses.includes(status)
    ? filters.statuses.filter((value) => value !== status)
    : [...filters.statuses, status];

  void applyFilters();
}

async function applyFilters(): Promise<void> {
  store.setFilters({
    search: filters.search,
    statuses: filters.statuses,
    priority: filters.priority,
    includeArchived: filters.includeArchived
  });
}

async function applyFiltersFromEnter(): Promise<void> {
  if (searchDebounceHandle !== null) {
    window.clearTimeout(searchDebounceHandle);
    searchDebounceHandle = null;
  }

  await applyFilters();
}

async function moveTo(status: TodoStatusValue, item: TodoItem): Promise<void> {
  const payload: UpdateTodoItemPayload = {
    title: item.title,
    description: item.description,
    dueDate: item.dueDate,
    priority: item.priority,
    status
  };

  await todoListMutations.updateItem(item.id, payload);
}

async function createItem(): Promise<void> {
  const payload: CreateTodoItemPayload = {
    title: createForm.title,
    description: createForm.description || null,
    dueDate: createForm.dueDate || null,
    priority: createForm.priority
  };

  await todoListMutations.createItem(payload);
  resetCreateForm();
  closeCreateModal();
}

function getStatusLabel(status: TodoStatusValue): string {
  return statusLabelMap.get(status) ?? "Unknown";
}

function getPriorityLabel(priority: TodoPriorityValue): string {
  return priorityLabelMap.get(priority) ?? "Unknown";
}

onMounted(async () => {
  store.configureApi(props.apiUrl);
  originalBodyOverflow = document.body.style.overflow;
  filters.includeArchived = props.includeArchivedByDefault;
  store.initialize({ includeArchivedByDefault: props.includeArchivedByDefault });
});

watch(
  () => filters.search,
  () => {
    if (searchDebounceHandle !== null) {
      window.clearTimeout(searchDebounceHandle);
    }

    searchDebounceHandle = window.setTimeout(() => {
      void applyFilters();
      searchDebounceHandle = null;
    }, 250);
  }
);

watch(
  () => filters.priority,
  () => {
    void applyFilters();
  }
);

watch(
  () => filters.includeArchived,
  () => {
    void applyFilters();
  }
);

watch(
  () => Boolean(selectedItem.value) || isCreateModalOpen.value,
  (isModalOpen) => {
    document.body.style.overflow = isModalOpen ? "hidden" : originalBodyOverflow;
  }
);

onBeforeUnmount(() => {
  if (searchDebounceHandle !== null) {
    window.clearTimeout(searchDebounceHandle);
  }

  document.body.style.overflow = originalBodyOverflow;
});
</script>

<template>
  <section class="space-y-6">
    <section class="w-full rounded-[1.8rem] border border-stone-900/10 bg-[#fcf7ef]/92 p-5 shadow-[0_18px_45px_rgba(77,56,38,0.08)] md:p-6">
      <div class="mb-5 flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
        <div>
          <p class="text-[0.68rem] uppercase tracking-[0.35em] text-[#cb6f2f]">Refine</p>
          <h3 class="font-display text-2xl">The board</h3>
        </div>
        <button type="button" class="inline-flex min-h-11 min-w-[9rem] items-center justify-center rounded-full bg-[#1f4f52] px-4 py-2 text-[0.72rem] font-medium uppercase tracking-[0.18em] text-[#f7f0e4] transition hover:-translate-y-0.5 hover:bg-[#173d3f]" @click="openCreateModal">
          Add task
        </button>
      </div>

      <div class="mb-4 grid gap-4 xl:grid-cols-[minmax(0,1.5fr)_260px]">
        <label class="block text-sm font-medium text-stone-700">
          Search
          <input v-model.trim="filters.search" placeholder="Search title or description" class="mt-2 w-full rounded-xl border border-stone-900/10 bg-white px-4 py-3 text-stone-900 outline-none transition focus:border-[#1f4f52]/40" @keydown.enter.prevent="applyFiltersFromEnter" />
        </label>

        <label class="block text-sm font-medium text-stone-700">
          Priority
          <select v-model.number="filters.priority" class="mt-2 w-full rounded-xl border border-stone-900/10 bg-white px-4 py-3 text-stone-900 outline-none transition focus:border-[#1f4f52]/40">
            <option :value="null">Any</option>
            <option v-for="priority in todoPriorityOptions" :key="priority.value" :value="priority.value">{{ priority.label }}</option>
          </select>
        </label>
      </div>

      <div class="mb-4 flex flex-wrap gap-2">
        <button
          v-for="status in todoStatusOptions"
          :key="status.value"
          type="button"
          class="rounded-full border px-3.5 py-2 text-[0.72rem] uppercase tracking-[0.18em] transition"
          :class="filters.statuses.includes(status.value)
            ? 'border-[#1f4f52] bg-[#1f4f52] text-[#f7f0e4]'
            : 'border-stone-900/10 bg-white text-stone-700 hover:border-[#1f4f52]/40'"
          @click="toggleStatusFilter(status.value)">
          {{ status.label }}
        </button>
      </div>

      <label class="mb-4 flex items-center gap-3 text-sm text-stone-700">
        <input v-model="filters.includeArchived" type="checkbox" class="mt-0 size-4 rounded border-stone-400 text-[#1f4f52] focus:ring-[#1f4f52]" />
        Include archived tasks
      </label>

      <p v-if="todoListMutations.errorMessage.value" class="rounded-2xl bg-rose-800 px-4 py-3 text-sm text-rose-50 shadow-lg">{{ todoListMutations.errorMessage.value }}</p>
      <p v-else-if="todoListQuery.errorMessage.value" class="rounded-2xl bg-rose-800 px-4 py-3 text-sm text-rose-50 shadow-lg">{{ todoListQuery.errorMessage.value }}</p>
      <p v-else-if="todoListQuery.isLoading.value" class="text-sm text-stone-600">Loading items...</p>
    </section>

    <section class="w-full overflow-hidden rounded-[1.8rem] border border-stone-900/10 bg-[#fcf7ef]/92 shadow-[0_18px_45px_rgba(77,56,38,0.06)]">
      <div class="overflow-x-auto">
        <div class="grid min-w-[980px] grid-cols-[minmax(220px,1.2fr)_minmax(320px,2fr)_160px_260px] gap-4 border-b border-stone-900/10 px-5 py-4 text-[0.7rem] uppercase tracking-[0.24em] text-stone-500">
        <span>Title</span>
        <span>Description</span>
        <span>Type</span>
        <span>Actions</span>
        </div>

        <div v-if="rows.length === 0" class="px-5 py-8 text-sm text-stone-600">
          No items match the current filters.
        </div>

        <div v-else>
          <article
            v-for="item in rows"
            :key="item.id"
            class="grid min-w-[980px] grid-cols-[minmax(220px,1.2fr)_minmax(320px,2fr)_160px_260px] gap-4 border-b border-stone-900/8 px-5 py-4 text-sm text-stone-700 last:border-b-0"
          >
            <div>
              <h4 class="font-display text-[1.35rem] leading-tight text-stone-900">{{ item.title }}</h4>
              <p v-if="item.dueDate" class="mt-1 text-xs uppercase tracking-[0.18em] text-stone-500">{{ item.dueDate }}</p>
            </div>

            <button
              type="button"
              class="tinytasker-multiline-ellipsis text-left leading-6 text-stone-700 underline-offset-4 hover:text-[#1f4f52] hover:underline"
              @click="openDetails(item)">
              {{ item.description || "No description provided." }}
            </button>

            <div class="flex items-start">
              <span class="inline-flex rounded-full bg-[#1f4f52]/10 px-3 py-1 text-[0.72rem] uppercase tracking-[0.18em] text-[#1f4f52]">
                {{ getStatusLabel(item.status) }}
              </span>
            </div>

            <div class="flex flex-wrap gap-2">
              <button type="button" class="inline-flex min-h-11 min-w-[9rem] items-center justify-center rounded-full bg-[#1f4f52] px-4 py-2 text-[0.68rem] font-medium uppercase tracking-[0.18em] text-[#f7f0e4] transition hover:-translate-y-0.5 hover:bg-[#173d3f]" @click="todoListMutations.toggleCompletion(item.id)">
                {{ item.status === TodoStatus.Completed ? "Reopen" : "Complete" }}
              </button>
              <button v-if="item.status === TodoStatus.Backlog" type="button" class="inline-flex min-h-11 min-w-[9rem] items-center justify-center rounded-full bg-[#cb6f2f] px-4 py-2 text-[0.68rem] font-medium uppercase tracking-[0.18em] text-[#fff8ef] transition hover:-translate-y-0.5 hover:bg-[#b15c22]" @click="moveTo(TodoStatus.InProgress, item)">Start</button>
              <button v-if="item.status === TodoStatus.InProgress" type="button" class="inline-flex min-h-11 min-w-[9rem] items-center justify-center rounded-full bg-[#cb6f2f] px-4 py-2 text-[0.68rem] font-medium uppercase tracking-[0.18em] text-[#fff8ef] transition hover:-translate-y-0.5 hover:bg-[#b15c22]" @click="moveTo(TodoStatus.Backlog, item)">Pause</button>
              <button type="button" class="inline-flex min-h-11 min-w-[9rem] items-center justify-center rounded-full bg-stone-900/8 px-4 py-2 text-[0.68rem] font-medium uppercase tracking-[0.18em] text-stone-700 transition hover:-translate-y-0.5 hover:bg-stone-900/12" @click="todoListMutations.archiveItem(item.id)">Archive</button>
            </div>
          </article>
        </div>
      </div>

      <div v-if="todoListQuery.hasMoreItems.value" class="border-t border-stone-900/10 px-5 py-4">
        <button type="button" class="rounded-full border border-stone-900/10 bg-white px-4 py-2.5 text-sm text-stone-700 transition hover:border-[#1f4f52]/40 hover:text-[#1f4f52] disabled:opacity-60" :disabled="todoListQuery.isLoadingMore.value" @click="todoListQuery.loadMore()">
          {{ todoListQuery.isLoadingMore.value ? "Loading..." : "Load More" }}
        </button>
      </div>
    </section>

    <div v-if="selectedItem" class="fixed inset-0 z-50 flex items-center justify-center bg-stone-950/45 px-4" @click.self="closeDetails">
      <div class="w-full max-w-2xl rounded-[1.8rem] border border-stone-900/10 bg-[#fcf7ef] p-6 shadow-[0_30px_80px_rgba(0,0,0,0.2)]">
        <div class="flex items-start justify-between gap-4">
          <div>
            <p class="text-[0.68rem] uppercase tracking-[0.35em] text-[#cb6f2f]">Details</p>
            <h3 class="mt-2 font-display text-3xl text-stone-900">{{ selectedItem.title }}</h3>
          </div>
          <button type="button" class="rounded-full bg-stone-900/8 px-3 py-2 text-sm text-stone-700 transition hover:bg-stone-900/12" @click="closeDetails">Close</button>
        </div>

        <div class="mt-6 grid gap-4 md:grid-cols-3">
          <div>
            <p class="text-[0.68rem] uppercase tracking-[0.28em] text-stone-500">Status</p>
            <p class="mt-2 text-sm text-stone-900">{{ getStatusLabel(selectedItem.status) }}</p>
          </div>
          <div>
            <p class="text-[0.68rem] uppercase tracking-[0.28em] text-stone-500">Priority</p>
            <p class="mt-2 text-sm text-stone-900">{{ getPriorityLabel(selectedItem.priority) }}</p>
          </div>
          <div>
            <p class="text-[0.68rem] uppercase tracking-[0.28em] text-stone-500">Due date</p>
            <p class="mt-2 text-sm text-stone-900">{{ selectedItem.dueDate || "Not set" }}</p>
          </div>
        </div>

        <div class="mt-6">
          <p class="text-[0.68rem] uppercase tracking-[0.28em] text-stone-500">Description</p>
          <p class="mt-3 whitespace-pre-wrap text-sm leading-7 text-stone-700">{{ selectedItem.description || "No description provided." }}</p>
        </div>
      </div>
    </div>

    <div v-if="isCreateModalOpen" class="fixed inset-0 z-50 flex items-center justify-center bg-stone-950/45 px-4" @click.self="closeCreateModal">
      <form class="w-full max-w-4xl rounded-[1.8rem] border border-stone-900/10 bg-[#fcf7ef] p-6 shadow-[0_30px_80px_rgba(0,0,0,0.2)] md:p-7" @submit.prevent="createItem">
        <div class="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
          <div>
            <p class="text-[0.68rem] uppercase tracking-[0.35em] text-[#cb6f2f]">Capture</p>
            <h3 class="mt-2 font-display text-3xl text-stone-900">New task</h3>
            <p class="mt-2 max-w-2xl text-sm leading-6 text-stone-600">Capture the next piece of work without leaving the board context.</p>
          </div>
          <button type="button" class="rounded-full bg-stone-900/8 px-3 py-2 text-sm text-stone-700 transition hover:bg-stone-900/12" @click="closeCreateModal">Close</button>
        </div>

        <div class="mt-6 space-y-4">
          <label class="block text-sm font-medium text-stone-700">
            Title
            <input v-model.trim="createForm.title" minlength="3" maxlength="100" required class="mt-2 w-full rounded-xl border border-stone-900/10 bg-white px-4 py-3 text-stone-900 outline-none ring-0 transition focus:border-[#1f4f52]/40" />
          </label>

          <label class="block text-sm font-medium text-stone-700">
            Description
            <textarea v-model.trim="createForm.description" rows="3" maxlength="500" class="mt-2 min-h-[120px] w-full rounded-xl border border-stone-900/10 bg-white px-4 py-3 text-stone-900 outline-none transition focus:border-[#1f4f52]/40" />
          </label>

          <label class="block text-sm font-medium text-stone-700">
            Due date
            <input v-model="createForm.dueDate" type="date" class="mt-2 w-full max-w-md rounded-xl border border-stone-900/10 bg-white px-4 py-3 text-stone-900 outline-none transition focus:border-[#1f4f52]/40" />
          </label>

          <label class="block text-sm font-medium text-stone-700">
            Priority
            <select v-model.number="createForm.priority" class="mt-2 w-full max-w-md rounded-xl border border-stone-900/10 bg-white px-4 py-3 text-stone-900 outline-none transition focus:border-[#1f4f52]/40">
              <option v-for="priority in todoPriorityOptions" :key="priority.value" :value="priority.value">{{ priority.label }}</option>
            </select>
          </label>
        </div>

        <div class="mt-6 flex flex-col-reverse gap-3 sm:flex-row sm:justify-end">
          <button type="button" class="inline-flex min-h-11 min-w-[9rem] items-center justify-center rounded-full bg-stone-900/8 px-4 py-2 text-[0.72rem] font-medium uppercase tracking-[0.18em] text-stone-700 transition hover:-translate-y-0.5 hover:bg-stone-900/12" @click="closeCreateModal">
            Cancel
          </button>
          <button type="submit" :disabled="todoListMutations.isSaving.value" class="inline-flex min-h-11 min-w-[9rem] items-center justify-center rounded-full bg-[#1f4f52] px-4 py-2 text-[0.72rem] font-medium uppercase tracking-[0.18em] text-[#f7f0e4] transition hover:-translate-y-0.5 hover:bg-[#173d3f] disabled:cursor-wait disabled:opacity-60">
            {{ todoListMutations.isSaving.value ? "Saving..." : "Save task" }}
          </button>
        </div>
      </form>
    </div>
  </section>
</template>
