import { Skeleton } from './skeleton'

function TailoredCvCardSkeleton() {
  return (
    <article className="bg-surface border-border-ui relative flex flex-col gap-4 rounded-2xl border p-4 shadow-md">
      <span aria-hidden="true" className="bg-gold absolute top-6 -left-1.5 size-3 rounded-full" />
      <span aria-hidden="true" className="bg-border-ui absolute top-7.5 right-full -z-10 h-px w-5" />

      <div className="flex flex-col gap-2">
        <Skeleton className="h-5 w-2/3" />
        <div className="flex items-center gap-2">
          <Skeleton className="size-6" />
          <Skeleton className="h-4 w-40" />
        </div>
      </div>

      <div className="flex items-center justify-between gap-3">
        <Skeleton className="h-4 w-24" />
        <div className="flex gap-2">
          <Skeleton className="size-9 rounded-xl" />
          <Skeleton className="h-9 w-28 rounded-xl" />
        </div>
      </div>
    </article>
  )
}

export { TailoredCvCardSkeleton }
