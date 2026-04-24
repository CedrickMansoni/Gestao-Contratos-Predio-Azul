import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { Users, UserCheck, TrendingUp } from 'lucide-react'
import { toast } from 'react-toastify'
import { getFuncionarios, getInquilinos } from '../../api/admin'
import LoadingSpinner from '../../components/ui/LoadingSpinner'
import { BarChart, Bar, XAxis, YAxis, Tooltip, ResponsiveContainer, CartesianGrid } from 'recharts'

export default function AdminDashboard() {
    const [totalFuncionarios, setTotalFuncionarios] = useState(0)
    const [totalInquilinos, setTotalInquilinos] = useState(0)
    const [loading, setLoading] = useState(true)

    useEffect(() => {
        Promise.all([getFuncionarios(1, 100), getInquilinos(1, 100)])
            .then(([f, i]) => {
                setTotalFuncionarios(f.data.dados?.length ?? 0)
                setTotalInquilinos(i.data.dados?.length ?? 0)
            })
            .catch(() => toast.error('Erro ao carregar dados'))
            .finally(() => setLoading(false))
    }, [])

    const chartData = [
        { name: 'Funcionários', total: totalFuncionarios, fill: '#3b82f6' },
        { name: 'Inquilinos', total: totalInquilinos, fill: '#06b6d4' },
    ]

    if (loading) return <LoadingSpinner />

    return (
        <div className="space-y-6">
            <div>
                <h2 className="text-2xl font-bold text-gray-800">Dashboard</h2>
                <p className="text-gray-500 text-sm mt-1">Visão geral do sistema</p>
            </div>

            {/* Stats */}
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                <StatCard
                    icon={<Users size={22} className="text-blue-600" />}
                    label="Funcionários"
                    value={totalFuncionarios}
                    href="/admin/funcionarios"
                    bg="bg-blue-50"
                />
                <StatCard
                    icon={<UserCheck size={22} className="text-cyan-600" />}
                    label="Inquilinos"
                    value={totalInquilinos}
                    href="/admin/inquilinos"
                    bg="bg-cyan-50"
                />
            </div>

            {/* Chart */}
            <div className="bg-white rounded-xl border border-gray-200 p-6">
                <div className="flex items-center gap-2 mb-4">
                    <TrendingUp size={18} className="text-blue-600" />
                    <h3 className="font-semibold text-gray-700">Resumo</h3>
                </div>
                <ResponsiveContainer width="100%" height={240}>
                    <BarChart data={chartData} barSize={48}>
                        <CartesianGrid strokeDasharray="3 3" vertical={false} />
                        <XAxis dataKey="name" tick={{ fontSize: 13 }} />
                        <YAxis allowDecimals={false} tick={{ fontSize: 12 }} />
                        <Tooltip />
                        <Bar dataKey="total" radius={[6, 6, 0, 0]} fill="#3b82f6" />
                    </BarChart>
                </ResponsiveContainer>
            </div>
        </div>
    )
}

function StatCard({
    icon, label, value, href, bg,
}: {
    icon: React.ReactNode
    label: string
    value: number
    href: string
    bg: string
}) {
    return (
        <Link
            to={href}
            className="bg-white rounded-xl border border-gray-200 p-5 flex items-center gap-4 hover:border-blue-300 transition-colors"
        >
            <div className={`w-12 h-12 rounded-xl ${bg} flex items-center justify-center`}>{icon}</div>
            <div>
                <p className="text-2xl font-bold text-gray-800">{value}</p>
                <p className="text-sm text-gray-500">{label}</p>
            </div>
        </Link>
    )
}
