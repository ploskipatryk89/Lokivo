import { createContext, useContext, useEffect, useState } from "react";
import type { ReactNode } from "react";
import { getUiTexts } from "../api/uiTextService";

const UiTextContext = createContext<Record<string, string>>({});

export function UiTextProvider({ children }: { children: ReactNode }) {
  const [texts, setTexts] = useState<Record<string, string>>({});

  useEffect(() => {
    getUiTexts().then(setTexts).catch(console.error);
  }, []);

  return (
    <UiTextContext.Provider value={texts}>
      {children}
    </UiTextContext.Provider>
  );
}

export function useUiTexts() {
  return useContext(UiTextContext);
}