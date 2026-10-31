import { useQuery } from "@tanstack/react-query"
import { http } from "@/shared/api/client"
import type { CityOption } from "./types"

const getCityOptions = async () => {
    const res = await http.get<CityOption[]>("/vacancies/cities")
    return res.data
}

export const useCityOptions = () => {
    return useQuery({
        queryKey: ["cities"],
        queryFn: getCityOptions,
        staleTime: 3 * 60 * 60_000
    })
}
