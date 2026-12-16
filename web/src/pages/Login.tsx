import { zodResolver } from '@hookform/resolvers/zod'
import { useQuery } from '@tanstack/react-query'
import { motion, useReducedMotion } from 'framer-motion'
import {
  ArrowRight,
  BarChart3,
  ClipboardList,
  Eye,
  EyeOff,
  Factory,
  Lock,
  ShieldCheck,
  TriangleAlert,
  User,
} from 'lucide-react'
import { useEffect, useState } from 'react'
import { useForm } from 'react-hook-form'
import { useNavigate } from 'react-router-dom'
import { z } from 'zod'
import { api, type ApiResult } from '../lib/api'
import { useAuth } from '../lib/auth'
import { Logo } from '../app/Logo'
import { Button } from '../components/ui/button'
import { Input } from '../components/ui/input'
import { Label } from '../components/ui/label'

interface Service {
  id: number
  name: string
}

// Same wording as the legacy RequiredFieldValidators in Login.aspx.
const schema = z.object({
  serviceId: z.string().min(1, 'Please Select a Service!'),
  userId: z.string().trim().min(1, 'Empty Login ID is not accepted!'),
  password: z.string().min(1, 'Empty Password is not accepted!'),
})
type FormValues = z.infer<typeof schema>

const CHIPS = [
  { icon: ClipboardList, label: 'Track Orders' },
  { icon: Factory, label: 'Print Jobs' },
  { icon: BarChart3, label: 'Production' },
  { icon: ShieldCheck, label: 'Reports' },
]

const TRUST_POINTS = ['Secure & Reliable', 'High Performance', 'Dedicated Support']

