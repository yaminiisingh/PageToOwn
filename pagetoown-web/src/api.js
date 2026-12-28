export function authFetch(url, options = {})
{
    const token = localStorage.getItem('token');
    return fetch(url, {
        ...options,
        headers: {
            ...options.headers,
            'Authorization': `Bearer ${token}`,
        },
    });
}

export function isAdmin()
{
    const token = localStorage.getItem('token');
    if (!token) return false;
    const payload = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
    return JSON.parse(atob(payload)).role === 'Admin';
}