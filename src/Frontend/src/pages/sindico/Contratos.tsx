import { useEffect, useState, useCallback } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { toast } from 'react-toastify'
import { Plus, Pencil, Trash2 } from 'lucide-react'
import { getContratos, createContrato, updateContrato, deleteContrato } from '../../api/sindico'
import type { ContratoDTO } from '../../types'
import Modal from '../../components/ui/Modal'
import ConfirmDialog from '../../components/ui/ConfirmDialog'
import Pagination from '../../components/ui/Pagination'
import EmptyState from '../../components/ui/EmptyState'
import LoadingSpinner from '../../components/ui/LoadingSpinner'

const schema = z.object({
    contratoDataInicio: z.string().min(1, 'Data de início obrigatória'),
    contratoDataFinal: z.string().min(1, 'Data final obrigatória'),
    contratoDataAssinatura: z.string().optional(),
    contratoIdFuncionario: z.coerce.number().min(1, 'Funcionário obrigatório'),
    contratoIdImovel: z.coerce.number().min(1, 'Imóvel obrigatório'),
    contratoIdInquilino: z.coerce.number().min(1, 'Inquilino obrigatório'),
})

type FormData = z.infer<typeof schema>

const toInputDate = (dt: string | null | undefined) => {
    if (!dt) return ''
    return dt.substring(0, 10)
}

