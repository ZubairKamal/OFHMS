import { useQuery } from '@tanstack/react-query'
import {
  ArrowLeftRight,
  BarChart3,
  Bell,
  Building2,
  CalendarCheck,
  ChevronDown,
  Circle,
  ClipboardList,
  DollarSign,
  FileBarChart,
  FileText,
  FolderKanban,
  LayoutDashboard,
  LayoutGrid,
  Landmark,
  LogOut,
  Menu,
  Moon,
  Package,
  Search,
  Settings,
  ShoppingCart,
  Sun,
  Truck,
  User,
  Users,
  Wallet,
  X,
  type LucideIcon,
} from 'lucide-react'
import { AnimatePresence, motion } from 'framer-motion'
import { useEffect, useMemo, useRef, useState } from 'react'
import { Link, NavLink, Outlet, useLocation, useNavigate } from 'react-router-dom'
import { api, type ApiResult } from '../lib/api'
import { useAuth } from '../lib/auth'
import { FEATURE_NAMES } from '../lib/registry'
import {
  Dialog,
  DialogContent,
  DialogTitle,
} from './ui/dialog'
import { cn } from '../lib/utils'

interface Module {
  moduleId: number
  name: string
}

interface ModulesData {
  modules: Module[]
  defaultModuleId: number | null
}

interface FeatureItem {
  kind: 'item'
  name: string
  featureId: number
  legacyValue: string
  controlName: string | null
}

interface FeatureGroup {
  kind: 'group'
  name: string
  children: FeatureItem[]
}

type FeatureNode = FeatureItem | FeatureGroup

interface FeaturesData {
  nodes: FeatureNode[]
  defaultFeatureId: number | null
  defaultControlName: string | null
}

// ---- Icon lookups (name → icon; never assumes which modules/features exist) ----

const MODULE_ICON_RULES: [RegExp, LucideIcon][] = [
  [/dashboard|home/i, LayoutDashboard],
  [/production|manufactur|print/i, FolderKanban],
  [/transaction|sales|purchase|order/i, ArrowLeftRight],
  [/account|finance|account/i, Landmark],
  [/store|inventor|material|stock/i, Package],
  [/hr|human|payroll|attendance|employee/i, Users],
  [/report|analytic|business intel/i, BarChart3],
  [/admin|setup|master|system|config/i, Settings],
  [/customer|client/i, User],
  [/supplier|vendor/i, Truck],
  [/purchase/i, ShoppingCart],
  [/billing|invoice|payment/i, DollarSign],
]

function moduleIcon(name: string): LucideIcon {
  for (const [re, icon] of MODULE_ICON_RULES) if (re.test(name)) return icon
  return LayoutGrid
}

const FEATURE_ICON_RULES: [RegExp, LucideIcon][] = [
  [/department|branch|division/i, Building2],
  [/user|employee|staff|operator/i, Users],
  [/account|ledger|head|chart/i, Landmark],
  [/item|product|material|spare|stock/i, Package],
  [/customer|client/i, User],
  [/supplier|vendor/i, Truck],
  [/challan|delivery|dispatch/i, Truck],
  [/invoice|bill|receipt|payment/i, DollarSign],
  [/report|analytic/i, FileBarChart],
  [/job|work\s?order|production/i, FolderKanban],
  [/attendance/i, CalendarCheck],
  [/salary|payroll|wage/i, Wallet],
  [/document|register|list|entry/i, ClipboardList],
  [/file|import|export/i, FileText],
  [/setting|config|parameter|lookup|combo/i, Settings],
]

function featureIcon(name: string): LucideIcon {
  for (const [re, icon] of FEATURE_ICON_RULES) if (re.test(name)) return icon
  return Circle
}

// ---- Data hooks (unchanged API contract) ----

