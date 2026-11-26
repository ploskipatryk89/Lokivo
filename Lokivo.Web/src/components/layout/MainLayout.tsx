import { Sidebar } from "./Sidebar";
import { useState } from "react";
import { Outlet } from "react-router";
import { Navbar } from "./Navbar";

export function MainLayout(){

    const [isSidebarOpen, setIsSidebarOpen] = useState(false);

    return(
        <div className="min-h-screen bg-slate-50 flex">
      {/* Fixed Sidebar */}
      <Sidebar 
      isOpen={isSidebarOpen}
      onClose={() => setIsSidebarOpen(false)}/>
      

      {/* Main Content Wrapper */}
      <div className="flex-1 min-w-0 ml-0 md:ml-64 flex flex-col min-h-screen w-full">
        <Navbar/>

        {/* Dynamic Outlet Area */}
        <main className="flex-1 p-8 max-w-7xl w-full mx-auto">
          <Outlet />
        </main>
      </div>
    </div>
    )
}