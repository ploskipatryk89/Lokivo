import { RegisterPage } from "./pages/RegisterPage";
import { BrowserRouter, Routes, Route, Navigate } from "react-router";
import { LoginPage } from "./pages/LoginPage";
import { MainLayout } from "./components/layout/MainLayout";
import { DashboardPage } from "./pages/DashboardPage";

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Navigate to="/login" replace />} />
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />

        <Route element={<MainLayout/>}>
                     <Route path="/dashboard" element={<DashboardPage />} />

        </Route>
      </Routes>
    </BrowserRouter>
  );
}