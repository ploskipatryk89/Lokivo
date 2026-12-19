import { get } from "./apiService";

export async function getUiTexts(): Promise<Record<string, string>> {
  return get<Record<string, string>>("/api/ui-texts");
}