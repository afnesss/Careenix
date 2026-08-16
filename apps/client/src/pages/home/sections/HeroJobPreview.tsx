import { JobPreviewCard } from './JobPreviewCard'

function HeroJobPreview() {
  return (
    <div className="flex items-center justify-center lg:justify-start">
      <div className="relative mx-auto w-full max-w-sm translate-y-6 sm:max-w-md lg:mx-0">
        <JobPreviewCard
          source="startupjobs.cz"
          match="71% match"
          title="Middle Full-Stack"
          details="TapChain · Brno · Onsite"
          reason="Matches 3/5 required skills (.NET, PostgreSQL, Docker) · onsite only"
          className="absolute inset-0 -translate-y-17 rotate-6 opacity-70 transition-transform duration-300 ease-out hover:rotate-1"
          matchClassName="bg-warning/30 text-soft-ink"
          reasonClassName="bg-warning/10 text-soft-ink"
        />

        <JobPreviewCard
          source="jobs.cz"
          match="94% match"
          title="Senior .NET Developer"
          details="Keboola · Prague · Remote friendly"
          reason="Matches 4/5 required skills (.NET, PostgreSQL, EF Core, Docker) · salary within your range"
          className="relative -rotate-3 transition-transform duration-300 ease-out hover:rotate-0 motion-reduce:transition-none"
          matchClassName="bg-success/10 font-medium text-success"
          reasonClassName="bg-success/10 text-success"
        />
      </div>
    </div>
  )
}

export { HeroJobPreview }