export function LoginPage() {
  const { login, isAuthenticated, isLoading } = useAuth()
  const navigate = useNavigate()
  const reduceMotion = useReducedMotion()

  const services = useQuery({
    queryKey: ['auth', 'services'],
    queryFn: async () => {
      const res = await api.get<ApiResult<{ services: Service[]; defaultId: number }>>(
        '/auth/services',
      )
      return res.data.data ?? { services: [], defaultId: 0 }
    },
  })

  const [serverError, setServerError] = useState('')
  const [submitting, setSubmitting] = useState(false)
  const [pressMissing, setPressMissing] = useState(false)
  const [showPassword, setShowPassword] = useState(false)

  const {
    register,
    handleSubmit,
    setValue,
    formState: { errors },
  } = useForm<FormValues>({
    resolver: zodResolver(schema),
    defaultValues: { serviceId: '', userId: '', password: '' },
  })

  // Default service once the list arrives.
  useEffect(() => {
    if (services.data?.defaultId) {
      setValue('serviceId', String(services.data.defaultId))
    }
  }, [services.data, setValue])

  useEffect(() => {
    if (!isLoading && isAuthenticated) navigate('/', { replace: true })
  }, [isAuthenticated, isLoading, navigate])

  // Banner shows the API error, else the first field validation error.
  const bannerError =
    serverError ||
    errors.serviceId?.message ||
    errors.userId?.message ||
    errors.password?.message ||
    ''

  async function onSubmit(values: FormValues) {
    setServerError('')
    setSubmitting(true)
    try {
      await login(Number(values.serviceId), values.userId.trim(), values.password)
      navigate('/', { replace: true })
    } catch (err) {
      setServerError(err instanceof Error ? err.message : 'Login failed')
    } finally {
      setSubmitting(false)
    }
  }

  const chipWrap = reduceMotion
    ? {}
    : {
        initial: { opacity: 0, y: 14 },
        animate: { opacity: 1, y: 0 },
        transition: { duration: 0.5, ease: 'easeOut' as const },
      }
  const cardMotion = reduceMotion
    ? {}
    : {
        initial: { opacity: 0, scale: 0.96 },
        animate: { opacity: 1, scale: 1 },
        transition: { duration: 0.45, ease: 'easeOut' as const },
      }

  return (
    <div className="flex min-h-full flex-col">
      <div className="grid flex-1 lg:grid-cols-[1.05fr_1fr]">
        {/* ===== Left hero ===== */}
        <div className="relative hidden flex-col overflow-hidden bg-[image:var(--vp-navy-gradient)] p-10 text-white lg:flex xl:p-14">
          {/* corner glows */}
          <div
            className="pointer-events-none absolute -right-28 -top-28 h-[26rem] w-[26rem] rounded-full bg-brand-blue/25 blur-3xl"
            aria-hidden="true"
          />
          <div
            className="pointer-events-none absolute -bottom-36 -left-20 h-[26rem] w-[26rem] rounded-full bg-brand-magenta/20 blur-3xl"
            aria-hidden="true"
          />
          {/* curved swooshes */}
          <svg
            className="pointer-events-none absolute -bottom-10 -right-16 h-64 w-96 opacity-40"
            viewBox="0 0 400 200"
            preserveAspectRatio="none"
            aria-hidden="true"
          >
            <path
              d="M0 150 C 120 60, 260 60, 400 130 L400 200 L0 200 Z"
              fill="rgba(20,120,240,0.35)"
            />
            <path
              d="M0 170 C 140 90, 280 90, 400 155 L400 200 L0 200 Z"
              fill="rgba(212,18,110,0.3)"
            />
          </svg>

          {/* Brand */}
          <div className="relative flex items-center gap-3">
            <Logo size={48} />
            <span className="leading-tight">
              <span className="block text-lg font-extrabold tracking-wide">
                VISION PRINT
              </span>
              <span className="block text-[11px] font-medium text-white/60">
                Printing &amp; Packaging House
              </span>
            </span>
          </div>

          {/* Headline block */}
          <div className="relative mt-10">
            <p className="mb-3 text-[11px] font-bold uppercase tracking-[0.22em] text-brand-cyan">
              Enterprise Process Management System
            </p>
            <h2 className="max-w-lg text-[34px] font-extrabold leading-[1.15] xl:text-[42px]">
              Smart Printing Process for a{' '}
              <em className="bg-vp-grad bg-clip-text font-extrabold italic text-transparent">
                More Productive
              </em>{' '}
              Business
            </h2>
            <p className="mt-4 max-w-md text-sm leading-relaxed text-white/65">
              Manage orders, production, inventory and accounts in one place —
              built for printing and packaging houses.
            </p>

            {/* Floating chips joined by a curved gradient line */}
            <div className="relative mt-10">
              <svg
                className="absolute -top-7 left-6 h-16 w-[calc(100%-3rem)] text-brand-magenta/50"
                viewBox="0 0 600 60"
                preserveAspectRatio="none"
                aria-hidden="true"
              >
                <path
                  d="M10 50 C 150 5, 300 5, 450 30 S 580 50, 590 20"
                  fill="none"
                  stroke="url(#chip-line)"
                  strokeWidth="2"
                  strokeDasharray="6 6"
                />
                <defs>
                  <linearGradient id="chip-line" x1="0" y1="0" x2="1" y2="0">
                    <stop offset="0%" stopColor="#1478F0" />
                    <stop offset="55%" stopColor="#7A3FD0" />
                    <stop offset="100%" stopColor="#D4126E" />
                  </linearGradient>
                </defs>
              </svg>
              <div className="flex flex-wrap gap-3 pt-8">
                {CHIPS.map(({ icon: Icon, label }, i) => (
                  <motion.span
                    key={label}
                    {...chipWrap}
                    transition={{
                      duration: 0.5,
                      delay: reduceMotion ? 0 : 0.15 + i * 0.12,
                      ease: 'easeOut',
                    }}
                    className="flex items-center gap-2 rounded-[var(--vp-radius-pill)] border border-white/20 bg-white/10 px-4 py-2 text-xs font-semibold backdrop-blur-sm"
                  >
                    <span
                      className={!reduceMotion ? 'vp-chip-float flex items-center gap-2' : 'flex items-center gap-2'}
                      style={reduceMotion ? undefined : { animationDelay: `${i * 0.45}s` }}
                    >
                      <Icon className="h-4 w-4 text-brand-cyan" />
                      {label}
                    </span>
                  </motion.span>
                ))}
              </div>
            </div>
          </div>

          {/* Press photo — hidden gracefully if the asset is missing */}
          {!pressMissing && (
            <motion.img
              {...chipWrap}
              src={`${import.meta.env.BASE_URL}img/press.jpg`}
              alt="Vision Print press machine"
              onError={() => setPressMissing(true)}
              className="relative mt-8 w-full max-w-md rounded-[var(--vp-radius-card)] object-cover shadow-2xl ring-1 ring-white/15"
            />
          )}
        </div>

        {/* ===== Right: glass login card ===== */}
        <div className="flex items-center justify-center p-6 sm:p-10">
          <motion.form
            onSubmit={handleSubmit(onSubmit)}
            {...cardMotion}
            className="vp-card w-full max-w-md p-8"
          >
            {/* Mobile brand */}
            <div className="mb-6 flex flex-col items-center text-center lg:hidden">
              <Logo size={56} className="mb-3" />
              <h1 className="text-lg font-extrabold tracking-wide text-vp-ink">
                VISION PRINT
              </h1>
              <p className="text-[11px] font-medium text-vp-muted">
                Printing &amp; Packaging House
              </p>
            </div>

            <div className="hidden items-center justify-center lg:flex">
              <Logo size={56} />
            </div>

            <h2 className="mt-4 text-center text-xl font-extrabold text-vp-ink">
              Welcome Back
            </h2>
            <p className="mb-5 mt-1 text-center text-xs text-vp-muted">
              Sign in to continue to your workspace
            </p>

            {/* Gradient divider */}
            <div
              className="mb-6 h-px w-full bg-vp-grad"
              aria-hidden="true"
            />

            <div className="space-y-4">
              <div className="space-y-1.5">
                <Label htmlFor="service">Service</Label>
                <select
                  id="service"
                  className="vp-input h-11 cursor-pointer appearance-none"
                  {...register('serviceId')}
                >
                  <option value="">Please Select a Service</option>
                  {services.data?.services
                    .filter((s) => s.id !== 0)
                    .map((s) => (
                      <option key={s.id} value={s.id}>
                        {s.name}
                      </option>
                    ))}
                </select>
              </div>

              <div className="space-y-1.5">
                <Label htmlFor="userId">Login ID</Label>
                <div className="relative">
                  <User className="pointer-events-none absolute left-3.5 top-1/2 h-4 w-4 -translate-y-1/2 text-vp-muted" />
                  <Input
                    id="userId"
                    autoComplete="username"
                    autoFocus
                    {...register('userId')}
                    className="pl-10"
                  />
                </div>
              </div>

              <div className="space-y-1.5">
                <Label htmlFor="password">Password</Label>
                <div className="relative">
                  <Lock className="pointer-events-none absolute left-3.5 top-1/2 h-4 w-4 -translate-y-1/2 text-vp-muted" />
                  <Input
                    id="password"
                    type={showPassword ? 'text' : 'password'}
                    autoComplete="current-password"
                    {...register('password')}
                    className="pl-10 pr-11"
                  />
                  <button
                    type="button"
                    onClick={() => setShowPassword((v) => !v)}
                    className="absolute inset-y-0 right-0 flex items-center px-3.5 text-vp-muted transition-colors hover:text-vp-purple"
                    aria-label={showPassword ? 'Hide password' : 'Show password'}
                  >
                    {showPassword ? (
                      <EyeOff className="h-4 w-4" />
                    ) : (
                      <Eye className="h-4 w-4" />
                    )}
                  </button>
                </div>
              </div>
            </div>

            {bannerError && (
              <p
                role="alert"
                className="mt-4 flex items-center gap-2 rounded-[var(--vp-radius-control)] border border-brand-magenta/30 bg-brand-magenta/10 px-3.5 py-2.5 text-sm font-medium text-brand-magenta"
              >
                <TriangleAlert className="h-4 w-4 shrink-0" />
                {bannerError}
              </p>
            )}

            <Button
              type="submit"
              disabled={submitting}
              className="mt-6 h-12 w-full text-[15px]"
            >
              {submitting ? (
                'Signing in…'
              ) : (
                <>
                  Sign In
                  <ArrowRight className="h-4 w-4" />
                </>
              )}
            </Button>

            <p className="mt-4 flex items-center justify-center gap-1.5 text-[11px] text-vp-muted">
              <Lock className="h-3 w-3" />
              Secure enterprise access
            </p>
          </motion.form>
        </div>
      </div>

      {/* ===== Navy footer strip ===== */}
      <footer className="relative shrink-0 overflow-hidden bg-[image:var(--vp-navy-gradient)] px-6 pb-9 pt-4 text-[11px] text-[var(--vp-navy-muted)]">
        <svg
          className="pointer-events-none absolute -left-10 -top-8 h-24 w-72 opacity-50"
          viewBox="0 0 300 100"
          preserveAspectRatio="none"
          aria-hidden="true"
        >
          <path
            d="M0 80 C 80 20, 180 20, 300 60 L300 0 L0 0 Z"
            fill="rgba(20,120,240,0.3)"
          />
          <path
            d="M0 95 C 90 40, 200 40, 300 75 L300 100 L0 100 Z"
            fill="rgba(212,18,110,0.25)"
          />
        </svg>
        <svg
          className="pointer-events-none absolute -right-10 -top-8 h-24 w-72 opacity-50"
          viewBox="0 0 300 100"
          preserveAspectRatio="none"
          aria-hidden="true"
        >
          <path
            d="M300 80 C 220 20, 120 20, 0 60 L0 0 L300 0 Z"
            fill="rgba(212,18,110,0.3)"
          />
          <path
            d="M300 95 C 210 40, 100 40, 0 75 L0 100 L300 100 Z"
            fill="rgba(20,120,240,0.25)"
          />
        </svg>
        <div className="relative flex flex-wrap items-center gap-x-6 gap-y-1">
          {TRUST_POINTS.map((t) => (
            <span key={t} className="flex items-center gap-1.5 font-medium">
              <span className="h-1.5 w-1.5 rounded-full bg-brand-magenta" />
              {t}
            </span>
          ))}
          <span className="ml-auto bg-vp-grad bg-clip-text font-bold text-transparent">
            Building a Smarter Enterprise
          </span>
        </div>
      </footer>
    </div>
  )
}

