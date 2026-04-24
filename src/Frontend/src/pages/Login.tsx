import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { toast } from 'react-toastify'
import { Building2, Phone, Lock, LogIn } from 'lucide-react'
import { login } from '../api/auth'
import { useAuthStore } from '../store/authStore'

const schema = z.object({
    telefone: z.string().min(9, 'Telefone deve ter pelo menos 9 dígitos'),
    senha: z.string().min(4, 'Senha deve ter pelo menos 4 caracteres'),
})
type FormData = z.infer<typeof schema>

export default function Login() {
    const navigate = useNavigate()
    const setUser = useAuthStore((s) => s.setUser)
    const [loading, setLoading] = useState(false)

    const { register, handleSubmit, formState: { errors } } = useForm<FormData>({
        resolver: zodResolver(schema),
    })

    const onSubmit = async (data: FormData) => {
        setLoading(true)
        try {
            const res = await login(data)
            const user = res.data.dados
            if (!user) {
                toast.error(res.data.mensagem || 'Credenciais inválidas.')
                return
            }
            setUser(user)
            if (user.perfil === 'Admin') navigate('/admin')
            else if (user.perfil === 'Sindico') navigate('/sindico')
            else navigate('/inquilino')
        } catch (err: unknown) {
            const msg = (err as { response?: { data?: { mensagem?: string } } })
                ?.response?.data?.mensagem ?? 'Erro ao fazer login. Verifique as credenciais.'
            toast.error(msg)
        } finally {
            setLoading(false)
        }
    }

    return (
        <div className="min-h-screen bg-gradient-to-br from-blue-950 via-blue-800 to-blue-600 flex items-center justify-center p-4">
            <div className="w-full max-w-md">
                {/* Header */}
                <div className="text-center mb-8">
                    <div className="inline-flex items-center justify-center w-16 h-16 bg-white rounded-2xl shadow-lg mb-4">
                        <Building2 size={28} className="text-blue-800" />
                    </div>
                    <h1 className="text-3xl font-bold text-white tracking-tight">Prédio Azul</h1>
                    <p className="text-blue-200 mt-1 text-sm">Sistema de Gestão de Contratos</p>
                </div>

                {/* Card */}
                <div className="bg-white rounded-2xl shadow-2xl p-8">
                    <h2 className="text-xl font-semibold text-gray-800 mb-6">Entrar na sua conta</h2>

                    <form onSubmit={handleSubmit(onSubmit)} className="space-y-5">
                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-1.5">Telefone</label>
                            <div className="relative">
                                <Phone size={16} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
                                <input
                                    {...register('telefone')}
                                    type="text"
                                    placeholder="912 345 678"
                                    className="w-full pl-10 pr-4 py-2.5 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent text-sm transition-shadow"
                                />
                            </div>
                            {errors.telefone && (
                                <p className="text-red-500 text-xs mt-1">{errors.telefone.message}</p>
                            )}
                        </div>

                        <div>
                            <label className="block text-sm font-medium text-gray-700 mb-1.5">Senha</label>
                            <div className="relative">
                                <Lock size={16} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
                                <input
                                    {...register('senha')}
                                    type="password"
                                    placeholder="••••••••"
                                    className="w-full pl-10 pr-4 py-2.5 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent text-sm transition-shadow"
                                />
                            </div>
                            {errors.senha && (
                                <p className="text-red-500 text-xs mt-1">{errors.senha.message}</p>
                            )}
                        </div>

                        <button
                            type="submit"
                            disabled={loading}
                            className="w-full flex items-center justify-center gap-2 bg-blue-600 hover:bg-blue-700 disabled:opacity-60 text-white font-medium py-2.5 rounded-lg transition-colors text-sm"
                        >
                            {loading ? (
                                <div className="w-5 h-5 border-2 border-white border-t-transparent rounded-full animate-spin" />
                            ) : (
                                <>
                                    <LogIn size={16} />
                                    Entrar
                                </>
                            )}
                        </button>
                    </form>
                </div>

                <p className="text-center text-blue-300 text-xs mt-6">
                    Prédio Azul &copy; {new Date().getFullYear()}
                </p>
            </div>
        </div>
    )
}
