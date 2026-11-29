import { useEffect, useState } from 'react'
import { Pie } from 'react-chartjs-2'
import { Chart as ChartJS, ArcElement, Tooltip, Legend } from 'chart.js'
import type { TooltipItem } from 'chart.js'
import { RefreshCw } from 'lucide-react'
import type { PrijavePoDrzavi } from '../models'
import { getPrijavePoDrzavi } from '../api/service'

// Chart.js je modularan - registrujemo samo delove koji su potrebni za pie chart
ChartJS.register(ArcElement, Tooltip, Legend)

export function PrijavePoDrzaviCard() {
  const [data, setData] = useState<PrijavePoDrzavi[] | null>(null)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)

  async function fetchData() {
    setLoading(true)
    setError(null)
    try {
      const res = await getPrijavePoDrzavi()
      setData(res)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Greška pri učitavanju podataka')
    } finally {
      setLoading(false)
    }
  }

  // useEffect sa praznim nizom zavisnosti -> podaci se učitavaju jednom, kada se kartica prikaže
  useEffect(() => {
    fetchData()
  }, [])

  // Obrada rezultata: izbacujemo države sa 0 prijava (npr. posle poništavanja) i sortiramo opadajuće
  const rows = (data ?? [])
    .filter((x) => x.brojPrijava > 0)
    .sort((a, b) => b.brojPrijava - a.brojPrijava)
  const ukupno = rows.reduce((sum, x) => sum + x.brojPrijava, 0)

  const labels = rows.map((x) => x.drzava || 'N/A')
  const values = rows.map((x) => x.brojPrijava)
  const colors = labels.map((_, i) => `hsl(${(i * 57) % 360} 70% 55%)`)

  const pieData = {
    labels,
    datasets: [
      {
        label: 'Broj prijava',
        data: values,
        backgroundColor: colors,
        borderColor: '#ffffff',
        borderWidth: 1,
      },
    ],
  }

  const pieOptions = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { position: 'top' as const },
      tooltip: {
        callbacks: {
          // u tooltip-u prikazujemo i procenat: "Srbija: 5 (50%)"
          label: (item: TooltipItem<'pie'>) => {
            const value = item.raw as number
            const procenat = ukupno > 0 ? Math.round((value / ukupno) * 100) : 0
            return `${item.label}: ${value} (${procenat}%)`
          },
        },
      },
    },
  }

  return (
    <section className="rounded-2xl bg-white/30 backdrop-blur-xl shadow-xl border border-white/40 p-5">
      <div className="flex items-center justify-between mb-3">
        <div>
          <h2 className="text-lg font-medium">Prijave po državi</h2>
          {data && <p className="text-sm text-slate-600">Ukupno: {ukupno}</p>}
        </div>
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
      ) : rows.length === 0 ? (
        <p className="text-sm text-slate-600">Još nema prijava.</p>
      ) : (
        <div className="w-full max-w-xl h-56 mx-auto">
          <Pie data={pieData} options={pieOptions} />
        </div>
      )}
    </section>
  )
}
