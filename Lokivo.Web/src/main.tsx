import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { AuthProvider } from "./context/AuthContext.tsx";
import "./index.css";
import App from "./App.tsx";
import { UiTextProvider } from "./context/UiTextContext.tsx";

createRoot(document.getElementById("root")!).render(
    <StrictMode>
        <AuthProvider>
            <UiTextProvider>
                    <App />
            </UiTextProvider>
        
        </AuthProvider>
    </StrictMode>
);