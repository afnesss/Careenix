import { Skeleton } from './skeleton'
import { VacancyAnalysisSkeleton } from './VacancyAnalysisSkeleton'

function VacancyDetailSkeleton() {
  return (
    <div className="flex flex-col gap-5">
      <Skeleton className="h-5 w-28" />

      <div className="bg-surface flex flex-col overflow-hidden rounded-2xl shadow-md">
        <Skeleton className="h-9 rounded-none" />
        <div className="flex flex-col gap-3 p-5">
          <Skeleton className="h-8 w-2/3" />
          <Skeleton className="h-4 w-60" />
          <div className="flex gap-1.5">
            <Skeleton className="h-5 w-16" />
            <Skeleton className="h-5 w-16" />
            <Skeleton className="h-5 w-16" />
          </div>
        </div>
        <div className="border-border-ui flex justify-between border-t px-5 py-2.5">
          <Skeleton className="h-4 w-36" />
          <Skeleton className="h-9 w-48 rounded-xl" />
        </div>
      </div>

      <VacancyAnalysisSkeleton />
    </div>
  )
}

export { VacancyDetailSkeleton }
