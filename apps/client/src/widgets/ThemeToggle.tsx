import { Moon, Sun } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { Button } from '@/shared/ui/button'
import { useTheme } from '@/shared/theme'

function ThemeToggle({ className }: { className?: string }) {
  const { t } = useTranslation()
  const { theme, toggleTheme } = useTheme()
  const label = theme === 'dark' ? t('theme.toLight') : t('theme.toDark')

  return (
    <Button
      type="button"
      variant="ghost"
      size="icon-sm"
      icon={theme === 'dark' ? Moon : Sun}
      onClick={toggleTheme}
      aria-label={label}
      title={label}
      className={className}
    />
  )
}

export { ThemeToggle }
