"use client";

import { useState } from 'react';
import { useRouter } from 'next/navigation'; // Changed from next/router
import api from '@/lib/api';

export default function Login() {
    const router = useRouter();
    const [username, setUsername] = useState('admin@tenant-a.com');
    const [password, setPassword] = useState('password');
    const [tenantId, setTenantId] = useState('tenant-a');
    const [error, setError] = useState('');

    const handleLogin = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');

        // Set tenant ID first as it's needed for the login request header
        localStorage.setItem('tenantId', tenantId);

        try {
            const res = await api.post('/auth/login', { username, password });
            const { token } = res.data;

            localStorage.setItem('token', token);
            router.push('/');
        } catch (err: any) {
            console.error(err);
            setError('Login failed. Check credentials or tenant.');
        }
    };

    return (
        <div className="min-h-screen flex items-center justify-center bg-gray-100">
            <div className="bg-white p-8 rounded shadow-md w-96">
                <h1 className="text-2xl font-bold mb-4">Clinic POS Login</h1>

                {error && <div className="text-red-500 mb-4">{error}</div>}

                <form onSubmit={handleLogin}>
                    <div className="mb-4">
                        <label className="block text-sm font-medium mb-1">Tenant ID</label>
                        <select
                            className="w-full border p-2 rounded"
                            value={tenantId}
                            onChange={e => setTenantId(e.target.value)}
                        >
                            <option value="tenant-a">Tenant A (Default)</option>
                            <option value="tenant-b">Tenant B</option>
                        </select>
                    </div>

                    <div className="mb-4">
                        <label className="block text-sm font-medium mb-1">Username</label>
                        <input
                            type="text"
                            className="w-full border p-2 rounded"
                            value={username}
                            onChange={e => setUsername(e.target.value)}
                        />
                    </div>

                    <div className="mb-6">
                        <label className="block text-sm font-medium mb-1">Password</label>
                        <input
                            type="password"
                            className="w-full border p-2 rounded"
                            value={password}
                            onChange={e => setPassword(e.target.value)}
                        />
                    </div>

                    <button
                        type="submit"
                        className="w-full bg-blue-600 text-white py-2 rounded hover:bg-blue-700"
                    >
                        Login
                    </button>
                </form>
            </div>
        </div>
    );
}
