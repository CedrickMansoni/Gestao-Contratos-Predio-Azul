import axios from 'axios'
import Cookies from 'js-cookie'

const client = axios.create({
    baseURL: '/api',
    headers: { 'Content-Type': 'application/json' },
})

client.interceptors.request.use((config) => {
    const token = Cookies.get('pa_token')
    if (token) config.headers.Authorization = `Bearer ${token}`
    return config
})

client.interceptors.response.use(
    (res) => res,
    (error) => {
        if (error.response?.status === 401) {
            Cookies.remove('pa_token')
            Cookies.remove('pa_user')
            window.location.href = '/login'
        }
        return Promise.reject(error)
    },
)

export default client
