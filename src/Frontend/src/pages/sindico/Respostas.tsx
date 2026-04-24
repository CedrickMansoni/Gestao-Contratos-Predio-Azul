import { useEffect, useState, useCallback } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { toast } from 'react-toastify'
import { Plus, Pencil, Trash2 } from 'lucide-react'
import { getRespostas, createResposta, updateResposta, deleteResposta } from '../../api/sindico'
import type { RespostaDTO } from '../../types'
import Modal from '../../components/ui/Modal'
import ConfirmDialog from '../../components/ui/ConfirmDialog'
import Pagination from '../../components/ui/Pagination'
import EmptyState from '../../components/ui/EmptyState'
import LoadingSpinner from '../../components/ui/LoadingSpinner'

const schema = z.object({
    respostaTexto: z.string().min(1, 'Resposta obrigatória'),
    respostaIdSolicitacao: z.coerce.number().min(1, 'Solicitação obrigatória'),
    respostaIdFuncionario: z.coerce.number().min(1, 'Funcionário obrigatório'),
})

type FormData = z.infer<typeof schema>

export default function Respostas() {
    const [items, setItems] = useState<RespostaDTO[]>([])
    const [loading, setLoading] = useState(true)
    const [page, setPage] = useState(1)
    const [modalCreate, setModalCreate] = useState(false)
    const [editItem, setEditItem] = useState<RespostaDTO | null>(null)
    const [deleteId, setDeleteId] = useState<number | null>(null)
    const [submitting, setSubmitting] = useState(false)
    const [deleting, setDeleting] = useState(false)

    const load = useCallback(async () => {
        setLoading(true)
        try { setItems((await getRespostas(page)).data.dados ?? []) }
        catch { toast.error('Erro ao carregar respostas') }
        finally { setLoading(false) }
    }, [page])

    useEffect(() => { load() }, [load])

    const createForm = useForm<FormData>({ resolver: zodResolver(schema) })
    const editForm = useForm<FormData>({ resolver: zodResolver(schema) })

    const handleCreate = async (data: FormData) => {
        setSubmitting(true)
        try { await createResposta(data); toast.success('Resposta criada!'); setModalCreate(false); createForm.reset(); load() }
        catch { toast.error('Erro ao criar') }
        finally { setSubmitting(false) }
    }

    const openEdit = (item: RespostaDTO) => {
        setEditItem(item)
        editForm.reset({ respostaTexto: item.respostaTexto, respostaIdSolicitacao: item.respostaIdSolicitacao, respostaIdFuncionario: item.respostaIdFuncionario })
    }

    const handleEdit = async (data: FormData) => {
        if (!editItem) return
        setSubmitting(true)
        try { await updateResposta(editItem.respostaId, data); toast.success('Actualizado!'); setEditItem(null); load() }
        catch { toast.error('Erro ao actualizar') }
        finally { setSubmitting(false) }
    }

    const handleDelete = async () => {
        if (!deleteId) return
        setDeleting(true)
        try { await deleteResposta(deleteId); toast.success('Removido!'); setDeleteId(null); load() }
        catch { toast.error('Erro ao remover') }
        finally { setDeleting(false) }
    }

    return (
        <div className="space-y-5">
            <div className="flex items-center justify-between">
                <div>
                    <h2 className="text-xl font-bold text-gray-800">Respostas</h2>
                    <p className="text-gray-500 text-sm">Respostas às solicitações dos inquilinos</p>
                </div>
                <button onClick={() => { setModalCreate(true); createForm.reset() }} className={btnCls}>
                    <Plus size={16} /> Nova Resposta
                </button>
            </div>

            <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
                {loading ? <LoadingSpinner /> : items.length === 0 ? <EmptyState message="Nenhuma resposta registada." /> : (
                    <table className="w-full text-sm">
                        <thead className="bg-gray-50 border-b border-gray-200">
                            <tr>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Resposta</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Solicitação #</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Funcionário</th>
                                <th className="px-4 py-3" />
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {items.map((item) => (
                                <tr key={item.respostaId} className="hover:bg-gray-50">
                                    <td className="px-4 py-3 text-gray-800 max-w-sm truncate">{item.respostaTexto}</td>
                                    <td className="px-4 py-3 text-gray-600">#{item.respostaIdSolicitacao}</td>
                                    <td className="px-4 py-3 text-gray-600">{item.respostaFuncionario}</td>
                                    <td className="px-4 py-3">
                                        <div className="flex items-center justify-end gap-2">
                                            <button onClick={() => openEdit(item)} className="p-1.5 rounded hover:bg-blue-50 text-blue-600"><Pencil size={15} /></button>
                                            <button onClick={() => setDeleteId(item.respostaId)} className="p-1.5 rounded hover:bg-red-50 text-red-600"><Trash2 size={15} /></button>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                )}
            </div>

            <Pagination page={page} onNext={() => setPage((p) => p + 1)} onPrev={() => setPage((p) => p - 1)} hasNext={items.length === 20} />

            {[{ form: createForm, open: modalCreate, onClose: () => setModalCreate(false), title: 'Nova Resposta', onSubmit: handleCreate },
            { form: editForm, open: !!editItem, onClose: () => setEditItem(null), title: 'Editar Resposta', onSubmit: handleEdit }
            ].map(({ form, open, onClose, title, onSubmit }, idx) => (
                <Modal key={idx} open={open} onClose={onClose} title={title} size="lg">
                    <form onSubmit={form.handleSubmit(onSubmit as (d: FormData) => void)} className="space-y-4">
                        <div>
                            <label className={lbl}>Resposta</label>
                            <textarea {...form.register('respostaTexto')} rows={4} className={`${inp} resize-none`} />
                            {form.formState.errors.respostaTexto && <p className={errCls}>{form.formState.errors.respostaTexto.message}</p>}
                        </div>
                        <div className="grid grid-cols-2 gap-4">
                            <div>
                                <label className={lbl}>ID Solicitação</label>
                                <input {...form.register('respostaIdSolicitacao')} type="number" className={inp} />
                                {form.formState.errors.respostaIdSolicitacao && <p className={errCls}>{form.formState.errors.respostaIdSolicitacao.message}</p>}
                            </div>
                            <div>
                                <label className={lbl}>ID Funcionário</label>
                                <input {...form.register('respostaIdFuncionario')} type="number" className={inp} />
                                {form.formState.errors.respostaIdFuncionario && <p className={errCls}>{form.formState.errors.respostaIdFuncionario.message}</p>}
                            </div>
                        </div>
                        <div className="flex gap-3 pt-2">
                            <button type="button" onClick={onClose} className={cancelBtn}>Cancelar</button>
                            <button type="submit" disabled={submitting} className={saveBtn}>{submitting ? 'A guardar...' : 'Guardar'}</button>
                        </div>
                    </form>
                </Modal>
            ))}

            <ConfirmDialog open={!!deleteId} title="Remover Resposta" message="Tem a certeza?" onConfirm={handleDelete} onCancel={() => setDeleteId(null)} loading={deleting} />
        </div>
    )
}

const btnCls = 'flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition-colors'
const inp = 'w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500'
const lbl = 'block text-sm font-medium text-gray-700 mb-1'
const errCls = 'text-red-500 text-xs mt-1'
const cancelBtn = 'flex-1 px-4 py-2 border border-gray-300 rounded-lg text-sm hover:bg-gray-50'
const saveBtn = 'flex-1 px-4 py-2 bg-blue-600 text-white rounded-lg text-sm hover:bg-blue-700 disabled:opacity-60'
