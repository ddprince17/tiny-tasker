import { createApp, h, type App, type Component } from "vue";
import { VueQueryPlugin } from "@tanstack/vue-query";
import { getQueryClient } from "../queries/queryClientInstance";
import { getPinia } from "../stores/piniaInstance";

type ElementPropsFactory<TProps extends Record<string, unknown>> = (element: HTMLElement) => TProps;

interface VueMountableElement extends HTMLElement {
  app: App | null;
  mountPoint: HTMLDivElement | null;
}

export function registerVueCustomElement<TProps extends Record<string, unknown>>(
  tagName: string,
  component: Component,
  getProps: ElementPropsFactory<TProps> = (() => ({}) as TProps)
): void {
  if (customElements.get(tagName)) {
    return;
  }

  customElements.define(
    tagName,
    class extends HTMLElement implements VueMountableElement {
      app: App | null = null;
      mountPoint: HTMLDivElement | null = null;

      connectedCallback(): void {
        if (this.app) {
          return;
        }

        this.mountPoint = document.createElement("div");
        this.appendChild(this.mountPoint);
        this.app = createApp({
          render: () => h(component, getProps(this))
        });
        this.app.use(getPinia());
        this.app.use(VueQueryPlugin, { queryClient: getQueryClient() });
        this.app.mount(this.mountPoint);
      }

      disconnectedCallback(): void {
        this.app?.unmount();
        this.mountPoint?.remove();
        this.app = null;
        this.mountPoint = null;
      }
    }
  );
}
