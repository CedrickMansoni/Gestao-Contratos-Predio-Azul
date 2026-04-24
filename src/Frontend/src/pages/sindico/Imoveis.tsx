import { useEffect, useState, useCallback } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { toast } from 'react-toastify'
import { Plus, Pencil, Trash2, Search } from 'lucide-react'
import { getImoveis, searchImoveis, createImovel, updateImovel, deleteImovel } from '../../api/sindico'
import type { ImovelDTO } from '../../types'
import Modal from '../../components/ui/Modal'
import ConfirmDialog from '../../components/ui/ConfirmDialog'
import Pagination from '../../components/ui/Pagination'
import EmptyState from '../../components/ui/EmptyState'
import LoadingSpinner from '../../components/ui/LoadingSpinner'

const createSchema = z.object({
    imovelDescricao: z.string().min(2, 'Descrição obrigatória'),
    imovelTipologia: z.string().min(1, 'Tipologia obrigatória'),
    imovelPreco: z.coerce.number().min(0, 'Preço inválido'),
    imovelIdFuncionario: z.coerce.number().min(1, 'Funcionário obrigatório'),
    imovelIdTipoImovel: z.coerce.number().min(1, 'Tipo de imóvel obrigatório'),
})

const editSchema = createSchema.extend({ imovelEstado: z.boolean() })

type CreateForm = z.infer<typeof createSchema>
type EditForm = z.infer<typeof editSchema>

