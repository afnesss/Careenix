import { useInfiniteQuery } from "@tanstack/react-query"
import { useSession } from "@/features/auth/session"
import { http } from "@/shared/api/client"
import type { VacancyPage } from "./types"

const getMatchedVacancies = async (page: number) => {
    const res = await http.get<VacancyPage>("/vacancies/match", { params: { page } })
    return res.data
}

export const useMatchedVacancies = () => {
    const { isPending: isSessionPending } = useSession()

    return useInfiniteQuery({
        queryKey: ["vacancies", "match"],
        queryFn: ({ pageParam }) => getMatchedVacancies(pageParam),
        initialPageParam: 1,
        getNextPageParam: (lastPage, pages) =>
            pages.reduce((sum, page) => sum + page.items.length, 0) < lastPage.total
                ? pages.length + 1
                : undefined,
        enabled: !isSessionPending,
    })
}
