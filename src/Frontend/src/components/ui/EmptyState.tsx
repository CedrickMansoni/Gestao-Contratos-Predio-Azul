import { Inbox } from 'lucide-react'

interface EmptyStateProps { message?: string }

export default function EmptyState({ message = 'Nenhum registo encontrado.' }: EmptyStateProps) {
    return (
        <div className="flex flex-col items-center justify-center py-16 text-gray-400">
            <Inbox size={48} className="mb-3 opacity-50" />
            <p className="text-sm">{message}</p>
        </div>
    )
}
