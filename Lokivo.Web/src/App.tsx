import { RegisterPage } from "./pages/RegisterPage";
import { BrowserRouter, Routes, Route, Navigate } from "react-router";
import { LoginPage } from "./pages/LoginPage";
import { MainLayout } from "./components/layout/MainLayout";
import { DashboardPage } from "./pages/DashboardPage";
import { useAuth } from "./context/AuthContext";

export default function App() {
    const { user, loading } = useAuth();

    if (loading) {
        return <div>Ładowanie aplikacji...</div>;
    }

    return (
        <BrowserRouter>
            <Routes>
                <Route
                    path="/"
                    element={
                        <Navigate
                            to={user ? "/dashboard" : "/login"}
                            replace
                        />
                    }
                />

                <Route
                    path="/login"
                    element={
                        user
                            ? <Navigate to="/dashboard" replace />
                            : <LoginPage />
                    }
                />

                <Route
                    path="/register"
                    element={
                        user
                            ? <Navigate to="/dashboard" replace />
                            : <RegisterPage />
                    }
                />

                <Route
                    element={
                        user
                            ? <MainLayout />
                            : <Navigate to="/login" replace />
                    }
                >
                    <Route
                        path="/dashboard"
                        element={<DashboardPage />}
                    />
                </Route>
            </Routes>
        </BrowserRouter>
    );
}