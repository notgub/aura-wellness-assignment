import TenantSelector from '@/components/TenantSelector';
import PatientList from '@/components/PatientList';
import CreatePatientForm from '@/components/CreatePatientForm';

export default function Home() {
  return (
    <main className="min-h-screen bg-gray-50">
      <TenantSelector />

      <div className="container mx-auto p-4 flex flex-col md:flex-row gap-8">
        <div className="w-full md:w-1/3">
          <CreatePatientForm />
        </div>
        <div className="w-full md:w-2/3">
          <PatientList />
        </div>
      </div>
    </main>
  );
}
