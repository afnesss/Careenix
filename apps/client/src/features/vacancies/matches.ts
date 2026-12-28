import { useQuery } from "@tanstack/react-query"
import { useSession } from "@/features/auth/session"
import { http } from "@/shared/api/client"
import type { MatchedVacancy } from "./types"

const getMatchedVacancies = async () => {
    const res = await http.get<MatchedVacancy[]>("/vacancies/match")
    return res.data
}

export const useMatchedVacancies = () => {
    const { isPending: isSessionPending } = useSession()

    return useQuery({
        queryKey: ["vacancies", "match"],
        queryFn: getMatchedVacancies,
        enabled: !isSessionPending,
    })
}
