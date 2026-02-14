"use client";

import { useState, useEffect } from 'react';

export default function TenantSelector() {
    const [tenantId, setTenantId] = useState('tenant-a');

    useEffect(() => {
        const stored = localStorage.getItem('tenantId');
        if (stored) setTenantId(stored);
    }, []);

    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        const val = e.target.value;
        setTenantId(val);
        localStorage.setItem('tenantId', val);
        // Reload to refresh data with new tenant
        window.location.reload();
    };

    return (
        <div className="p-4 bg-gray-100 border-b flex items-center gap-4">
            <label className="font-bold">Current Tenant (Simulation):</label>
            <input
                type="text"
                value={tenantId}
                onChange={handleChange}
                className="border p-2 rounded"
            />
            <span className="text-sm text-gray-500">Change simulates switching tenants (e.g. tenant-a, tenant-b)</span>
        </div>
    );
}
