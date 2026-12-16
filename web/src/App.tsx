import { MotionConfig } from 'framer-motion'
import { HashRouter, Navigate, Route, Routes } from 'react-router-dom'
import { ProtectedRoute } from './components/ProtectedRoute'
import { Shell } from './components/Shell'
import { LoginPage } from './pages/Login'
import { DefaultHome } from './pages/DefaultHome'
import { FeaturePage } from './pages/FeaturePage'
import { ReportsPage } from './pages/Reports'

export default function App() {
  return (
    <HashRouter>
      <MotionConfig reducedMotion="user">
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route element={<ProtectedRoute />}>
          <Route element={<Shell />}>
            <Route index element={<DefaultHome />} />
            <Route path="/f/:featureId" element={<FeaturePage />} />
            <Route path="/reports/:name" element={<ReportsPage />} />
          </Route>
        </Route>
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
      </MotionConfig>
    </HashRouter>
  )
}
