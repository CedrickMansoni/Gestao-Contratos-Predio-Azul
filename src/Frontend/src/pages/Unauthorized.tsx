import { Link } from 'react-router-dom'
import { ShieldOff } from 'lucide-react'

export default function Unauthorized() {
    return (
        <div className="min-h-screen bg-gray-50 flex items-center justify-center">
            <div className="text-center">
                <div className="inline-flex items-center justify-center w-16 h-16 bg-red-100 rounded-2xl mb-4">
                    <ShieldOff size={28} className="text-red-600" />
                </div>
                <h1 className="text-2xl font-bold text-gray-800">Acesso negado</h1>
                <p className="text-gray-500 mt-2 text-sm">Não tem permissão para aceder a esta página.</p>
                <Link
                    to="/"
                    className="inline-flex mt-6 px-5 py-2 bg-blue-600 text-white rounded-lg text-sm hover:bg-blue-700 transition-colors"
                >
                    Voltar ao início
                </Link>
            </div>
        </div>
    )
}
