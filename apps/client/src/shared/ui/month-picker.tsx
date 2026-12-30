import { CalendarDays } from "lucide-react";
import { Popover } from "radix-ui";
import { Button } from "./button";
import { useEffect, useRef, useState } from "react";
import { useTranslation } from "react-i18next";
import { cn } from "../lib/cn";
import { formatMonthYear } from "../lib/date";

type YearPickerProps = {
    value: number
    selected?: number
    onChange: (year: number) => void
}

type MonthPickerProps = {
    viewYear: number
    year: number
    month: number
    onChange: (value: string | null) => void
}

type MonthYearPickerProps = {
    id?: string
    value: string | null
    onChange: (value: string | null) => void
    placeholder?: string
    'aria-invalid'?: boolean
    'aria-describedby'?: string
}

function YearPicker({ value, selected, onChange }: YearPickerProps) {
    const listRef = useRef<HTMLDivElement>(null)
    const activeRef = useRef<HTMLButtonElement>(null)
    const currentYear = new Date().getFullYear()
    const startYear = 1960

    const years = Array.from(
        { length: currentYear - startYear + 1 },
        (_, index) => startYear + index,
    )

    const scrollToCenter = (item: HTMLElement | null, behavior: ScrollBehavior) => {
        const list = listRef.current
        if (!list || !item) return
        list.scrollTo({ left: item.offsetLeft - list.clientWidth / 2 + item.clientWidth / 2, behavior })
    }

    useEffect(() => {
        const list = listRef.current
        if (!list) return
        const observer = new ResizeObserver(() => scrollToCenter(activeRef.current, "auto"))
        observer.observe(list)
        return () => observer.disconnect()
    }, [])

    const selectYear = (year: number, item: HTMLElement) => {
        const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches
        scrollToCenter(item, reduceMotion ? "auto" : "smooth")
        onChange(year)
    }

    return (
        <div className="border-border-ui border-b px-2">
            <div ref={listRef} className="relative flex overflow-x-auto scrollbar-thin">
                {years.map((year) => {
                    const isActive = year === value
                    const isSelected = year === selected
                    return (
                        <button
                            key={year}
                            ref={isActive ? activeRef : undefined}
                            type="button"
                            aria-pressed={isSelected}
                            onClick={(event) => selectYear(year, event.currentTarget)}
                            className={cn(
                                "flex shrink-0 cursor-pointer flex-col items-center gap-1.5 px-3 py-3 font-mono text-base tabular-nums transition-colors outline-none",
                                "focus-visible:text-text-body motion-reduce:transition-none",
                                isSelected ? "text-gold font-semibold" : isActive ? "text-text-body font-semibold" : "text-text-muted hover:text-text-body",
                            )}
                        >
                            {year}
                            <span className={cn("h-0.5 rounded-full bg-current transition-all", isActive ? "w-6" : "w-2 opacity-40")} />
                        </button>
                    )
                })}
            </div>
        </div>
    )
}

function MonthPicker({ viewYear, year, month, onChange }: MonthPickerProps) {
    const { i18n } = useTranslation()

    const monthNames = (locale: string) => {
        return Array.from({ length: 12 }, (_, month) =>
            new Intl.DateTimeFormat(locale, { month: "short" })
                .format(new Date(2000, month, 1)))
    }
    const selectMonth = (value: number) => {
        const isSelected = year === viewYear && month === value
        onChange(isSelected ? String(viewYear) : `${viewYear}-${String(value).padStart(2, "0")}`)
    }
    const today = new Date()

    return (
        <div className="grid flex-1 grid-cols-3 gap-2 p-3">
            {monthNames(i18n.resolvedLanguage ?? "en").map((name, index) => {
                const thisMonth = index + 1
                const isSelected = year === viewYear && month === thisMonth
                const isToday = viewYear === today.getFullYear() && index === today.getMonth()
                return <Button
                    key={name}
                    type="button"
                    variant={isSelected ? "primary" : "social"}
                    aria-pressed={isSelected}
                    className={cn(
                        "h-auto flex-col items-center gap-1 border-none rounded-xl px-3 py-2.5 capitalize shadow-none hover:scale-100",
                        !isSelected && "bg-transparent hover:bg-surface-tint hover:shadow-none",
                    )}
                    onClick={() => selectMonth(thisMonth)}
                >
                    {isToday && <span className="bg-gold absolute top-2 right-2 size-1.5 rounded-full" />}
                    {/* <span className={cn("font-mono text-xs", isSelected ? "text-on-gold/70" : "text-text-muted")}>
                        {String(thisMonth).padStart(2, "0")}
                    </span> */}
                    <span className="text-base font-semibold">{name}</span>
                </Button>
            })}
        </div>
    )
}

function MonthYearPicker({
    id,
    value,
    onChange,
    placeholder,
    'aria-invalid': ariaInvalid,
    'aria-describedby': ariaDescribedBy,
}: MonthYearPickerProps) {
    const { i18n } = useTranslation()
    const [open, setOpen] = useState(false)
    const [selectedYear, month] = (value ?? "").split("-").map(Number)
    const year = selectedYear || new Date().getFullYear()
    const [viewYear, setViewYear] = useState(year)

    const label = value && formatMonthYear(value, i18n.resolvedLanguage ?? "en")

    const openChange = (next: boolean) => {
        if (next) setViewYear(year)
        setOpen(next)
    }

    const selectMonth = (next: string | null) => {
        onChange(next)
        setOpen(false)
    }

    const selectYear = (next: number) => {
        setViewYear(next)
        onChange(next === selectedYear && !month ? null : String(next))
    }

    return (
        <Popover.Root modal open={open} onOpenChange={openChange}>
            <Popover.Trigger asChild>
                <Button
                    id={id}
                    type="button"
                    variant="social"
                    icon={CalendarDays}
                    aria-invalid={ariaInvalid}
                    aria-describedby={ariaDescribedBy}
                    className={cn("w-full justify-start gap-2.5 px-3.5 font-normal capitalize hover:scale-100 [&_svg]:text-text-muted aria-invalid:border-error aria-invalid:ring-3 aria-invalid:ring-error/20", !label && "text-text-muted")}
                >
                    {label || placeholder}
                </Button>
            </Popover.Trigger>
            <Popover.Portal>
                <Popover.Content
                    side="bottom"
                    align="start"
                    sideOffset={6}
                    collisionPadding={16}
                    className={cn(
                        "border-border-ui bg-surface z-40 flex w-(--radix-popover-trigger-width) min-w-72 flex-col max-w-(--radix-popover-content-available-width) overflow-hidden rounded-2xl border shadow-xl outline-none",
                        "data-[state=open]:animate-in data-[state=open]:fade-in-0 data-[state=open]:zoom-in-95",
                        "data-[state=closed]:animate-out data-[state=closed]:fade-out-0 data-[state=closed]:zoom-out-95",
                    )}
                >
                    <YearPicker value={viewYear} selected={month ? undefined : selectedYear} onChange={selectYear} />
                    <MonthPicker viewYear={viewYear} year={year} month={month || 0} onChange={selectMonth} />
                </Popover.Content>
            </Popover.Portal>
        </Popover.Root>
    )
}

export { MonthYearPicker, YearPicker }
export type { MonthPickerProps, MonthYearPickerProps, YearPickerProps }