export default function Contratos() {
    const [items, setItems] = useState<ContratoDTO[]>([])
    const [loading, setLoading] = useState(true)
    const [page, setPage] = useState(1)
    const [modalCreate, setModalCreate] = useState(false)
    const [editItem, setEditItem] = useState<ContratoDTO | null>(null)
    const [deleteId, setDeleteId] = useState<number | null>(null)
    const [submitting, setSubmitting] = useState(false)
    const [deleting, setDeleting] = useState(false)

    const load = useCallback(async () => {
        setLoading(true)
        try { setItems((await getContratos(page)).data.dados ?? []) }
        catch { toast.error('Erro ao carregar contratos') }
        finally { setLoading(false) }
    }, [page])

    useEffect(() => { load() }, [load])

    const createForm = useForm<FormData>({ resolver: zodResolver(schema) })
    const editForm = useForm<FormData>({ resolver: zodResolver(schema) })

    const handleCreate = async (data: FormData) => {
        setSubmitting(true)
        try {
            await createContrato({
                ...data,
                contratoDataInicio: new Date(data.contratoDataInicio).toISOString(),
                contratoDataFinal: new Date(data.contratoDataFinal).toISOString(),
                contratoDataAssinatura: data.contratoDataAssinatura ? new Date(data.contratoDataAssinatura).toISOString() : null,
            })
            toast.success('Contrato criado!')
            setModalCreate(false)
            createForm.reset()
            load()
        } catch (err: unknown) {
            toast.error((err as { response?: { data?: { mensagem?: string } } })?.response?.data?.mensagem ?? 'Erro ao criar')
        } finally { setSubmitting(false) }
    }

    const openEdit = (item: ContratoDTO) => {
        setEditItem(item)
        editForm.reset({
            contratoDataInicio: toInputDate(item.contratoDataInicio),
            contratoDataFinal: toInputDate(item.contratoDataFinal),
            contratoDataAssinatura: toInputDate(item.contratoDataAssinatura),
            contratoIdFuncionario: item.contratoIdFuncionario,
            contratoIdImovel: item.contratoIdImovel,
            contratoIdInquilino: item.contratoIdInquilino,
        })
    }

    const handleEdit = async (data: FormData) => {
        if (!editItem) return
        setSubmitting(true)
        try {
            await updateContrato(editItem.contratoId, {
                ...data,
                contratoDataInicio: new Date(data.contratoDataInicio).toISOString(),
                contratoDataFinal: new Date(data.contratoDataFinal).toISOString(),
                contratoDataAssinatura: data.contratoDataAssinatura ? new Date(data.contratoDataAssinatura).toISOString() : null,
            })
            toast.success('Actualizado!')
            setEditItem(null)
            load()
        } catch { toast.error('Erro ao actualizar') }
        finally { setSubmitting(false) }
    }

    const handleDelete = async () => {
        if (!deleteId) return
        setDeleting(true)
        try { await deleteContrato(deleteId); toast.success('Removido!'); setDeleteId(null); load() }
        catch { toast.error('Erro ao remover') }
        finally { setDeleting(false) }
    }

    return (
        <div className="space-y-5">
            <div className="flex items-center justify-between">
                <div>
                    <h2 className="text-xl font-bold text-gray-800">Contratos</h2>
                    <p className="text-gray-500 text-sm">Gestão de contratos de arrendamento</p>
                </div>
                <button onClick={() => { setModalCreate(true); createForm.reset() }} className={btnCls}>
                    <Plus size={16} /> Novo Contrato
                </button>
            </div>

            <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
                {loading ? <LoadingSpinner /> : items.length === 0 ? <EmptyState /> : (
                    <table className="w-full text-sm">
                        <thead className="bg-gray-50 border-b border-gray-200">
                            <tr>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Inquilino</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Imóvel</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Início</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Fim</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Assinatura</th>
                                <th className="px-4 py-3" />
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {items.map((item) => (
                                <tr key={item.contratoId} className="hover:bg-gray-50">
                                    <td className="px-4 py-3 font-medium text-gray-800">{item.contratoInquilino}</td>
                                    <td className="px-4 py-3 text-gray-600">{item.contratoImovel}</td>
                                    <td className="px-4 py-3 text-gray-600">{toInputDate(item.contratoDataInicio)}</td>
                                    <td className="px-4 py-3 text-gray-600">{toInputDate(item.contratoDataFinal)}</td>
                                    <td className="px-4 py-3">
                                        {item.contratoDataAssinatura ? (
                                            <span className="px-2 py-0.5 rounded-full text-xs font-medium bg-green-100 text-green-700">Assinado</span>
                                        ) : (
                                            <span className="px-2 py-0.5 rounded-full text-xs font-medium bg-yellow-100 text-yellow-700">Pendente</span>
                                        )}
                                    </td>
                                    <td className="px-4 py-3">
                                        <div className="flex items-center justify-end gap-2">
                                            <button onClick={() => openEdit(item)} className="p-1.5 rounded hover:bg-blue-50 text-blue-600"><Pencil size={15} /></button>
                                            <button onClick={() => setDeleteId(item.contratoId)} className="p-1.5 rounded hover:bg-red-50 text-red-600"><Trash2 size={15} /></button>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                )}
            </div>

            <Pagination page={page} onNext={() => setPage((p) => p + 1)} onPrev={() => setPage((p) => p - 1)} hasNext={items.length === 20} />

            {[{ form: createForm, open: modalCreate, onClose: () => setModalCreate(false), title: 'Novo Contrato', onSubmit: handleCreate },
            { form: editForm, open: !!editItem, onClose: () => setEditItem(null), title: 'Editar Contrato', onSubmit: handleEdit }
            ].map(({ form, open, onClose, title, onSubmit }, idx) => (
                <Modal key={idx} open={open} onClose={onClose} title={title} size="lg">
                    <form onSubmit={form.handleSubmit(onSubmit as (d: FormData) => void)} className="grid grid-cols-2 gap-4">
                        <F2 label="Data de Início" error={form.formState.errors.contratoDataInicio?.message}>
                            <input {...form.register('contratoDataInicio')} type="date" className={inp} />
                        </F2>
                        <F2 label="Data Final" error={form.formState.errors.contratoDataFinal?.message}>
                            <input {...form.register('contratoDataFinal')} type="date" className={inp} />
                        </F2>
                        <F2 label="Data de Assinatura (opcional)">
                            <input {...form.register('contratoDataAssinatura')} type="date" className={inp} />
                        </F2>
                        <F2 label="ID Funcionário" error={form.formState.errors.contratoIdFuncionario?.message}>
                            <input {...form.register('contratoIdFuncionario')} type="number" className={inp} />
                        </F2>
                        <F2 label="ID Imóvel" error={form.formState.errors.contratoIdImovel?.message}>
                            <input {...form.register('contratoIdImovel')} type="number" className={inp} />
                        </F2>
                        <F2 label="ID Inquilino" error={form.formState.errors.contratoIdInquilino?.message}>
                            <input {...form.register('contratoIdInquilino')} type="number" className={inp} />
                        </F2>
                        <div className="col-span-2 flex gap-3 pt-2">
                            <button type="button" onClick={onClose} className={cancelBtn}>Cancelar</button>
                            <button type="submit" disabled={submitting} className={saveBtn}>{submitting ? 'A guardar...' : 'Guardar'}</button>
                        </div>
                    </form>
                </Modal>
            ))}

            <ConfirmDialog open={!!deleteId} title="Remover Contrato" message="Tem a certeza?" onConfirm={handleDelete} onCancel={() => setDeleteId(null)} loading={deleting} />
        </div>
    )
}

function F2({ label, error, children }: { label: string; error?: string; children: React.ReactNode }) {
    return (
        <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">{label}</label>
            {children}
            {error && <p className="text-red-500 text-xs mt-1">{error}</p>}
        </div>
    )
}

const btnCls = 'flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg text-sm font-medium transition-colors'
const inp = 'w-full px-3 py-2 border border-gray-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500'
const cancelBtn = 'flex-1 px-4 py-2 border border-gray-300 rounded-lg text-sm hover:bg-gray-50'
const saveBtn = 'flex-1 px-4 py-2 bg-blue-600 text-white rounded-lg text-sm hover:bg-blue-700 disabled:opacity-60'