function useModules() {
  return useQuery({
    queryKey: ['menu', 'modules'],
    queryFn: async () => {
      const res = await api.get<ApiResult<ModulesData>>('/menu/modules')
      return res.data.data ?? { modules: [], defaultModuleId: null }
    },
  })
}

function useFeatures(moduleId: number | null) {
  return useQuery({
    queryKey: ['menu', 'features', moduleId],
    enabled: moduleId != null,
    queryFn: async () => {
      const res = await api.get<ApiResult<FeaturesData>>(
        `/menu/features?moduleId=${moduleId}`,
      )
      return res.data.data ?? { nodes: [], defaultFeatureId: null, defaultControlName: null }
    },
  })
}

/** Curved blue/magenta swoosh along the bottom of the navy bands. */
function NavySwoosh({ className }: { className?: string }) {
  return (
    <svg
      className={cn('pointer-events-none absolute inset-x-0 bottom-0 h-14 w-full', className)}
      viewBox="0 0 400 64"
      preserveAspectRatio="none"
      aria-hidden="true"
    >
      <path
        d="M0 44 C 90 12, 170 12, 250 34 C 310 49, 360 44, 400 26 L400 64 L0 64 Z"
        fill="rgba(20,120,240,0.28)"
      />
      <path
        d="M0 52 C 110 26, 210 26, 300 46 C 350 57, 380 52, 400 40 L400 64 L0 64 Z"
        fill="rgba(212,18,110,0.22)"
      />
    </svg>
  )
}

function itemLabel(n: FeatureItem) {
  return n.name || FEATURE_NAMES[n.featureId] || `Feature ${n.featureId}`
}

/** Flatten the feature tree into searchable rows (group name kept for context). */
interface SearchHit {
  featureId: number
  label: string
  group: string | null
}

function flattenNodes(nodes: FeatureNode[]): SearchHit[] {
  const out: SearchHit[] = []
  for (const n of nodes) {
    if (n.kind === 'item') {
      out.push({ featureId: n.featureId, label: itemLabel(n), group: null })
    } else {
      for (const c of n.children) {
        out.push({ featureId: c.featureId, label: itemLabel(c), group: n.name })
      }
    }
  }
  return out
}

/** Collect every item in the tree (used to find the pinned System Settings). */
function allItems(nodes: FeatureNode[]): FeatureItem[] {
  return nodes.flatMap((n) => (n.kind === 'item' ? [n] : n.children))
}

function FeatureItemLink({
  node,
  onNavigate,
  pillScope = 'desktop',
}: {
  node: FeatureItem
  onNavigate: () => void
  pillScope?: string
}) {
  const Icon = featureIcon(itemLabel(node))
  return (
    <NavLink
      to={`/f/${node.featureId}`}
      onClick={onNavigate}
      className="relative block rounded-[var(--vp-radius-control)] transition-colors"
    >
      {({ isActive }) => (
        <>
          {isActive && (
            <motion.span
              layoutId={`nav-active-pill-${pillScope}`}
              transition={{ type: 'spring', bounce: 0.15, duration: 0.45 }}
              className="absolute inset-0 rounded-[var(--vp-radius-control)] bg-vp-grad shadow-sm"
              aria-hidden="true"
            />
          )}
          <span
            className={cn(
              'relative z-10 flex w-full items-center gap-2.5 rounded-[var(--vp-radius-control)] px-3 py-2 text-[13px]',
              isActive
                ? 'font-semibold text-white'
                : 'text-[var(--vp-navy-muted)] transition-colors hover:bg-white/10 hover:text-white',
            )}
          >
            <Icon className="h-4 w-4 shrink-0 text-current opacity-80" />
            <span className="truncate">{itemLabel(node)}</span>
          </span>
        </>
      )}
    </NavLink>
  )
}

