import { useAuthStore } from '../../store/authStore'
import { User } from 'lucide-react'

export default function Navbar() {
    const user = useAuthStore((s) => s.user)

    return (
        <header className="h-14 bg-white border-b border-gray-200 flex items-center justify-between px-6 shrink-0">
            <h1 className="text-gray-700 font-medium text-sm">Gestão de Contratos</h1>
            <div className="flex items-center gap-2 text-sm text-gray-600">
                <div className="w-8 h-8 rounded-full bg-blue-100 flex items-center justify-center">
                    <User size={16} className="text-blue-700" />
                </div>
                <span className="font-medium">{user?.nome}</span>
            </div>
        </header>
    )
}
