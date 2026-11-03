import { useQuery } from "@tanstack/react-query"
import { http } from "@/shared/api/client"
import type { MatchedVacancy } from "./types"

const getMatchedVacancies = async () => {
    const res = await http.get<MatchedVacancy[]>("/vacancies/match")
    return res.data
}

export const useMatchedVacancies = (enabled: boolean) => {
    return useQuery({
        queryKey: ["vacancies", "match"],
        queryFn: getMatchedVacancies,
        enabled,
    })
}
