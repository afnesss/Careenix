import { Skeleton } from './skeleton'

function VacancyCardSkeleton() {
  return (
    <article className="bg-surface flex flex-col overflow-hidden rounded-2xl shadow-md">
      <Skeleton className="h-8 rounded-none" />

      <div className="flex flex-col gap-4 p-4">
        <div className="flex justify-between gap-4">
          <div className="flex min-w-0 flex-1 flex-col gap-2">
            <Skeleton className="h-5 w-2/3" />
            <div className="flex items-center gap-2">
              <Skeleton className="size-6" />
              <Skeleton className="h-4 w-40" />
            </div>
          </div>
          <div className="hidden flex-col items-end gap-3 sm:flex">
            <Skeleton className="h-4 w-24" />
            <Skeleton className="h-2 w-28" />
          </div>
        </div>
        <div className="flex gap-1.5">
          <Skeleton className="h-5 w-14" />
          <Skeleton className="h-5 w-14" />
          <Skeleton className="h-5 w-14" />
          <Skeleton className="h-5 w-14" />
        </div>
      </div>

      <div className="border-border-ui flex items-center justify-between gap-3 border-t px-4 py-2">
        <Skeleton className="h-4 w-28" />
        <Skeleton className="h-8 w-24 rounded-xl" />
      </div>
    </article>
  )
}

export { VacancyCardSkeleton }
