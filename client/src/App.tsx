import { BrowserRouter, Route, Routes } from 'react-router'
import AppLayout from './layouts/AppLayout'
import Dashboard from './pages/Dashboard'
import NotFound from './pages/NotFound'
import Placeholder from './pages/Placeholder'
import Projects from './pages/Projects'
import ToastProvider from './components/toast/ToastProvider'

export default function App() {
  return (
    <ToastProvider>
      <BrowserRouter>
        <Routes>
          <Route element={<AppLayout />}>
            <Route index element={<Dashboard />} />
            <Route path="quotes" element={<Placeholder title="Quotes" />} />
            <Route path="invoices" element={<Placeholder title="Invoices" />} />
            <Route path="projects" element={<Projects />} />
            <Route path="*" element={<NotFound />} />
          </Route>
        </Routes>
      </BrowserRouter>
    </ToastProvider>
  )
}
