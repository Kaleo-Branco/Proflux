//import { Avatar, AvatarFallback } from '@/components/ui/avatar';
import React from 'react';
import { useState, useEffect, createElement } from 'react';
import { NavUser } from "@/components/layout/nav-user";
import userService from '@/service/infra/userService';
import {
	Sidebar,
	SidebarHeader,
	SidebarContent,
	SidebarMenu,
	SidebarMenuItem,
	SidebarMenuButton,
	SidebarMenuSub,
	SidebarMenuSubButton,
	SidebarMenuSubItem,
	SidebarMenuBadge,
	SidebarFooter,
} from '@/components/ui/sidebar';
import { Collapsible, CollapsibleTrigger, CollapsibleContent } from '@/components/ui/collapsible';
import {
	PlusCircle,
	LayoutDashboard,
	Repeat,
	BarChart2,
	Folder,
	Users,
	BookOpen,
	FileText,
	Settings,
	HelpCircle,
	Search,
	MoreHorizontal,
	ChevronDown,
	Blocks,
	ShieldUser,
} from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import menuService from '@/service/menu/menuService';
import authorizeService from "@/utils/authorizeService";

export default function SidebarComponent() {
	const navigate = useNavigate();
	const [menuItems, setMenuItems] = useState([]);
	const isUsuarioGerente = authorizeService.isUsuarioGerente();

	const iconesMap = {
		PlusCircle,
		LayoutDashboard,
		Repeat,
		BarChart2,
		Folder,
		Users,
		BookOpen,
		FileText,
		Settings,
		HelpCircle,
		Search,
		MoreHorizontal,
		ChevronDown,
		Blocks,
	};

	useEffect(() => {
		menuService.getMenuConfig()
			.then(response => {
				setMenuItems(response);
			});
	}, []);

	const user = userService.getUserForNav();

	return (
		<Sidebar className="bg-[#3b5d50] text-white w-64 min-h-screen flex flex-col">
			<SidebarHeader className="flex items-left h-16 px-6 pt-4 font-bold text-lg tracking-tight border-b border-white/10">
				<span className="flex items-center gap-2">
					<span className="text-4xl">🧩</span>
					PROFLUX
				</span>
			</SidebarHeader>
			<SidebarContent className="flex-1 px-2 py-4">
				<SidebarMenu>
					<Collapsible className="group/collapsible">
						<SidebarMenuItem>
							<CollapsibleTrigger asChild>
								<SidebarMenuButton className="cursor-pointer">
									<LayoutDashboard className="mr-2 h-5 w-5" />
									Dashboard
									<SidebarMenuBadge>
										<ChevronDown className="mr-2 h-5 w-5" />
									</SidebarMenuBadge>
								</SidebarMenuButton>
							</CollapsibleTrigger>
							<CollapsibleContent>
								<SidebarMenuSub>
									<SidebarMenuSubItem>
										<SidebarMenuSubButton className="cursor-pointer" onClick={() => navigate('/home')}>
											<LayoutDashboard className="mr-2 h-5 w-5" />
											Meu Dashboard
										</SidebarMenuSubButton>
									</SidebarMenuSubItem>
									{isUsuarioGerente && (
										<SidebarMenuSubItem>
											<SidebarMenuSubButton className="cursor-pointer" onClick={() => navigate('/gerencia')}>
												<ShieldUser className="mr-2 h-5 w-5" />
												Gerencia
											</SidebarMenuSubButton>
										</SidebarMenuSubItem>
									)}
								</SidebarMenuSub>
							</CollapsibleContent>
						</SidebarMenuItem>
					</Collapsible>
				</SidebarMenu>
				<div className="mt-6 mb-2 px-4 text-xs font-semibold text-white/60 uppercase tracking-wider">
					Sistema
				</div>
				<SidebarMenu>
					<Collapsible className="group/collapsible">
						{menuItems.map((menuItem) => (
							<SidebarMenuItem key={`${menuItem.id}-${menuItem.codigo}`}>
								<CollapsibleTrigger asChild>
									<SidebarMenuButton className="cursor-pointer">
										{iconesMap[menuItem.icone] && createElement(iconesMap[menuItem.icone], { className: "mr-2 h-5 w-5" })}
										{menuItem.descricao}
										<SidebarMenuBadge>
											<ChevronDown className="mr-2 h-5 w-5" />
										</SidebarMenuBadge>
									</SidebarMenuButton>
								</CollapsibleTrigger>
								<CollapsibleContent>
									{menuItem.filhosPermissao && menuItem.filhosPermissao.length > 0 && (
										<SidebarMenuSub>
											{menuItem.filhosPermissao.map((subMenuItem) => (
												<SidebarMenuSubItem key={subMenuItem.id}>
													<SidebarMenuSubButton className="cursor-pointer" onClick={() => navigate(subMenuItem.viewUrl)}>
														{iconesMap[subMenuItem.icone] && createElement(iconesMap[subMenuItem.icone], { className: "mr-2 h-5 w-5" })}
														{subMenuItem.descricao}
													</SidebarMenuSubButton>
												</SidebarMenuSubItem>
											))}
										</SidebarMenuSub>
									)}
								</CollapsibleContent>
							</SidebarMenuItem>
						))}
                    </Collapsible>
				</SidebarMenu>
			</SidebarContent>
			<SidebarFooter>
				<NavUser user={user} />
			</SidebarFooter>
		</Sidebar>
	);
}