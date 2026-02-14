"use client";

import { useEffect, useState } from 'react';
import api from '@/lib/api';
import { Patient } from '@/types';

export default function PatientList() {
    const [patients, setPatients] = useState<Patient[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');

    useEffect(() => {
        fetchPatients();
    }, []);

    const fetchPatients = async () => {
        try {
            const res = await api.get<Patient[]>('/patients');
            setPatients(res.data);
        } catch (err) {
            setError('Failed to load patients. ensure backend is running.');
            console.error(err);
        } finally {
            setLoading(false);
        }
    };

    if (loading) return <div>Loading...</div>;
    if (error) return <div className="text-red-500">{error}</div>;

    return (
        <div className="mt-4">
            <h2 className="text-xl font-bold mb-2">Patients</h2>
            <table className="min-w-full bg-white border">
                <thead>
                    <tr>
                        <th className="py-2 px-4 border">Name</th>
                        <th className="py-2 px-4 border">Phone</th>
                        <th className="py-2 px-4 border">Created At</th>
                    </tr>
                </thead>
                <tbody>
                    {patients.length === 0 ? (
                        <tr><td colSpan={3} className="p-4 text-center">No patients found for this tenant.</td></tr>
                    ) : (
                        patients.map(p => (
                            <tr key={p.id}>
                                <td className="py-2 px-4 border">{p.firstName} {p.lastName}</td>
                                <td className="py-2 px-4 border">{p.phoneNumber}</td>
                                <td className="py-2 px-4 border">{new Date(p.createdAt).toLocaleString()}</td>
                            </tr>
                        ))
                    )}
                </tbody>
            </table>
        </div>
    );
}
