<script setup lang="ts">
import { reactive } from "vue";
import { TodoPriority, type TodoPriorityValue, todoPriorityOptions } from "../models/todoEnums";
import type { CreateTodoItemPayload } from "../models/todoTypes";
import { useTodoListMutations } from "../queries/useTodoDashboardQuery";
import { useTodoDashboardStore } from "../stores/useTodoDashboardStore";

const props = defineProps<{
  apiUrl: string;
}>();

const store = useTodoDashboardStore();
store.configureApi(props.apiUrl);
const todoListMutations = useTodoListMutations(() => store.apiBaseUrl);

interface TodoCreatorForm {
  title: string;
  description: string;
  dueDate: string;
  priority: TodoPriorityValue;
}

const form = reactive<TodoCreatorForm>({
  title: "",
  description: "",
  dueDate: "",
  priority: TodoPriority.Medium
});

async function createItem(): Promise<void> {
  const payload: CreateTodoItemPayload = {
    title: form.title,
    description: form.description || null,
    dueDate: form.dueDate || null,
    priority: form.priority
  };

  await todoListMutations.createItem(payload);

  form.title = "";
  form.description = "";
  form.dueDate = "";
  form.priority = TodoPriority.Medium;
}
</script>

<template>
  <form class="w-full rounded-[1.8rem] border border-stone-900/10 bg-[#fcf7ef]/92 p-5 shadow-[0_18px_45px_rgba(77,56,38,0.08)] md:p-6" @submit.prevent="createItem">
    <div class="mb-5 flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
      <div>
        <p class="text-[0.68rem] uppercase tracking-[0.35em] text-[#cb6f2f]">Capture</p>
        <h3 class="font-display text-2xl">New task</h3>
        <p class="mt-2 max-w-2xl text-sm leading-6 text-stone-600">Capture the next piece of work without breaking the flow of the board.</p>
      </div>
      <button type="submit" :disabled="todoListMutations.isSaving.value" class="rounded-full bg-[#1f4f52] px-4 py-2.5 text-sm font-medium text-[#f7f0e4] transition hover:-translate-y-0.5 hover:bg-[#173d3f] disabled:cursor-wait disabled:opacity-60">
        {{ todoListMutations.isSaving.value ? "Saving..." : "Add Task" }}
      </button>
    </div>

    <div class="grid gap-4 lg:grid-cols-[minmax(0,1.15fr)_minmax(0,1.85fr)_220px_220px]">
      <label class="block text-sm font-medium text-stone-700">
        Title
        <input v-model.trim="form.title" minlength="3" maxlength="100" required class="mt-2 w-full rounded-xl border border-stone-900/10 bg-white px-4 py-3 text-stone-900 outline-none ring-0 transition focus:border-[#1f4f52]/40" />
      </label>

      <label class="block text-sm font-medium text-stone-700">
        Description
        <textarea v-model.trim="form.description" rows="1" maxlength="500" class="mt-2 min-h-[52px] w-full rounded-xl border border-stone-900/10 bg-white px-4 py-3 text-stone-900 outline-none transition focus:border-[#1f4f52]/40" />
      </label>

      <label class="block text-sm font-medium text-stone-700">
        Due date
        <input v-model="form.dueDate" type="date" class="mt-2 w-full rounded-xl border border-stone-900/10 bg-white px-4 py-3 text-stone-900 outline-none transition focus:border-[#1f4f52]/40" />
      </label>

      <label class="block text-sm font-medium text-stone-700">
        Priority
        <select v-model.number="form.priority" class="mt-2 w-full rounded-xl border border-stone-900/10 bg-white px-4 py-3 text-stone-900 outline-none transition focus:border-[#1f4f52]/40">
          <option v-for="priority in todoPriorityOptions" :key="priority.value" :value="priority.value">{{ priority.label }}</option>
        </select>
      </label>
    </div>
  </form>
</template>
