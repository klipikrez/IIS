import { useEffect, useState } from 'react'
import { Line } from 'react-chartjs-2'
import {
  Chart as ChartJS,
  Tooltip,
  Legend,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
} from 'chart.js'
import { RefreshCw } from 'lucide-react'
import type { PrijavePoDanu } from '../models'
import { getPrijavePoDanu } from '../api/service'

ChartJS.register(Tooltip, Legend, CategoryScale, LinearScale, PointElement, LineElement)

export function PrijavePoDanuCard() {
  const [data, setData] = useState<PrijavePoDanu[] | null>(null)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)

  async function fetchData() {
    setLoading(true)
    setError(null)
    try {
      const res = await getPrijavePoDanu()
      setData(res)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Greška pri učitavanju podataka')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    fetchData()
  }, [])

  // Backend čuva datum kao tekst, pa redove sortiramo po ID-ju (redosled upisa = hronološki redosled)
  const sorted = [...(data ?? [])].sort((a, b) => a.id - b.id)
  const labels = sorted.map((x) => x.datum)
  const values = sorted.map((x) => x.brojPrijava)

  const lineData = {
    labels,
    datasets: [
      {
        label: 'Prijave po danu',
        data: values,
        fill: false,
        borderColor: '#3b82f6',
        backgroundColor: '#3b82f6',
        tension: 0.2,
        pointRadius: 3,
      },
    ],
  }

  const lineOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { position: 'top' as const },
      tooltip: { enabled: true },
    },
    scales: {
      x: { title: { display: true, text: 'Datum' } },
      y: {
        title: { display: true, text: 'Broj prijava' },
        beginAtZero: true,
        ticks: { precision: 0 },
      },
    },
  }

  return (
    <section className="rounded-2xl bg-white/30 backdrop-blur-xl shadow-xl border border-white/40 p-5">
      <div className="flex items-center justify-between mb-3">
        <h2 className="text-lg font-medium">Prijave po danu</h2>
        <button
          onClick={fetchData}
          disabled={loading}
          className="px-3 py-1.5 rounded-xl bg-blue-600 text-white shadow-sm hover:bg-blue-500 disabled:opacity-60 inline-flex items-center gap-2 text-sm"
        >
          <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} aria-hidden="true" />
          {loading ? 'Osvežavanje' : 'Osveži'}
        </button>
      </div>

      {error && (
        <div className="mb-2 rounded border border-red-200 bg-red-50 text-red-700 px-3 py-1 text-sm">{error}</div>
      )}

      {!data ? (
        !error && (
          <div className="flex items-center gap-2 text-slate-600 text-sm">
            <span className="inline-block h-4 w-4 border-2 border-slate-400 border-t-transparent rounded-full animate-spin" aria-label="Loading" />
            Učitavanje…
          </div>
        )
      ) : sorted.length === 0 ? (
        <p className="text-sm text-slate-600">Još nema prijava.</p>
      ) : (
        <div className="w-full max-w-2xl h-56 mx-auto">
          <Line data={lineData} options={lineOptions} />
        </div>
      )}
    </section>
  )
}
