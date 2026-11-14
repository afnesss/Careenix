import { ArrowLeft, Search } from 'lucide-react'
import { useTranslation } from 'react-i18next'
import { Link, useNavigate } from 'react-router'

import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/button'

function NotFoundActions({ className }: { className?: string }) {
  const { t } = useTranslation()
  const navigate = useNavigate()

  return (
    <div className={cn('flex flex-col gap-3 sm:flex-row', className)}>
      <Button size="lg" asChild className="w-full sm:w-auto">
        <Link to="/search">
          <Search aria-hidden="true" />
          {t('notFound.searchJobs')}
        </Link>
      </Button>
      <Button
        variant="secondary"
        size="lg"
        icon={ArrowLeft}
        className="w-full sm:w-auto"
        onClick={() => navigate(-1)}
      >
        {t('notFound.goBack')}
      </Button>
    </div>
  )
}

export { NotFoundActions }
