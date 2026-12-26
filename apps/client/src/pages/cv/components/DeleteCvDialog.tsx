import { useTranslation } from 'react-i18next'
import { toast } from 'sonner'

import { useDeleteCv } from '@/features/cv/cv'
import { Button } from '@/shared/ui/button'
import {
  Dialog,
  DialogClose,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogTitle,
} from '@/shared/ui/dialog'

type DeleteTarget = { id: string; name: string; optimizedCount: number }

function DeleteCvDialog({
  target,
  open,
  onOpenChange,
}: {
  target: DeleteTarget | null
  open: boolean
  onOpenChange: (open: boolean) => void
}) {
  const { t } = useTranslation()
  const { mutate: deleteCv, isPending } = useDeleteCv()

  const handleDelete = () => {
    if (!target) return
    deleteCv(target.id, {
      onSuccess: () => {
        toast.success(t('cv.delete.success', { name: target.name }))
        onOpenChange(false)
      },
    })
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogTitle>{t('cv.delete.title', { name: target?.name ?? '' })}</DialogTitle>
        <DialogDescription>
          {target &&
            target.optimizedCount > 0 &&
            `${t('cv.delete.keepsOptimized', { count: target.optimizedCount })} `}
          {t('cv.delete.irreversible')}
        </DialogDescription>

        <DialogFooter className="flex-row justify-end">
          {/* <div> */}
          <DialogClose asChild>
            <Button type="button" variant="secondary" size="lg" className="flex-1 sm:flex-none">
              {t('common.cancel')}
            </Button>
          </DialogClose>
          <Button
            type="button"
            size="lg"
            loading={isPending}
            className="bg-error hover:bg-error/90 active:bg-error/90 flex-1 text-white sm:flex-none"
            onClick={handleDelete}
          >
            {t('cv.delete.confirm')}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}

export { DeleteCvDialog, type DeleteTarget }
