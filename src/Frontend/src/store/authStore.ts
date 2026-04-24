import { create } from 'zustand'
import Cookies from 'js-cookie'
import type { AuthUser } from '../types'

interface AuthState {
    user: AuthUser | null
    setUser: (user: AuthUser) => void
    logout: () => void
}

const restoreUser = (): AuthUser | null => {
    try {
        const raw = Cookies.get('pa_user')
        return raw ? (JSON.parse(raw) as AuthUser) : null
    } catch {
        return null
    }
}

export const useAuthStore = create<AuthState>((set) => ({
    user: restoreUser(),

    setUser: (user) => {
        Cookies.set('pa_token', user.token, { expires: 1, sameSite: 'Strict' })
        Cookies.set('pa_user', JSON.stringify(user), { expires: 1, sameSite: 'Strict' })
        set({ user })
    },

    logout: () => {
        Cookies.remove('pa_token')
        Cookies.remove('pa_user')
        set({ user: null })
    },
}))
