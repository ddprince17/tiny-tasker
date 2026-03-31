import { createPinia, type Pinia } from "pinia";

const pinia = createPinia();

export function getPinia(): Pinia {
  return pinia;
}