function FeatureGroupBlock({
  node,
  onNavigate,
  pillScope = 'desktop',
}: {
  node: FeatureGroup
  onNavigate: () => void
  pillScope?: string
}) {
  // Groups are expandable and expanded by default (legacy tree behaviour).
  const [open, setOpen] = useState(true)
  return (
    <div className="mt-2">
      <button
        type="button"
        onClick={() => setOpen((v) => !v)}
        className="flex w-full items-center gap-1.5 rounded-[var(--vp-radius-control)] px-3 py-1 text-[10px] font-bold uppercase tracking-[0.14em] text-[var(--vp-navy-muted)] transition-colors hover:text-white"
      >
        <ChevronDown
          className={cn('h-3 w-3 transition-transform duration-200', !open && '-rotate-90')}
        />
        {node.name}
      </button>
      <AnimatePresence initial={false}>
        {open && (
          <motion.div
            initial={{ height: 0, opacity: 0 }}
            animate={{ height: 'auto', opacity: 1 }}
            exit={{ height: 0, opacity: 0 }}
            transition={{ duration: 0.2, ease: 'easeInOut' }}
            className="overflow-hidden"
          >
            <div className="ml-2 mt-0.5 space-y-0.5 border-l border-white/10 pl-2">
              {node.children.map((c, i) => (
                <FeatureItemLink
                  key={c.featureId ?? i}
                  node={c}
                  onNavigate={onNavigate}
                  pillScope={pillScope}
                />
              ))}
            </div>
          </motion.div>
        )}
      </AnimatePresence>
    </div>
  )
}

function TreeNode({
  node,
  onNavigate,
  pillScope = 'desktop',
}: {
  node: FeatureNode
  onNavigate: () => void
  pillScope?: string
}) {
  return node.kind === 'group' ? (
    <FeatureGroupBlock node={node} onNavigate={onNavigate} pillScope={pillScope} />
  ) : (
    <FeatureItemLink node={node} onNavigate={onNavigate} pillScope={pillScope} />
  )
}

const APP_VERSION = '1.0.0'

