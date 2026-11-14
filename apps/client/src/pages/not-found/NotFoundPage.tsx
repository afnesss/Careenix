import { useTranslation } from 'react-i18next'
import { useLocation } from 'react-router'

import { Container } from '@/shared/ui/container'
import { Footer } from '@/widgets/Footer'
import { Header } from '@/widgets/Header'
import { NotFoundActions } from './NotFoundActions'

const NotFoundPage = () => {
  const { t } = useTranslation()
  const { pathname } = useLocation()

  return (
    <div className="bg-bg text-text-body flex min-h-dvh flex-col">
      <Header />

      <main id="main" className="flex flex-1 items-center pt-14">
        <Container className="grid items-center gap-8 py-12 sm:py-20 lg:grid-cols-2 lg:gap-12">
          <div className="text-center lg:text-left">
            <p className="font-display text-error text-3xl font-semibold tracking-tight sm:text-2xl">
              {t('notFound.oops')}
            </p>
            <h1 className="mt-2 text-3xl font-semibold tracking-tight sm:text-4xl">
              {t('notFound.title')}
            </h1>
            <p className="text-text-muted mx-auto mt-4 max-w-md text-base lg:mx-0">
              {t('notFound.description')}
            </p>

            <NotFoundActions className="mt-8 justify-center lg:justify-start" />
          </div>

          <div className="order-first flex justify-center">
            <div className="relative flex items-center justify-center">
              <p
                aria-hidden="true"
                className="font-display text-soft text-[12rem] leading-none font-bold tracking-tighter select-none sm:text-[17rem] lg:text-[16rem] xl:text-[20rem]"
              >
                404
              </p>

              <div className="bg-chrome absolute w-56 -rotate-3 overflow-hidden rounded-2xl text-left shadow-xl transition-transform duration-300 ease-out hover:rotate-0 motion-reduce:transition-none sm:w-72">
                <div className="bg-error/10 text-error flex items-center justify-between gap-2 px-4 py-1.5">
                  <span className="truncate font-mono text-[0.7rem] tracking-wide uppercase opacity-80">
                    {t('notFound.listing.noCriteria')}
                  </span>
                  <span className="text-sm font-semibold tabular-nums">0%</span>
                </div>
                <div className="relative p-4">
                  <p className="truncate pr-25 font-mono text-base leading-tight font-semibold">
                    {pathname}
                  </p>
                  <p className="text-text-muted mt-1 text-sm">
                    {t('notFound.listing.location')} · {t('notFound.listing.status')}
                  </p>
                  <span
                    aria-hidden="true"
                    className="border-error text-error absolute top-3 right-3 rotate-12 rounded-md border-2 px-2 py-0.5 font-mono text-xs font-bold tracking-widest uppercase"
                  >
                    {t('notFound.stamp')}
                  </span>
                </div>
              </div>
            </div>
          </div>
        </Container>
      </main>

      <Footer />
    </div>
  )
}

export default NotFoundPage