export default function Imoveis() {
    const [items, setItems] = useState<ImovelDTO[]>([])
    const [loading, setLoading] = useState(true)
    const [searchQuery, setSearchQuery] = useState('')
    const [page, setPage] = useState(1)
    const [modalCreate, setModalCreate] = useState(false)
    const [editItem, setEditItem] = useState<ImovelDTO | null>(null)
    const [deleteId, setDeleteId] = useState<number | null>(null)
    const [submitting, setSubmitting] = useState(false)
    const [deleting, setDeleting] = useState(false)

    const load = useCallback(async () => {
        setLoading(true)
        try {
            const res = searchQuery ? await searchImoveis(searchQuery) : await getImoveis(page)
            setItems(res.data.dados ?? [])
        } catch { toast.error('Erro ao carregar imóveis') }
        finally { setLoading(false) }
    }, [page, searchQuery])

    useEffect(() => { load() }, [load])

    const createForm = useForm<CreateForm>({ resolver: zodResolver(createSchema) })
    const editForm = useForm<EditForm>({ resolver: zodResolver(editSchema) })

    const handleCreate = async (data: CreateForm) => {
        setSubmitting(true)
        try {
            await createImovel(data)
            toast.success('Imóvel criado!')
            setModalCreate(false)
            createForm.reset()
            load()
        } catch (err: unknown) {
            toast.error((err as { response?: { data?: { mensagem?: string } } })?.response?.data?.mensagem ?? 'Erro ao criar')
        } finally { setSubmitting(false) }
    }

    const openEdit = (item: ImovelDTO) => {
        setEditItem(item)
        editForm.reset({
            imovelDescricao: item.imovelDescricao,
            imovelTipologia: item.imovelTipologia,
            imovelPreco: item.imovelPreco,
            imovelEstado: item.imovelEstado,
            imovelIdFuncionario: item.imovelIdFuncionario,
            imovelIdTipoImovel: item.imovelIdTipoImovel,
        })
    }

    const handleEdit = async (data: EditForm) => {
        if (!editItem) return
        setSubmitting(true)
        try {
            await updateImovel(editItem.imovelId, data)
            toast.success('Actualizado!')
            setEditItem(null)
            load()
        } catch { toast.error('Erro ao actualizar') }
        finally { setSubmitting(false) }
    }

    const handleDelete = async () => {
        if (!deleteId) return
        setDeleting(true)
        try { await deleteImovel(deleteId); toast.success('Removido!'); setDeleteId(null); load() }
        catch { toast.error('Erro ao remover') }
        finally { setDeleting(false) }
    }

    return (
        <div className="space-y-5">
            <div className="flex items-center justify-between">
                <div>
                    <h2 className="text-xl font-bold text-gray-800">Imóveis</h2>
                    <p className="text-gray-500 text-sm">Gestão do parque imobiliário</p>
                </div>
                <button onClick={() => { setModalCreate(true); createForm.reset() }} className={btnCls}>
                    <Plus size={16} /> Novo Imóvel
                </button>
            </div>

            <div className="relative max-w-xs">
                <Search size={16} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
                <input type="text" placeholder="Pesquisar..." value={searchQuery}
                    onChange={(e) => { setSearchQuery(e.target.value); setPage(1) }}
                    className="w-full pl-9 pr-4 py-2 border border-gray-300 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500" />
            </div>

            <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
                {loading ? <LoadingSpinner /> : items.length === 0 ? <EmptyState /> : (
                    <table className="w-full text-sm">
                        <thead className="bg-gray-50 border-b border-gray-200">
                            <tr>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Descrição</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Tipologia</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Preço (Kz)</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Tipo</th>
                                <th className="text-left px-4 py-3 text-xs font-semibold text-gray-500 uppercase">Estado</th>
                                <th className="px-4 py-3" />
                            </tr>
                        </thead>
                        <tbody className="divide-y divide-gray-100">
                            {items.map((item) => (
                                <tr key={item.imovelId} className="hover:bg-gray-50">
                                    <td className="px-4 py-3 font-medium text-gray-800">{item.imovelDescricao}</td>
                                    <td className="px-4 py-3 text-gray-600">{item.imovelTipologia}</td>
                                    <td className="px-4 py-3 text-gray-600">{item.imovelPreco.toLocaleString('pt-AO')}</td>
                                    <td className="px-4 py-3 text-gray-600">{item.imovelTipoImovel}</td>
                                    <td className="px-4 py-3">
                                        <span className={`px-2 py-0.5 rounded-full text-xs font-medium ${item.imovelEstado ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}`}>
                                            {item.imovelEstado ? 'Disponível' : 'Indisponível'}
                                        </span>
                                    </td>
                                    <td className="px-4 py-3">
                                        <div className="flex items-center justify-end gap-2">
                                            <button onClick={() => openEdit(item)} className="p-1.5 rounded hover:bg-blue-50 text-blue-600"><Pencil size={15} /></button>
                                            <button onClick={() => setDeleteId(item.imovelId)} className="p-1.5 rounded hover:bg-red-50 text-red-600"><Trash2 size={15} /></button>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                )}
            </div>

            <Pagination page={page} onNext={() => setPage((p) => p + 1)} onPrev={() => setPage((p) => p - 1)} hasNext={items.length === 20} />

            {/* Create Modal */}
            <Modal open={modalCreate} onClose={() => setModalCreate(false)} title="Novo Imóvel" size="lg">
                <form onSubmit={createForm.handleSubmit(handleCreate)} className="grid grid-cols-2 gap-4">
                    <F2 label="Descrição" error={createForm.formState.errors.imovelDescricao?.message} full>
                        <input {...createForm.register('imovelDescricao')} className={inp} placeholder="Ex: Apartamento T3, Bairro Azul" />
                    </F2>
                    <F2 label="Tipologia" error={createForm.formState.errors.imovelTipologia?.message}>
                        <input {...createForm.register('imovelTipologia')} className={inp} placeholder="T2, T3, Loja..." />
                    </F2>
                    <F2 label="Preço (Kz)" error={createForm.formState.errors.imovelPreco?.message}>
                        <input {...createForm.register('imovelPreco')} type="number" step="0.01" className={inp} placeholder="0.00" />
                    </F2>
                    <F2 label="ID Funcionário" error={createForm.formState.errors.imovelIdFuncionario?.message}>
                        <input {...createForm.register('imovelIdFuncionario')} type="number" className={inp} placeholder="ID do responsável" />
                    </F2>
                    <F2 label="ID Tipo Imóvel" error={createForm.formState.errors.imovelIdTipoImovel?.message}>
                        <input {...createForm.register('imovelIdTipoImovel')} type="number" className={inp} placeholder="ID do tipo" />
                    </F2>
                    <div className="col-span-2 flex gap-3 pt-2">
                        <button type="button" onClick={() => setModalCreate(false)} className={cancelBtn}>Cancelar</button>
                        <button type="submit" disabled={submitting} className={saveBtn}>{submitting ? 'A guardar...' : 'Guardar'}</button>
                    </div>
                </form>
            </Modal>

            {/* Edit Modal */}
            <Modal open={!!editItem} onClose={() => setEditItem(null)} title="Editar Imóvel" size="lg">
                <form onSubmit={editForm.handleSubmit(handleEdit)} className="grid grid-cols-2 gap-4">
                    <F2 label="Descrição" error={editForm.formState.errors.imovelDescricao?.message} full>
                        <input {...editForm.register('imovelDescricao')} className={inp} />
                    </F2>
                    <F2 label="Tipologia" error={editForm.formState.errors.imovelTipologia?.message}>
                        <input {...editForm.register('imovelTipologia')} className={inp} />
                    </F2>
                    <F2 label="Preço (Kz)" error={editForm.formState.errors.imovelPreco?.message}>
                        <input {...editForm.register('imovelPreco')} type="number" step="0.01" className={inp} />
                    </F2>
                    <F2 label="ID Funcionário" error={editForm.formState.errors.imovelIdFuncionario?.message}>
                        <input {...editForm.register('imovelIdFuncionario')} type="number" className={inp} />
                    </F2>
                    <F2 label="ID Tipo Imóvel" error={editForm.formState.errors.imovelIdTipoImovel?.message}>
                        <input {...editForm.register('imovelIdTipoImovel')} type="number" className={inp} />
                    </F2>
                    <F2 label="Estado">
                        <label className="flex items-center gap-2 cursor-pointer mt-1">
                            <input {...editForm.register('imovelEstado')} type="checkbox" className="w-4 h-4 accent-blue-600" />
                            <span className="text-sm text-gray-600">Disponível</span>
                        </label>
                    </F2>
                    <div className="col-span-2 flex gap-3 pt-2">
                        <button type="button" onClick={() => setEditItem(null)} className={cancelBtn}>Cancelar</button>
                        <button type="submit" disabled={submitting} className={saveBtn}>{submitting ? 'A guardar...' : 'Guardar'}</button>
                    </div>
                </form>
            </Modal>

            <ConfirmDialog open={!!deleteId} title="Remover Imóvel" message="Tem a certeza que pretende remover este imóvel?" onConfirm={handleDelete} onCancel={() => setDeleteId(null)} loading={deleting} />
        </div>
    )
}

function F2({ label, error, children, full }: { label: string; error?: string; children: React.ReactNode; full?: boolean }) {
    return (
        <div className={full ? 'col-span-2' : ''}>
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
