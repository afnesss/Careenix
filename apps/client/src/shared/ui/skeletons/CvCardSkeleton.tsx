import { Skeleton } from './skeleton'

function CvCardSkeleton() {
  return (
    <article className="bg-surface border-border-ui flex flex-col overflow-hidden rounded-2xl border shadow-md">
      <div className="bg-soft border-border-ui h-48 overflow-hidden border-b">
        <Skeleton className="mx-auto mt-6 h-full w-3/5 rounded-sm" />
      </div>

      <div className="flex flex-col gap-3 p-4">
        <div className="flex items-start gap-3">
          <Skeleton className="h-5 w-1/2" />
          <div className="ml-auto hidden gap-0.5 sm:flex">
            <Skeleton className="size-8" />
            <Skeleton className="size-8" />
          </div>
        </div>
        <div className="flex gap-3">
          <Skeleton className="h-4 w-32" />
          <Skeleton className="h-4 w-24" />
        </div>
      </div>
    </article>
  )
}

export { CvCardSkeleton }
