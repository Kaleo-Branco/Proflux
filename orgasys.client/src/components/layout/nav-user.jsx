"use client"

import {
    LogOut,
    BellRing,
    CircleUser,
    Building2,
    EllipsisVertical
} from 'lucide-react';
import {
    Avatar,
    AvatarFallback,
    AvatarImage,
} from "@/components/ui/avatar"
import {
    DropdownMenu,
    DropdownMenuContent,
    DropdownMenuGroup,
    DropdownMenuItem,
    DropdownMenuLabel,
    DropdownMenuSeparator,
    DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu"
import {
    SidebarMenu,
    SidebarMenuButton,
    SidebarMenuItem,
    useSidebar,
} from "@/components/ui/sidebar"
import { useNavigate, Link } from 'react-router-dom';
import Cookies from 'js-cookie';
import authService from '@/service/cadastro/authService';
import userService from '@/service/infra/userService';
import { useToast } from '@/context/ToastContext';
import authorizeService from "@/utils/authorizeService";

export function NavUser({ user }) {
    const { name = '', email = '', avatar = null, apelido = '' } = user || {};
    const { isMobile } = useSidebar();
    const navigate = useNavigate();
    const { showToast } = useToast();

    const handleLogout = async () => {
        const refreshToken = Cookies.get('refreshToken');
        try {
            if (refreshToken) {
                await authService.logout(refreshToken)
                    .then(() => {
                        Cookies.remove('token');
                        Cookies.remove('refreshToken');
                        userService.clear();
                        navigate('/');
                    })
                    .catch(error => {
                        if (error.response && error.response.data && error.response.data.message) {
                            showToast('error', error.response.data.message);
                        } else {
                            showToast('error', 'Erro ao sair do sistema.');
                        }
                        showToast('error', 'Erro ao sair do sistema.');
                    });
            }
        } catch (e) {
            showToast('error', 'Erro ao sair do sistema.');
        }
    };

    const isPermiteEmpresaMenu =
        authorizeService.hasPermission("SIS.EMPRESA_R") &&
        authorizeService.hasPermission("SIS.GRUPO_R") &&
        authorizeService.hasPermission("SIS.EMPRESA_CONFIG");

    return (
        <SidebarMenu>
            <SidebarMenuItem>
                <DropdownMenu>
                    <DropdownMenuTrigger asChild>
                        <SidebarMenuButton
                            size="lg"
                            className="data-[state=open]:bg-sidebar-accent data-[state=open]:text-sidebar-accent-foreground"
                        >
                            {/*<Avatar className="h-8 w-8 rounded-lg grayscale">*/}
                            {/*    <AvatarImage src={avatar} alt={name} />*/}
                            {/*    <AvatarFallback className="rounded-lg">CN</AvatarFallback>*/}
                            {/*</Avatar>*/}
                            <div className="grid flex-1 text-left text-sm leading-tight">
                                <span className="truncate font-medium">{apelido}</span>
                                <span className="text-white truncate text-xs">
                                    {email}
                                </span>
                            </div>
                            <EllipsisVertical className="ml-auto size-4" />
                        </SidebarMenuButton>
                    </DropdownMenuTrigger>
                    <DropdownMenuContent
                        className="w-(--radix-dropdown-menu-trigger-width) min-w-56 rounded-lg"
                        side={isMobile ? "bottom" : "right"}
                        align="end"
                        sideOffset={4}
                    >
                        <DropdownMenuLabel className="p-0 font-normal">
                            <div className="flex items-center gap-2 px-1 py-1.5 text-left text-sm">
                                {/*<Avatar className="h-8 w-8 rounded-lg">*/}
                                {/*    <AvatarImage src={avatar} alt={name} />*/}
                                {/*    <AvatarFallback className="rounded-lg">CN</AvatarFallback>*/}
                                {/*</Avatar>*/}
                                <div className="grid flex-1 text-left text-sm leading-tight">
                                    <span className="truncate font-medium">{name}</span>
                                    <span className="text-muted-foreground truncate text-xs">
                                        {email}
                                    </span>
                                </div>
                            </div>
                        </DropdownMenuLabel>
                        <DropdownMenuSeparator />
                        <DropdownMenuGroup>
                            <Link to="/conta">
                                <DropdownMenuItem>
                                    <CircleUser />
                                    Minha Conta
                                </DropdownMenuItem>
                            </Link>
                            {isPermiteEmpresaMenu && (
                                <Link to="/empresa">
                                    <DropdownMenuItem>
                                        <Building2 />
                                        Dados da Empresa
                                    </DropdownMenuItem>
                                </Link>
                            )}
                            {/*<DropdownMenuItem>*/}
                            {/*    <BellRing />*/}
                            {/*    Notificações*/}
                            {/*</DropdownMenuItem>*/}
                        </DropdownMenuGroup>
                        <DropdownMenuSeparator />
                        <DropdownMenuItem onClick={handleLogout}>
                            <LogOut />
                            Sair
                        </DropdownMenuItem>
                    </DropdownMenuContent>
                </DropdownMenu>
            </SidebarMenuItem>
        </SidebarMenu>
    )
}
