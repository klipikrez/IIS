import { createFileRoute } from '@tanstack/react-router'
import { PrijavePoDrzaviCard } from '../components/PrijavePoDrzaviCard'
import { PrijavePoDanuCard } from '../components/PrijavePoDanuCard'

export const Route = createFileRoute('/')({
  component: App,
})

function App() {
  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 to-slate-200 text-slate-900 p-6">
      <div className="max-w-7xl mx-auto">
        <div className="flex items-center justify-between mb-6">
          <div>
            <h1 className="text-2xl font-semibold tracking-tight">Izveštaji</h1>
            <p className="text-sm text-slate-600">Pregled prijava po državi i po danu</p>
          </div>
        </div>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
          <PrijavePoDrzaviCard />
          <PrijavePoDanuCard />
        </div>
      </div>
    </div>
  )
}
