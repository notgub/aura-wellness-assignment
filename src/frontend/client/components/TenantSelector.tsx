"use client";

import { useState, useEffect } from 'react';

export default function TenantSelector() {
    const [tenantId, setTenantId] = useState('');

    useEffect(() => {
        const stored = localStorage.getItem('tenantId');
        if (stored) setTenantId(stored);
    }, []);

    const handleLogout = () => {
        localStorage.removeItem('token');
        localStorage.removeItem('tenantId');
        window.location.href = '/login';
    };

    return (
        <div className="p-4 bg-gray-100 border-b flex justify-between items-center">
            <div className="flex items-center gap-2">
                <span className="font-bold">Current Tenant:</span>
                <span className="bg-blue-100 text-blue-800 px-2 py-1 rounded text-sm uppercase">
                    {tenantId || 'None'}
                </span>
            </div>

            <button
                onClick={handleLogout}
                className="text-red-600 hover:text-red-800 text-sm font-medium"
            >
                Logout
            </button>
        </div>
    );
}
