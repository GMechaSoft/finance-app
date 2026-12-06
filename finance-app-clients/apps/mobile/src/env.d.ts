/** Expo inlines `EXPO_PUBLIC_*` variables at build time. */
declare const process: { readonly env: { readonly EXPO_PUBLIC_API_URL?: string } };
