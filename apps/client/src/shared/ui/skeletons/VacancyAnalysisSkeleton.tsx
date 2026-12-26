import { Skeleton } from './skeleton'

function VacancyAnalysisSkeleton() {
  return (
    <div className="flex flex-col gap-5">
      <div className="border-border-ui bg-surface flex items-center gap-5 rounded-2xl border p-5">
        <Skeleton className="size-24 shrink-0 rounded-full" />
        <div className="flex flex-1 flex-col gap-2.5">
          <Skeleton className="h-4 w-1/2" />
          <Skeleton className="h-3 w-full" />
          <Skeleton className="h-3 w-5/6" />
        </div>
      </div>

      <div className="border-border-ui bg-surface flex flex-col gap-3 rounded-2xl border p-5">
        <Skeleton className="h-5 w-40" />
        <Skeleton className="h-11 rounded-xl" />
        <Skeleton className="h-11 rounded-xl" />
        <Skeleton className="h-11 rounded-xl" />
      </div>
    </div>
  )
}

export { VacancyAnalysisSkeleton }
