import { defineStore } from "pinia";

export interface ConfirmOptions {
  title?: string;
  message?: string;
  confirmText?: string;
  cancelText?: string;
  tone?: "default" | "danger";
}

interface State {
  open: boolean;
  title: string;
  message: string;
  confirmText: string;
  cancelText: string;
  tone: "default" | "danger";
}

// Kept out of state: a function is not serializable and Pinia state should stay plain.
let resolver: ((value: boolean) => void) | null = null;

export const useConfirmStore = defineStore("confirm", {
  state: (): State => ({
    open: false,
    title: "",
    message: "",
    confirmText: "OK",
    cancelText: "Cancel",
    tone: "default",
  }),
  actions: {
    /** Open the global confirmation dialog. Resolves true (confirm) or false (cancel/dismiss). */
    ask(opts: ConfirmOptions = {}): Promise<boolean> {
      this.title = opts.title ?? "";
      this.message = opts.message ?? "";
      this.confirmText = opts.confirmText ?? "OK";
      this.cancelText = opts.cancelText ?? "Cancel";
      this.tone = opts.tone ?? "default";
      // Resolve any prior pending ask as cancelled before reopening.
      if (resolver) resolver(false);
      this.open = true;
      return new Promise<boolean>((resolve) => {
        resolver = resolve;
      });
    },
    settle(value: boolean) {
      this.open = false;
      if (resolver) {
        resolver(value);
        resolver = null;
      }
    },
    confirm() {
      this.settle(true);
    },
    cancel() {
      this.settle(false);
    },
  },
});
