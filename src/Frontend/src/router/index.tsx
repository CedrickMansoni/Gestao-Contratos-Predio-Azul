import { createBrowserRouter, Navigate } from 'react-router-dom'
import { useAuthStore } from '../store/authStore'
import PrivateRoute from '../components/layout/PrivateRoute'
import AppLayout from '../components/layout/AppLayout'

import Login from '../pages/Login'
import Unauthorized from '../pages/Unauthorized'

import AdminDashboard from '../pages/admin/Dashboard'
import Funcionarios from '../pages/admin/Funcionarios'
import Inquilinos from '../pages/admin/Inquilinos'

import SindicoDashboard from '../pages/sindico/Dashboard'
import Perfis from '../pages/sindico/Perfis'
import TiposImovel from '../pages/sindico/TiposImovel'
import Imoveis from '../pages/sindico/Imoveis'
import Contratos from '../pages/sindico/Contratos'
import SmsPage from '../pages/sindico/Sms'
import Respostas from '../pages/sindico/Respostas'

import InquilinoDashboard from '../pages/inquilino/Dashboard'
import Solicitacoes from '../pages/inquilino/Solicitacoes'

function RoleRedirect() {
    const user = useAuthStore((s) => s.user)
    if (!user) return <Navigate to="/login" replace />
    if (user.perfil === 'Admin') return <Navigate to="/admin" replace />
    if (user.perfil === 'Sindico') return <Navigate to="/sindico" replace />
    if (user.perfil === 'Inquilino') return <Navigate to="/inquilino" replace />
    return <Navigate to="/login" replace />
}

export const router = createBrowserRouter([
    { path: '/login', element: <Login /> },
    { path: '/unauthorized', element: <Unauthorized /> },
    {
        path: '/',
        element: (
            <PrivateRoute>
                <AppLayout />
            </PrivateRoute>
        ),
        children: [
            { index: true, element: <RoleRedirect /> },

            // Admin
            { path: 'admin', element: <PrivateRoute roles={['Admin']}><AdminDashboard /></PrivateRoute> },
            { path: 'admin/funcionarios', element: <PrivateRoute roles={['Admin']}><Funcionarios /></PrivateRoute> },
            { path: 'admin/inquilinos', element: <PrivateRoute roles={['Admin']}><Inquilinos /></PrivateRoute> },

            // Sindico
            { path: 'sindico', element: <PrivateRoute roles={['Sindico']}><SindicoDashboard /></PrivateRoute> },
            { path: 'sindico/perfis', element: <PrivateRoute roles={['Sindico']}><Perfis /></PrivateRoute> },
            { path: 'sindico/tipos-imovel', element: <PrivateRoute roles={['Sindico']}><TiposImovel /></PrivateRoute> },
            { path: 'sindico/imoveis', element: <PrivateRoute roles={['Sindico']}><Imoveis /></PrivateRoute> },
            { path: 'sindico/contratos', element: <PrivateRoute roles={['Sindico']}><Contratos /></PrivateRoute> },
            { path: 'sindico/sms', element: <PrivateRoute roles={['Sindico']}><SmsPage /></PrivateRoute> },
            { path: 'sindico/respostas', element: <PrivateRoute roles={['Sindico']}><Respostas /></PrivateRoute> },

            // Inquilino
            { path: 'inquilino', element: <PrivateRoute roles={['Inquilino']}><InquilinoDashboard /></PrivateRoute> },
            { path: 'inquilino/solicitacoes', element: <PrivateRoute roles={['Inquilino']}><Solicitacoes /></PrivateRoute> },
        ],
    },
    { path: '*', element: <Navigate to="/" replace /> },
])
