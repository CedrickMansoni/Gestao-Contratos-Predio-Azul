import { ChevronLeft, ChevronRight } from 'lucide-react'

interface PaginationProps {
    page: number
    onNext: () => void
    onPrev: () => void
    hasNext: boolean
}

export default function Pagination({ page, onNext, onPrev, hasNext }: PaginationProps) {
    return (
        <div className="flex items-center justify-between mt-4">
            <span className="text-sm text-gray-500">Página {page}</span>
            <div className="flex gap-2">
                <button
                    onClick={onPrev}
                    disabled={page <= 1}
                    className="flex items-center gap-1 px-3 py-1.5 text-sm border border-gray-300 rounded-lg disabled:opacity-40 hover:bg-gray-50 transition-colors"
                >
                    <ChevronLeft size={14} /> Anterior
                </button>
                <button
                    onClick={onNext}
                    disabled={!hasNext}
                    className="flex items-center gap-1 px-3 py-1.5 text-sm border border-gray-300 rounded-lg disabled:opacity-40 hover:bg-gray-50 transition-colors"
                >
                    Próxima <ChevronRight size={14} />
                </button>
            </div>
        </div>
    )
}
