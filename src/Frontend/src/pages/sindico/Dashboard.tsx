import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { toast } from 'react-toastify'
import { Building2, Tag, FileText, MessageSquare, Home, TrendingUp } from 'lucide-react'
import { getImoveis, getContratos, getSmsList, getTiposImovel, getPerfis } from '../../api/sindico'
import LoadingSpinner from '../../components/ui/LoadingSpinner'
import { BarChart, Bar, XAxis, YAxis, Tooltip, ResponsiveContainer, CartesianGrid } from 'recharts'

export default function SindicoDashboard() {
    const [stats, setStats] = useState({ imoveis: 0, contratos: 0, sms: 0, tipos: 0, perfis: 0 })
    const [loading, setLoading] = useState(true)

    useEffect(() => {
        Promise.all([
            getImoveis(1, 100),
            getContratos(1, 100),
            getSmsList(1, 100),
            getTiposImovel(1, 100),
            getPerfis(1, 100),
        ])
            .then(([im, co, sm, ti, pe]) => {
                setStats({
                    imoveis: im.data.dados?.length ?? 0,
                    contratos: co.data.dados?.length ?? 0,
                    sms: sm.data.dados?.length ?? 0,
                    tipos: ti.data.dados?.length ?? 0,
                    perfis: pe.data.dados?.length ?? 0,
                })
            })
            .catch(() => toast.error('Erro ao carregar dados'))
            .finally(() => setLoading(false))
    }, [])

    const chartData = [
        { name: 'Imóveis', total: stats.imoveis },
        { name: 'Contratos', total: stats.contratos },
        { name: 'SMS', total: stats.sms },
        { name: 'Tipos', total: stats.tipos },
        { name: 'Perfis', total: stats.perfis },
    ]

    if (loading) return <LoadingSpinner />

    return (
        <div className="space-y-6">
            <div>
                <h2 className="text-2xl font-bold text-gray-800">Dashboard</h2>
                <p className="text-gray-500 text-sm mt-1">Visão geral do síndico</p>
            </div>

            <div className="grid grid-cols-2 lg:grid-cols-3 gap-4">
                <StatCard icon={<Building2 size={20} className="text-blue-600" />} label="Imóveis" value={stats.imoveis} href="/sindico/imoveis" bg="bg-blue-50" />
                <StatCard icon={<FileText size={20} className="text-purple-600" />} label="Contratos" value={stats.contratos} href="/sindico/contratos" bg="bg-purple-50" />
                <StatCard icon={<MessageSquare size={20} className="text-green-600" />} label="SMS Enviados" value={stats.sms} href="/sindico/sms" bg="bg-green-50" />
                <StatCard icon={<Home size={20} className="text-orange-600" />} label="Tipos de Imóvel" value={stats.tipos} href="/sindico/tipos-imovel" bg="bg-orange-50" />
                <StatCard icon={<Tag size={20} className="text-cyan-600" />} label="Perfis" value={stats.perfis} href="/sindico/perfis" bg="bg-cyan-50" />
            </div>

            <div className="bg-white rounded-xl border border-gray-200 p-6">
                <div className="flex items-center gap-2 mb-4">
                    <TrendingUp size={18} className="text-blue-600" />
                    <h3 className="font-semibold text-gray-700">Resumo Geral</h3>
                </div>
                <ResponsiveContainer width="100%" height={240}>
                    <BarChart data={chartData} barSize={40}>
                        <CartesianGrid strokeDasharray="3 3" vertical={false} />
                        <XAxis dataKey="name" tick={{ fontSize: 12 }} />
                        <YAxis allowDecimals={false} tick={{ fontSize: 12 }} />
                        <Tooltip />
                        <Bar dataKey="total" fill="#3b82f6" radius={[6, 6, 0, 0]} />
                    </BarChart>
                </ResponsiveContainer>
            </div>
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
