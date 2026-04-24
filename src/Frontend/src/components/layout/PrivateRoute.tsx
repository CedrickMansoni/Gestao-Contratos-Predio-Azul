import { Navigate, Outlet } from 'react-router-dom'
import { useAuthStore } from '../../store/authStore'
import type { ReactNode } from 'react'

interface Props {
    children?: ReactNode
    roles?: string[]
}

export default function PrivateRoute({ children, roles }: Props) {
    const user = useAuthStore((s) => s.user)

    if (!user) return <Navigate to="/login" replace />

    if (roles && roles.length > 0 && !roles.includes(user.perfil)) {
        return <Navigate to="/unauthorized" replace />
    }

    return children ? <>{children}</> : <Outlet />
}
