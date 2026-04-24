import { AlertTriangle } from 'lucide-react'
import Modal from './Modal'

interface ConfirmDialogProps {
    open: boolean
    title?: string
    message: string
    onConfirm: () => void
    onCancel: () => void
    loading?: boolean
}

export default function ConfirmDialog({
    open, title = 'Confirmar', message, onConfirm, onCancel, loading,
}: ConfirmDialogProps) {
    return (
        <Modal open={open} onClose={onCancel} title={title} size="sm">
            <div className="flex gap-4">
                <div className="w-10 h-10 rounded-full bg-red-100 flex items-center justify-center shrink-0">
                    <AlertTriangle size={20} className="text-red-600" />
                </div>
                <div className="flex-1">
                    <p className="text-gray-600 text-sm">{message}</p>
                    <div className="flex gap-3 mt-5">
                        <button
                            onClick={onCancel}
                            className="flex-1 px-4 py-2 border border-gray-300 rounded-lg text-sm hover:bg-gray-50 transition-colors"
                        >
                            Cancelar
                        </button>
                        <button
                            onClick={onConfirm}
                            disabled={loading}
                            className="flex-1 px-4 py-2 bg-red-600 text-white rounded-lg text-sm hover:bg-red-700 disabled:opacity-60 transition-colors"
                        >
                            {loading ? 'A remover...' : 'Confirmar'}
                        </button>
                    </div>
                </div>
            </div>
        </Modal>
    )
}
