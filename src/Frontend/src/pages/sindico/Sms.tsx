import { useEffect, useState, useCallback } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { toast } from 'react-toastify'
import { Plus, Pencil, Trash2 } from 'lucide-react'
import { getSmsList, createSms, updateSms, deleteSms } from '../../api/sindico'
import type { SmsDTO } from '../../types'
import Modal from '../../components/ui/Modal'
import ConfirmDialog from '../../components/ui/ConfirmDialog'
import Pagination from '../../components/ui/Pagination'
import EmptyState from '../../components/ui/EmptyState'
import LoadingSpinner from '../../components/ui/LoadingSpinner'

const createSchema = z.object({
    smsMensagem: z.string().min(1, 'Mensagem obrigatória'),
    smsIdFuncionario: z.coerce.number().min(1, 'Funcionário obrigatório'),
    smsIdInquilino: z.coerce.number().min(1, 'Inquilino obrigatório'),
})

const editSchema = createSchema.extend({ smsEstado: z.boolean() })

type CreateForm = z.infer<typeof createSchema>
type EditForm = z.infer<typeof editSchema>

export default function SmsPage() {
    const [items, setItems] = useState<SmsDTO[]>([])
    const [loading, setLoading] = useState(true)
    const [page, setPage] = useState(1)
    const [modalCreate, setModalCreate] = useState(false)
    const [editItem, setEditItem] = useState<SmsDTO | null>(null)
    const [deleteId, setDeleteId] = useState<number | null>(null)
    const [submitting, setSubmitting] = useState(false)
    const [deleting, setDeleting] = useState(false)

    const load = useCallback(async () => {
        setLoading(true)
        try { setItems((await getSmsList(page)).data.dados ?? []) }
        catch { toast.error('Erro ao carregar SMS') }
        finally { setLoading(false) }
    }, [page])

    useEffect(() => { load() }, [load])

    const createForm = useForm<CreateForm>({ resolver: zodResolver(createSchema) })
    const editForm = useForm<EditForm>({ resolver: zodResolver(editSchema) })

    const handleCreate = async (data: CreateForm) => {
        setSubmitting(true)
        try { await createSms(data); toast.success('SMS enviado!'); setModalCreate(false); createForm.reset(); load() }
        catch (err: unknown) { toast.error((err as { response?: { data?: { mensagem?: string } } })?.response?.data?.mensagem ?? 'Erro ao enviar SMS') }
        finally { setSubmitting(false) }
    }

    const openEdit = (item: SmsDTO) => {
        setEditItem(item)
        editForm.reset({ smsMensagem: item.smsMensagem, smsEstado: item.smsEstado, smsIdFuncionario: item.smsIdFuncionario, smsIdInquilino: item.smsIdInquilino })
    }

    const handleEdit = async (data: EditForm) => {
        if (!editItem) return
        setSubmitting(true)
        try { await updateSms(editItem.smsId, data); toast.success('Actualizado!'); setEditItem(null); load() }
        catch { toast.error('Erro ao actualizar') }
        finally { setSubmitting(false) }
    }

    const handleDelete = async () => {
        if (!deleteId) return
        setDeleting(true)
        try { await deleteSms(deleteId); toast.success('Removido!'); setDeleteId(null); load() }
        catch { toast.error('Erro ao remover') }
        finally { setDeleting(false) }
    }

    return (
        <div className="space-y-5">
            <div className="flex items-center justify-between">
                <div>
                    <h2 className="text-xl font-bold text-gray-800">SMS</h2>
                    <p className="text-gray-500 text-sm">Mensagens enviadas para inquilinos</p>
                </div>
                <button onClick={() => { setModalCreate(true); createForm.reset() }} className={btnCls}>
                    <Plus size={16} /> Enviar SMS
                </button>
            </div>

            <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
                {loading ? <LoadingSpinner /> : items.length === 0 ? <EmptyState message="Nenhum SMS registado." /> : (
                    <table className="w-full text-sm">
                        <thead className="bg-gray-50 border-b border-gray-200">
                            <tr>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Mensagem</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Inquilino</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Funcionário</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Data</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Estado</th>
                                <th className="px-4 py-3" />
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {items.map((item) => (
                                <tr key={item.smsId} className="hover:bg-gray-50">
                                    <td className="px-4 py-3 text-gray-800 max-w-xs truncate">{item.smsMensagem}</td>
                                    <td className="px-4 py-3 text-gray-600">{item.smsInquilino}</td>
                                    <td className="px-4 py-3 text-gray-600">{item.smsFuncionario}</td>
                                    <td className="px-4 py-3 text-gray-500 text-xs">{new Date(item.smsData).toLocaleString('pt-AO')}</td>
                                    <td className="px-4 py-3">
                                        <span className={`px-2 py-0.5 rounded-full text-xs font-medium ${item.smsEstado ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-600'}`}>
                                            {item.smsEstado ? 'Enviado' : 'Pendente'}
                                        </span>
                                    </td>
                                    <td className="px-4 py-3">
                                        <div className="flex items-center justify-end gap-2">
                                            <button onClick={() => openEdit(item)} className="p-1.5 rounded hover:bg-blue-50 text-blue-600"><Pencil size={15} /></button>
                                            <button onClick={() => setDeleteId(item.smsId)} className="p-1.5 rounded hover:bg-red-50 text-red-600"><Trash2 size={15} /></button>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                )}
            </div>

            <Pagination page={page} onNext={() => setPage((p) => p + 1)} onPrev={() => setPage((p) => p - 1)} hasNext={items.length === 20} />

            {/* Create */}
            <Modal open={modalCreate} onClose={() => setModalCreate(false)} title="Enviar SMS" size="lg">
                <form onSubmit={createForm.handleSubmit(handleCreate)} className="space-y-4">
                    <div>
                        <label className={lbl}>Mensagem</label>
                        <textarea {...createForm.register('smsMensagem')} rows={4} className={`${inp} resize-none`} placeholder="Escreva a mensagem..." />
                        {createForm.formState.errors.smsMensagem && <p className={errCls}>{createForm.formState.errors.smsMensagem.message}</p>}
                    </div>
                    <div className="grid grid-cols-2 gap-4">
                        <div>
                            <label className={lbl}>ID Funcionário</label>
                            <input {...createForm.register('smsIdFuncionario')} type="number" className={inp} />
                            {createForm.formState.errors.smsIdFuncionario && <p className={errCls}>{createForm.formState.errors.smsIdFuncionario.message}</p>}
                        </div>
                        <div>
                            <label className={lbl}>ID Inquilino</label>
                            <input {...createForm.register('smsIdInquilino')} type="number" className={inp} />
                            {createForm.formState.errors.smsIdInquilino && <p className={errCls}>{createForm.formState.errors.smsIdInquilino.message}</p>}
                        </div>
                    </div>
                    <div className="flex gap-3 pt-2">
                        <button type="button" onClick={() => setModalCreate(false)} className={cancelBtn}>Cancelar</button>
                        <button type="submit" disabled={submitting} className={saveBtn}>{submitting ? 'A enviar...' : 'Enviar'}</button>
                    </div>
                </form>
            </Modal>

            {/* Edit */}
            <Modal open={!!editItem} onClose={() => setEditItem(null)} title="Editar SMS" size="lg">
                <form onSubmit={editForm.handleSubmit(handleEdit)} className="space-y-4">
                    <div>
                        <label className={lbl}>Mensagem</label>
                        <textarea {...editForm.register('smsMensagem')} rows={4} className={`${inp} resize-none`} />
                        {editForm.formState.errors.smsMensagem && <p className={errCls}>{editForm.formState.errors.smsMensagem.message}</p>}
                    </div>
                    <div className="grid grid-cols-2 gap-4">
                        <div>
                            <label className={lbl}>ID Funcionário</label>
                            <input {...editForm.register('smsIdFuncionario')} type="number" className={inp} />
                        </div>
                        <div>
                            <label className={lbl}>ID Inquilino</label>
                            <input {...editForm.register('smsIdInquilino')} type="number" className={inp} />
                        </div>
                    </div>
                    <div>
                        <label className="flex items-center gap-2 cursor-pointer">
                            <input {...editForm.register('smsEstado')} type="checkbox" className="w-4 h-4 accent-blue-600" />
                            <span className="text-sm text-gray-600">Enviado</span>
                        </label>
                    </div>
                    <div className="flex gap-3 pt-2">
                        <button type="button" onClick={() => setEditItem(null)} className={cancelBtn}>Cancelar</button>
                        <button type="submit" disabled={submitting} className={saveBtn}>{submitting ? 'A guardar...' : 'Guardar'}</button>
                    </div>
                </form>
            </Modal>

            <ConfirmDialog open={!!deleteId} title="Remover SMS" message="Tem a certeza?" onConfirm={handleDelete} onCancel={() => setDeleteId(null)} loading={deleting} />
        </div>
    )
}

const btnCls = 'flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition-colors'
const inp = 'w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500'
const lbl = 'block text-sm font-medium text-gray-700 mb-1'
const errCls = 'text-red-500 text-xs mt-1'
const cancelBtn = 'flex-1 px-4 py-2 border border-gray-300 rounded-lg text-sm hover:bg-gray-50'
const saveBtn = 'flex-1 px-4 py-2 bg-blue-600 text-white rounded-lg text-sm hover:bg-blue-700 disabled:opacity-60'
