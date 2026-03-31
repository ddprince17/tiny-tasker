import TodoBoardWidget from "../widgets/TodoBoardWidget.vue";
import TodoCreatorWidget from "../widgets/TodoCreatorWidget.vue";
import TodoOverviewWidget from "../widgets/TodoOverviewWidget.vue";
import { registerVueCustomElement } from "./registerVueCustomElement";

export function registerTodoDashboardElements(): void {
  registerVueCustomElement("tinytasker-overview", TodoOverviewWidget, (element) => ({
    apiUrl: element.getAttribute("api-url") ?? ""
  }));
  registerVueCustomElement("tinytasker-creator", TodoCreatorWidget, (element) => ({
    apiUrl: element.getAttribute("api-url") ?? ""
  }));
  registerVueCustomElement("tinytasker-board", TodoBoardWidget, (element) => ({
    apiUrl: element.getAttribute("api-url") ?? "",
    includeArchivedByDefault: element.getAttribute("include-archived") === "true"
  }));
}
