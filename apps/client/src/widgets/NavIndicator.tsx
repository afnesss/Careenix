import { useLayoutEffect, useRef, useState } from 'react'
import { useTranslation } from 'react-i18next'

import { cn } from '@/shared/lib/cn'

type IndicatorPosition = { left: number; top: number; width: number; visible: boolean }

function useNavIndicator(activeKey: string | null) {
  const { i18n } = useTranslation()
  const itemRefs = useRef<Record<string, HTMLElement | null>>({})
  const [position, setPosition] = useState<IndicatorPosition | null>(null)

  useLayoutEffect(() => {
    const item = activeKey ? itemRefs.current[activeKey] : null

    if (!item) {
      setPosition((prev) => prev && { ...prev, visible: false })
      return
    }

    const style = getComputedStyle(item)
    const paddingLeft = parseFloat(style.paddingLeft)
    const paddingRight = parseFloat(style.paddingRight)
    const paddingBottom = parseFloat(style.paddingBottom)

    setPosition({
      left: item.offsetLeft + paddingLeft,
      top: item.offsetTop + item.offsetHeight - paddingBottom + 2,
      width: item.offsetWidth - paddingLeft - paddingRight,
      visible: true,
    })
  }, [activeKey, i18n.language])

  const register = (key: string) => (node: HTMLElement | null) => {
    itemRefs.current[key] = node
  }

  return { position, register }
}

function NavIndicator({ position }: { position: IndicatorPosition | null }) {
  if (!position) return null

  return (
    <span
      aria-hidden="true"
      className={cn(
        'bg-soft-ink pointer-events-none absolute top-0 left-0 h-0.5 rounded-full',
        'transition-[transform,width,opacity] duration-300 ease-out motion-reduce:transition-none',
        !position.visible && 'opacity-0',
      )}
      style={{
        width: position.width,
        transform: `translate(${position.left}px, ${position.top}px)`,
      }}
    />
  )
}

export { NavIndicator, useNavIndicator }
