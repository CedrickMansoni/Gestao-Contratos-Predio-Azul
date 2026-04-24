import { NavLink } from 'react-router-dom'
import { useAuthStore } from '../../store/authStore'
import {
    LayoutDashboard, Users, UserCheck, Building2,
    FileText, MessageSquare, MessageCircle, Tag,
    Home, ClipboardList, LogOut,
} from 'lucide-react'

interface NavItem { label: string; to: string; icon: React.ReactNode }

const adminNav: NavItem[] = [
    { label: 'Dashboard', to: '/admin', icon: <LayoutDashboard size={18} /> },
    { label: 'Funcionários', to: '/admin/funcionarios', icon: <Users size={18} /> },
    { label: 'Inquilinos', to: '/admin/inquilinos', icon: <UserCheck size={18} /> },
]

const sindicoNav: NavItem[] = [
    { label: 'Dashboard', to: '/sindico', icon: <LayoutDashboard size={18} /> },
    { label: 'Perfis', to: '/sindico/perfis', icon: <Tag size={18} /> },
    { label: 'Tipos de Imóvel', to: '/sindico/tipos-imovel', icon: <Home size={18} /> },
    { label: 'Imóveis', to: '/sindico/imoveis', icon: <Building2 size={18} /> },
    { label: 'Contratos', to: '/sindico/contratos', icon: <FileText size={18} /> },
    { label: 'SMS', to: '/sindico/sms', icon: <MessageSquare size={18} /> },
    { label: 'Respostas', to: '/sindico/respostas', icon: <MessageCircle size={18} /> },
]

const inquilinoNav: NavItem[] = [
    { label: 'Dashboard', to: '/inquilino', icon: <LayoutDashboard size={18} /> },
    { label: 'Solicitações', to: '/inquilino/solicitacoes', icon: <ClipboardList size={18} /> },
]

export default function Sidebar() {
    const user = useAuthStore((s) => s.user)
    const logout = useAuthStore((s) => s.logout)

    const nav =
        user?.perfil === 'Admin' ? adminNav :
            user?.perfil === 'Sindico' ? sindicoNav :
                inquilinoNav

    const roleLabel =
        user?.perfil === 'Admin' ? 'Administrador' :
            user?.perfil === 'Sindico' ? 'Síndico' : 'Inquilino'

    return (
        <aside className="w-64 shrink-0 bg-blue-900 text-white flex flex-col">
            {/* Logo */}
            <div className="flex items-center gap-3 px-6 py-5 border-b border-blue-800">
                <div className="w-9 h-9 bg-white rounded-lg flex items-center justify-center shrink-0">
                    <Building2 size={20} className="text-blue-800" />
                </div>
                <div className="leading-tight">
                    <p className="font-bold text-sm">Prédio Azul</p>
                    <p className="text-blue-300 text-xs">{roleLabel}</p>
                </div>
            </div>

            {/* Nav */}
            <nav className="flex-1 px-3 py-4 space-y-1 overflow-y-auto">
                {nav.map((item) => (
                    <NavLink
                        key={item.to}
                        to={item.to}
                        end={item.to === '/admin' || item.to === '/sindico' || item.to === '/inquilino'}
                        className={({ isActive }) =>
                            `flex items-center gap-3 px-4 py-2.5 rounded-lg text-sm font-medium transition-colors ${isActive
                                ? 'bg-blue-700 text-white'
                                : 'text-blue-200 hover:bg-blue-800 hover:text-white'
                            }`
                        }
                    >
                        {item.icon}
                        {item.label}
                    </NavLink>
                ))}
            </nav>

            {/* Logout */}
            <div className="px-3 py-4 border-t border-blue-800">
                <button
                    onClick={logout}
                    className="flex items-center gap-3 w-full px-4 py-2.5 rounded-lg text-sm text-blue-200 hover:bg-blue-800 hover:text-white transition-colors"
                >
                    <LogOut size={18} />
                    Sair
                </button>
            </div>
        </aside>
    )
}
