"use client";

import { useState } from 'react';
import api from '@/lib/api';
import { useRouter } from 'next/navigation';

export default function CreatePatientForm() {
    const router = useRouter();
    const [form, setForm] = useState({ firstName: '', lastName: '', phoneNumber: '' });
    const [error, setError] = useState('');
    const [success, setSuccess] = useState('');

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');
        setSuccess('');

        try {
            await api.post('/patients', form);
            setSuccess('Patient created!');
            setForm({ firstName: '', lastName: '', phoneNumber: '' });
            // Ideally trigger refresh of list
            window.location.reload();
        } catch (err: any) {
            setError(err.response?.data?.message || 'Failed to create patient');
        }
    };

    return (
        <div className="p-4 border rounded bg-white mt-4">
            <h2 className="text-xl font-bold mb-4">Add Patient</h2>
            {error && <div className="text-red-500 mb-2">{error}</div>}
            {success && <div className="text-green-500 mb-2">{success}</div>}
            <form onSubmit={handleSubmit} className="flex flex-col gap-4">
                <input
                    placeholder="First Name"
                    value={form.firstName}
                    onChange={e => setForm({ ...form, firstName: e.target.value })}
                    className="border p-2 rounded"
                    required
                />
                <input
                    placeholder="Last Name"
                    value={form.lastName}
                    onChange={e => setForm({ ...form, lastName: e.target.value })}
                    className="border p-2 rounded"
                    required
                />
                <input
                    placeholder="Phone Number"
                    value={form.phoneNumber}
                    onChange={e => setForm({ ...form, phoneNumber: e.target.value })}
                    className="border p-2 rounded"
                    required
                />
                <button type="submit" className="bg-blue-500 text-white p-2 rounded hover:bg-blue-600">
                    Create
                </button>
            </form>
        </div>
    );
}
