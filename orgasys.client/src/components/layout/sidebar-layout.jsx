import SidebarComponent from '@/components/provider/sidebar-provider';
import { SidebarProvider } from '@/components/ui/sidebar';
import { Outlet } from 'react-router-dom';

function SidebarLayout({ children }) {
    return (
        <SidebarProvider>
            <SidebarComponent />
            <main className="w-full">
                <Outlet />
            </main>
        </SidebarProvider>
    );
};

export default SidebarLayout;