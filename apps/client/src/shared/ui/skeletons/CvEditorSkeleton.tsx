import { Skeleton } from './skeleton'

function CvEditorSkeleton() {
  return (
    <div className="flex flex-1 flex-col gap-4 lg:min-h-0">
      <div className="flex flex-col gap-2">
        <Skeleton className="h-4 w-16" />
        <Skeleton className="h-8 w-64" />
      </div>

      <div className="flex flex-1 flex-col gap-5 lg:min-h-0 lg:flex-row">
        <div className="flex gap-3 lg:w-44 lg:shrink-0 lg:flex-col">
          {[0, 1, 2].map((item) => (
            <div key={item} className="flex w-28 shrink-0 flex-col gap-2 lg:w-full">
              <Skeleton className="aspect-210/297 w-full rounded-2xl" />
              <Skeleton className="h-4 w-16" />
            </div>
          ))}
        </div>

        <div className="flex flex-1 flex-col gap-3">
          <Skeleton className="h-14 rounded-2xl" />
          <Skeleton className="h-14 rounded-2xl" />
          <Skeleton className="h-14 rounded-2xl" />
        </div>

        <Skeleton className="hidden aspect-210/297 rounded-2xl lg:block lg:flex-1 lg:max-w-1/2 lg:self-start" />
      </div>
    </div>
  )
}

export { CvEditorSkeleton }
