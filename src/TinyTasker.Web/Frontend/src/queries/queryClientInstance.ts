import { QueryClient } from "@tanstack/vue-query";

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      staleTime: 30_000,
      gcTime: 300_000,
      refetchOnWindowFocus: false
    }
  }
});

export function getQueryClient(): QueryClient {
  return queryClient;
}
