import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { toast } from 'react-toastify'
import { ClipboardList, Clock, CheckCircle } from 'lucide-react'
import { getSolicitacoes } from '../../api/inquilino'
import { useAuthStore } from '../../store/authStore'
import type { SolicitacaoDTO } from '../../types'
import LoadingSpinner from '../../components/ui/LoadingSpinner'

export default function InquilinoDashboard() {
    const user = useAuthStore((s) => s.user)
    const [solicitacoes, setSolicitacoes] = useState<SolicitacaoDTO[]>([])
    const [loading, setLoading] = useState(true)

    useEffect(() => {
        getSolicitacoes(1, 100)
            .then((res) => setSolicitacoes(res.data.dados ?? []))
            .catch(() => toast.error('Erro ao carregar dados'))
            .finally(() => setLoading(false))
    }, [])

    const pendentes = solicitacoes.filter((s) => s.solicitacaoEstado === 'pendente').length
    const respondidas = solicitacoes.filter((s) => s.solicitacaoEstado !== 'pendente').length

    if (loading) return <LoadingSpinner />

    return (
        <div className="space-y-6">
            <div>
                <h2 className="text-2xl font-bold text-gray-800">Olá, {user?.nome}!</h2>
                <p className="text-gray-500 text-sm mt-1">Bem-vindo ao seu painel de controlo.</p>
            </div>

            {/* Stats */}
            <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
                <StatCard icon={<ClipboardList size={20} className="text-blue-600" />} label="Total Solicitações" value={solicitacoes.length} href="/inquilino/solicitacoes" bg="bg-blue-50" />
                <StatCard icon={<Clock size={20} className="text-yellow-600" />} label="Pendentes" value={pendentes} href="/inquilino/solicitacoes" bg="bg-yellow-50" />
                <StatCard icon={<CheckCircle size={20} className="text-green-600" />} label="Respondidas" value={respondidas} href="/inquilino/solicitacoes" bg="bg-green-50" />
            </div>

            {/* Recent */}
            {solicitacoes.length > 0 && (
                <div className="bg-white rounded-xl border border-gray-200">
                    <div className="px-5 py-4 border-b border-gray-100 flex items-center justify-between">
                        <h3 className="font-semibold text-gray-700 text-sm">Solicitações recentes</h3>
                        <Link to="/inquilino/solicitacoes" className="text-blue-600 text-xs hover:underline">Ver todas</Link>
                    </div>
                    <div className="divide-y divide-gray-100">
                        {solicitacoes.slice(0, 5).map((s) => (
                            <div key={s.solicitacaoId} className="px-5 py-3 flex items-center justify-between">
                                <div>
                                    <p className="text-sm font-medium text-gray-800">{s.solicitacaoNome}</p>
                                    <p className="text-xs text-gray-500">{new Date(s.solicitacaoData).toLocaleDateString('pt-AO')}</p>
                                </div>
                                <span className={`px-2 py-0.5 rounded-full text-xs font-medium ${s.solicitacaoEstado === 'pendente' ? 'bg-yellow-100 text-yellow-700' : 'bg-green-100 text-green-700'}`}>
                                    {s.solicitacaoEstado}
                                </span>
                            </div>
                        ))}
                    </div>
                </div>
            )}
        </div>
    )
}

function StatCard({ icon, label, value, href, bg }: { icon: React.ReactNode; label: string; value: number; href: string; bg: string }) {
    return (
        <Link to={href} className="bg-white rounded-xl border border-gray-200 p-4 flex items-center gap-3 hover:border-blue-300 transition-colors">
            <div className={`w-10 h-10 rounded-xl ${bg} flex items-center justify-center shrink-0`}>{icon}</div>
            <div>
                <p className="text-xl font-bold text-gray-800">{value}</p>
                <p className="text-xs text-gray-500">{label}</p>
            </div>
        </Link>
    )
}
