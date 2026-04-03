<script setup lang="ts">
import { computed, onMounted } from "vue";
import { useTodoListQuery } from "../queries/useTodoDashboardQuery";
import { useTodoDashboardStore } from "../stores/useTodoDashboardStore";

const props = defineProps<{
  apiUrl: string;
}>();

const store = useTodoDashboardStore();
const todoListQuery = useTodoListQuery();

const activeTaskCountLabel = computed(() => {
  const activeCount = Math.max(0, todoListQuery.liveTaskCount.value - todoListQuery.summary.value.overdue);
  return `${activeCount}${todoListQuery.hasMoreItems.value ? "+" : ""}`;
});
const completedCountLabel = computed(() => `${todoListQuery.summary.value.completed}${todoListQuery.hasMoreItems.value ? "+" : ""}`);
const overdueCountLabel = computed(() => `${todoListQuery.summary.value.overdue}${todoListQuery.hasMoreItems.value ? "+" : ""}`);

onMounted(() => {
  store.configureApi(props.apiUrl);
  store.initialize();
});
</script>

<template>
  <section class="grid gap-5 rounded-[1.8rem] border border-stone-900/10 bg-white/78 p-5 shadow-[0_22px_55px_rgba(66,45,27,0.1)] md:grid-cols-[1.2fr_0.8fr] md:p-6">
    <div class="space-y-4">
      <h2 class="font-display text-2xl leading-tight md:text-4xl">Operational View</h2>
      <p class="max-w-2xl text-sm leading-6 text-stone-700 md:text-base md:leading-7">
        Overview for planning, tracking, and closing work.
      </p>
    </div>

    <div class="grid gap-3 sm:grid-cols-3">
      <article class="rounded-[1.35rem] border border-stone-900/8 bg-[#fffaf4] p-4">
        <span class="text-[0.68rem] uppercase tracking-[0.28em] text-stone-500">Active</span>
        <strong class="mt-2 block font-display text-3xl text-[#1f4f52]">{{ activeTaskCountLabel }}</strong>
      </article>
      <article class="rounded-[1.35rem] border border-stone-900/8 bg-[#fffaf4] p-4">
        <span class="text-[0.68rem] uppercase tracking-[0.28em] text-stone-500">Completed</span>
        <strong class="mt-2 block font-display text-3xl text-stone-900">{{ completedCountLabel }}</strong>
      </article>
      <article class="rounded-[1.35rem] border border-stone-900/8 bg-[#fffaf4] p-4">
        <span class="text-[0.68rem] uppercase tracking-[0.28em] text-stone-500">Overdue</span>
        <strong class="mt-2 block font-display text-3xl text-[#8d3d22]">{{ overdueCountLabel }}</strong>
      </article>
    </div>
  </section>
</template>