export function Shell() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const modules = useModules()

  const list = modules.data?.modules ?? []
  const [selectedModule, setSelectedModule] = useState<number | null>(null)
  const moduleId =
    selectedModule ?? modules.data?.defaultModuleId ?? list[0]?.moduleId ?? null

  const features = useFeatures(moduleId)
  const [drawerOpen, setDrawerOpen] = useState(false)
  const [pendingNav, setPendingNav] = useState<number | null>(null)
  const [searchOpen, setSearchOpen] = useState(false)
  const [searchQuery, setSearchQuery] = useState('')
  const [userMenuOpen, setUserMenuOpen] = useState(false)
  const [dark, setDark] = useState(
    () => document.documentElement.dataset.theme === 'dark',
  )

  function toggleTheme() {
    setDark((d) => {
      const next = !d
      if (next) {
        document.documentElement.dataset.theme = 'dark'
        localStorage.setItem('vp-theme', 'dark')
      } else {
        delete document.documentElement.dataset.theme
        localStorage.removeItem('vp-theme')
      }
      return next
    })
  }
  const userMenuRef = useRef<HTMLDivElement>(null)
  const drawerRef = useRef<HTMLElement>(null)

  // Close the user menu on outside click / Escape.
  useEffect(() => {
    if (!userMenuOpen) return
    function onDocClick(e: MouseEvent) {
      if (userMenuRef.current && !userMenuRef.current.contains(e.target as Node)) {
        setUserMenuOpen(false)
      }
    }
    function onKey(e: KeyboardEvent) {
      if (e.key === 'Escape') setUserMenuOpen(false)
    }
    document.addEventListener('mousedown', onDocClick)
    document.addEventListener('keydown', onKey)
    return () => {
      document.removeEventListener('mousedown', onDocClick)
      document.removeEventListener('keydown', onKey)
    }
  }, [userMenuOpen])

  // Mobile drawer: Esc closes, Tab is trapped inside the drawer.
  useEffect(() => {
    if (!drawerOpen) return
    const drawer = drawerRef.current
    function onKey(e: KeyboardEvent) {
      if (e.key === 'Escape') {
        setDrawerOpen(false)
        return
      }
      if (e.key !== 'Tab' || !drawer) return
      const focusables = drawer.querySelectorAll<HTMLElement>(
        'a[href], button:not([disabled]), input, select, textarea, [tabindex]:not([tabindex="-1"])',
      )
      if (focusables.length === 0) return
      const first = focusables[0]
      const last = focusables[focusables.length - 1]
      if (e.shiftKey && document.activeElement === first) {
        e.preventDefault()
        last.focus()
      } else if (!e.shiftKey && document.activeElement === last) {
        e.preventDefault()
        first.focus()
      }
    }
    document.addEventListener('keydown', onKey)
    // Move focus into the drawer for keyboard users.
    drawer?.querySelector<HTMLElement>('button, a[href]')?.focus()
    return () => document.removeEventListener('keydown', onKey)
  }, [drawerOpen])

  // Legacy behaviour: clicking a module loads its features and opens the
  // first feature once they arrive.
  function selectModule(id: number) {
    setSelectedModule(id)
    setPendingNav(id)
    setDrawerOpen(false)
  }

  useEffect(() => {
    if (pendingNav == null || pendingNav !== moduleId) return
    const data = features.data
    if (!data) return
    const firstItem =
      data.nodes.find((n): n is FeatureItem => n.kind === 'item') ??
      data.nodes
        .filter((n): n is FeatureGroup => n.kind === 'group')
        .flatMap((g) => g.children)[0]
    const target = firstItem?.featureId ?? data.defaultFeatureId
    if (target != null) navigate(`/f/${target}`, { replace: true })
    setPendingNav(null)
  }, [features.data, pendingNav, moduleId, navigate])

  const nodes = features.data?.nodes ?? []

  // Search popup results: every feature in the active module, filtered live.
  const searchHits = useMemo(() => {
    const q = searchQuery.trim().toLowerCase()
    const all = flattenNodes(nodes)
    if (!q) return all.slice(0, 12)
    return all
      .filter(
        (h) =>
          h.label.toLowerCase().includes(q) ||
          String(h.featureId).includes(q) ||
          (h.group ?? '').toLowerCase().includes(q),
      )
      .slice(0, 30)
  }, [nodes, searchQuery])

  // Ctrl+K / Cmd+K opens the search popup.
  useEffect(() => {
    function onKey(e: KeyboardEvent) {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault()
        setSearchOpen(true)
      }
    }
    document.addEventListener('keydown', onKey)
    return () => document.removeEventListener('keydown', onKey)
  }, [])

  function goToFeature(featureId: number) {
    setSearchOpen(false)
    setSearchQuery('')
    navigate(`/f/${featureId}`)
  }

  // "System Settings" pinned at the bottom — only rendered when the feature
  // tree actually contains it (i.e. the user holds the privilege).
  const pinnedSettings = useMemo(() => {
    const hit = allItems(features.data?.nodes ?? []).find((n) =>
      /system settings/i.test(itemLabel(n)),
    )
    return hit ?? null
  }, [features.data?.nodes])

  // Breadcrumb: Module > Group > Feature for the current /f/:id.
  const breadcrumb = useMemo(() => {
    const m = location.pathname.match(/\/f\/(\d+)/)
    if (!m || !features.data?.nodes) return null
    const id = Number(m[1])
    const moduleName = list.find((x) => x.moduleId === moduleId)?.name ?? ''
    for (const n of features.data.nodes) {
      if (n.kind === 'item' && n.featureId === id) {
        return {
          module: moduleName,
          group: null as string | null,
          feature: itemLabel(n),
        }
      }
      if (n.kind === 'group') {
        const hit = n.children.find((c) => c.featureId === id)
        if (hit) {
          return {
            module: moduleName,
            group: n.name,
            feature: itemLabel(hit),
          }
        }
      }
    }
    return {
      module: moduleName,
      group: null,
      feature: FEATURE_NAMES[id] ?? `Feature ${id}`,
    }
  }, [location.pathname, features.data?.nodes, list, moduleId])

  async function onLogout() {
    await logout()
    navigate('/login', { replace: true })
  }

  const closeDrawer = () => setDrawerOpen(false)
  const activeModuleName = list.find((m) => m.moduleId === moduleId)?.name ?? 'Features'
  const ActiveModuleIcon =
    moduleId != null ? moduleIcon(activeModuleName) : LayoutGrid

  const sidebarBody = (pillScope: string) => (
    <div className="relative flex h-full flex-col bg-[image:var(--vp-navy-gradient)] text-[var(--vp-navy-ink)]">
      <NavySwoosh />
      {/* Module title */}
      <div className="relative flex items-center gap-2 px-5 pb-3 pt-6 text-[10px] font-bold uppercase tracking-[0.16em] text-[var(--vp-navy-muted)]">
        <ActiveModuleIcon className="h-3.5 w-3.5" />
        {activeModuleName}
      </div>
      {/* Feature tree */}
      <nav className="relative flex-1 overflow-y-auto px-3 pb-4">
        {nodes.map((n, i) => (
          <TreeNode key={i} node={n} onNavigate={closeDrawer} pillScope={pillScope} />
        ))}
        {features.isLoading && (
          <div className="px-3 py-2 text-xs text-[var(--vp-navy-muted)]">Loading…</div>
        )}
        {!features.isLoading && nodes.length === 0 && (
          <div className="px-3 py-2 text-xs text-[var(--vp-navy-muted)]">
            No matching features
          </div>
        )}
      </nav>

      {/* Pinned System Settings (only when present in the privileged tree) */}
      {pinnedSettings && (
        <div className="relative border-t border-white/10 px-3 py-2">
          <FeatureItemLink node={pinnedSettings} onNavigate={closeDrawer} pillScope={pillScope} />
        </div>
      )}
    </div>
  )

  return (
    <div className="flex h-full flex-col">
      {/* ===== Header: 72px, white 85% translucent ===== */}
      <header className="flex h-[72px] shrink-0 items-center gap-4 border-b border-vp-line bg-white/85 px-4 backdrop-blur-md sm:px-6">
        <button
          className="rounded-[var(--vp-radius-control)] p-2 text-vp-ink hover:bg-vp-blue/10 lg:hidden"
          onClick={() => setDrawerOpen(true)}
          aria-label="Open modules"
        >
          <Menu className="h-5 w-5" />
        </button>

        <Link to="/" className="flex shrink-0 items-center gap-2.5">
          <img
            src={`${import.meta.env.BASE_URL}vp-logo.png`}
            alt="Vision Print"
            className="h-10 w-10 rounded-[var(--vp-radius-control)] shadow-sm"
          />
          <span className="hidden leading-tight sm:block">
            <span className="block bg-vp-grad bg-clip-text text-[15px] font-extrabold tracking-wide text-transparent">
              VISION PRINT
            </span>
            <span className="block text-[10px] font-medium text-vp-muted">
              Printing &amp; Packaging House
            </span>
          </span>
        </Link>

        <span className="hidden text-[11px] font-medium text-vp-muted xl:block">
          Enterprise Process Management System
        </span>

        {/* Module pills in a rounded white bar — compact, fits without scrolling */}
        <nav
          aria-label="Modules"
          className="ml-2 hidden min-w-0 flex-1 items-center justify-center gap-0.5 overflow-x-auto rounded-[var(--vp-radius-pill)] border border-vp-line bg-white/80 p-1 shadow-sm lg:flex"
        >
          {list.map((m) => {
            const Icon = moduleIcon(m.name)
            return (
              <button
                key={m.moduleId}
                onClick={() => selectModule(m.moduleId)}
                className={cn(
                  'flex shrink-0 items-center gap-1 whitespace-nowrap rounded-[var(--vp-radius-pill)] px-2.5 py-1 text-[11px] font-semibold transition-all duration-200',
                  m.moduleId === moduleId
                    ? 'bg-vp-blue text-white shadow-sm'
                    : 'text-vp-muted hover:bg-vp-blue/10 hover:text-vp-ink',
                )}
              >
                <Icon className="h-3 w-3" />
                {m.name}
              </button>
            )
          })}
        </nav>

        {/* Mobile: horizontal scroll module row */}
        <nav
          aria-label="Modules"
          className="flex min-w-0 flex-1 items-center gap-1.5 overflow-x-auto lg:hidden"
        >
          {list.map((m) => {
            const Icon = moduleIcon(m.name)
            return (
              <button
                key={m.moduleId}
                onClick={() => selectModule(m.moduleId)}
                className={cn(
                  'flex shrink-0 items-center gap-1.5 whitespace-nowrap rounded-[var(--vp-radius-pill)] border px-3 py-1.5 text-[11px] font-semibold transition-colors',
                  m.moduleId === moduleId
                    ? 'border-vp-blue bg-vp-blue text-white'
                    : 'border-vp-line bg-white/80 text-vp-muted',
                )}
              >
                <Icon className="h-3.5 w-3.5" />
                {m.name}
              </button>
            )
          })}
        </nav>

        {/* Search — icon opens a popup (Ctrl+K also works) */}
        <button
          onClick={() => setSearchOpen(true)}
          aria-label="Search features"
          title="Search features (Ctrl+K)"
          className="relative ml-auto rounded-[var(--vp-radius-pill)] p-2.5 text-vp-muted transition-colors hover:bg-vp-blue/10 hover:text-vp-ink"
        >
          <Search className="h-5 w-5" />
        </button>
        <kbd className="ml-1 hidden rounded-md border border-vp-line bg-white/70 px-1.5 py-0.5 text-[10px] font-semibold text-vp-muted lg:block">
          Ctrl K
        </kbd>

        {/* Notifications — red count badge (static until a notifications API exists) */}
        <button
          className="relative rounded-[var(--vp-radius-pill)] p-2.5 text-vp-muted transition-colors hover:bg-vp-blue/10 hover:text-vp-ink"
          aria-label="Notifications (3 unread)"
        >
          <Bell className="h-5 w-5" />
          <span className="absolute -right-0.5 -top-0.5 flex h-4 min-w-4 items-center justify-center rounded-[var(--vp-radius-pill)] bg-vp-danger px-1 text-[9px] font-bold text-white ring-2 ring-white">
            3
          </span>
        </button>

        {/* User menu */}
        <div className="relative" ref={userMenuRef}>
          <button
            onClick={() => setUserMenuOpen((v) => !v)}
            aria-haspopup="menu"
            aria-expanded={userMenuOpen}
            className="flex items-center gap-2.5 rounded-[var(--vp-radius-pill)] border border-vp-line bg-white/80 py-1.5 pl-1.5 pr-3 transition-colors hover:border-vp-blue/40"
          >
            <span className="flex h-8 w-8 items-center justify-center rounded-full bg-vp-grad text-xs font-bold text-white">
              {(user?.userName ?? '?').charAt(0).toUpperCase()}
            </span>
            <span className="hidden text-left leading-tight sm:block">
              <span className="block max-w-[140px] truncate text-[13px] font-semibold text-vp-ink">
                {user?.userName}
              </span>
              <span className="block max-w-[140px] truncate text-[10px] text-vp-muted">
                {user?.serviceName}
              </span>
            </span>
            <ChevronDown
              className={cn(
                'h-4 w-4 text-vp-muted transition-transform duration-200',
                userMenuOpen && 'rotate-180',
              )}
            />
          </button>

          {userMenuOpen && (
            <div
              role="menu"
              className="absolute right-0 top-[calc(100%+8px)] z-50 w-64 rounded-[var(--vp-radius-card)] border border-vp-line bg-white/95 p-2 shadow-[var(--vp-shadow-pop)] backdrop-blur-md"
            >
              <div className="flex items-center gap-3 border-b border-vp-line px-3 py-3">
                <span className="flex h-11 w-11 shrink-0 items-center justify-center rounded-full bg-vp-grad text-base font-bold text-white shadow-sm">
                  {(user?.userName ?? '?').charAt(0).toUpperCase()}
                </span>
                <span className="min-w-0 leading-tight">
                  <span className="block truncate text-sm font-bold text-vp-ink">
                    {user?.userName}
                  </span>
                  <span className="block truncate text-[11px] text-vp-muted">
                    {user?.serviceName}
                  </span>
                  <span className="mt-0.5 inline-flex items-center gap-1 text-[10px] font-medium text-vp-success">
                    <span className="h-1.5 w-1.5 rounded-full bg-vp-success" />
                    Signed in · ID {user?.userId}
                  </span>
                </span>
              </div>
              <button
                role="menuitem"
                onClick={toggleTheme}
                className="mt-1 flex w-full items-center gap-2 rounded-[var(--vp-radius-control)] px-3 py-2 text-sm font-medium text-vp-ink transition-colors hover:bg-vp-blue/10"
              >
                {dark ? <Sun className="h-4 w-4" /> : <Moon className="h-4 w-4" />}
                {dark ? 'Light mode' : 'Dark mode'}
              </button>
              <button
                role="menuitem"
                onClick={onLogout}
                className="mt-1 flex w-full items-center gap-2 rounded-[var(--vp-radius-control)] px-3 py-2 text-sm font-medium text-vp-danger transition-colors hover:bg-vp-danger/10"
              >
                <LogOut className="h-4 w-4" />
                Sign Out
              </button>
            </div>
          )}
        </div>
      </header>

      {/* ===== Search popup (command-palette style) ===== */}
      <Dialog open={searchOpen} onOpenChange={setSearchOpen}>
        <DialogContent className="top-[14%] max-w-xl translate-y-0 gap-0 overflow-hidden p-0">
          <DialogTitle className="sr-only">Search features</DialogTitle>
          <div className="flex items-center gap-2.5 border-b border-vp-line px-4">
            <Search className="h-4 w-4 shrink-0 text-vp-muted" />
            <input
              autoFocus
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              onKeyDown={(e) => {
                if (e.key === 'Enter' && searchHits[0]) goToFeature(searchHits[0].featureId)
              }}
              placeholder={`Search ${activeModuleName} features…`}
              aria-label="Search features"
              className="h-12 w-full bg-transparent text-sm text-vp-ink outline-none placeholder:text-vp-muted"
            />
            <kbd className="rounded-md border border-vp-line px-1.5 py-0.5 text-[10px] font-semibold text-vp-muted">
              ESC
            </kbd>
          </div>
          <div className="max-h-[46vh] overflow-y-auto p-2">
            {searchHits.length === 0 && (
              <p className="px-3 py-6 text-center text-sm text-vp-muted">
                No features match “{searchQuery}”
              </p>
            )}
            {searchHits.map((h) => {
              const Icon = featureIcon(h.label)
              return (
                <button
                  key={h.featureId}
                  onClick={() => goToFeature(h.featureId)}
                  className="flex w-full items-center gap-3 rounded-[var(--vp-radius-control)] px-3 py-2.5 text-left transition-colors hover:bg-vp-blue/10"
                >
                  <span className="flex h-8 w-8 shrink-0 items-center justify-center rounded-[var(--vp-radius-control)] bg-vp-blue/10 text-vp-blue">
                    <Icon className="h-4 w-4" />
                  </span>
                  <span className="min-w-0 flex-1">
                    <span className="block truncate text-sm font-semibold text-vp-ink">
                      {h.label}
                    </span>
                    {h.group && (
                      <span className="block truncate text-[11px] text-vp-muted">
                        {h.group}
                      </span>
                    )}
                  </span>
                  <span className="text-[10px] font-medium text-vp-muted">
                    #{h.featureId}
                  </span>
                </button>
              )
            })}
          </div>
        </DialogContent>
      </Dialog>

      <div className="flex min-h-0 flex-1">
        {/* Sidebar (desktop) */}
        <aside className="hidden w-[230px] shrink-0 lg:block">{sidebarBody('desktop')}</aside>

        {/* Mobile drawer */}
        {drawerOpen && (
          <div className="fixed inset-0 z-40 lg:hidden">
            <div className="absolute inset-0 bg-black/45" onClick={closeDrawer} />
            <aside
              ref={drawerRef}
              className="absolute inset-y-0 left-0 w-80 max-w-[85vw] shadow-2xl"
            >
              <button
                onClick={closeDrawer}
                aria-label="Close menu"
                className="absolute right-3 top-3 z-10 rounded-full bg-white/15 p-1.5 text-white hover:bg-white/25"
              >
                <X className="h-5 w-5" />
              </button>
              {/* Module chips for mobile */}
              <div className="absolute left-3 right-12 top-4 z-10 flex flex-wrap gap-1.5">
                {list.map((m) => {
                  const Icon = moduleIcon(m.name)
                  return (
                    <button
                      key={m.moduleId}
                      onClick={() => selectModule(m.moduleId)}
                      className={cn(
                        'flex items-center gap-1 rounded-[var(--vp-radius-pill)] px-2.5 py-1 text-[10px] font-semibold',
                        m.moduleId === moduleId
                          ? 'bg-vp-blue text-white'
                          : 'bg-white/10 text-[var(--vp-navy-muted)]',
                      )}
                    >
                      <Icon className="h-3 w-3" />
                      {m.name}
                    </button>
                  )
                })}
              </div>
              <div className="pt-16">{sidebarBody('mobile')}</div>
            </aside>
          </div>
        )}

        {/* Main column */}
        <div className="flex min-w-0 flex-1 flex-col">
          {/* Breadcrumb strip */}
          {breadcrumb && (
            <nav className="flex items-center gap-1.5 border-b border-vp-line bg-white/60 px-6 py-2.5 text-xs text-vp-muted backdrop-blur">
              <Link to="/" className="font-medium hover:text-vp-blue">
                Home
              </Link>
              <span className="text-slate-300">›</span>
              <span>{breadcrumb.module}</span>
              {breadcrumb.group && (
                <>
                  <span className="text-slate-300">›</span>
                  <span>{breadcrumb.group}</span>
                </>
              )}
              <span className="text-slate-300">›</span>
              <span className="font-semibold text-vp-ink">{breadcrumb.feature}</span>
            </nav>
          )}

          <main className="min-h-0 flex-1 overflow-auto p-6">
            <AnimatePresence mode="wait" initial={false}>
              <motion.div
                key={location.key}
                initial={{ opacity: 0 }}
                animate={{ opacity: 1 }}
                exit={{ opacity: 0 }}
                transition={{ duration: 0.15 }}
              >
                <Outlet />
              </motion.div>
            </AnimatePresence>
          </main>

          {/* Slim footer: copyright + version */}
          <footer className="flex shrink-0 items-center justify-between border-t border-vp-line bg-white/70 px-6 py-2.5 text-[11px] text-vp-muted backdrop-blur">
            <span>
              © {new Date().getFullYear()} Vision Print — Printing &amp; Packaging
              House
            </span>
            <span className="font-medium text-vp-ink/70">v{APP_VERSION}</span>
          </footer>
        </div>
      </div>
    </div>
  )
}
