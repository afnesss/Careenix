import { useQuery } from "@tanstack/react-query"
import { http } from "@/shared/api/client"
import type { CityOption, FilterOptions } from "./types"

const getCityOptions = async () => {
    const res = await http.get<CityOption[]>("/vacancies/cities?lang=cs")
    return res.data
}

const getFilterOptions = async () => {
    const res = await http.get<FilterOptions>("/vacancies/filters")
    return res.data
}

export const useCityOptions = () => {
    return useQuery({
        queryKey: ["cities"],
        queryFn: getCityOptions,
        staleTime: 3 * 60 * 60_000
    })
}

export const useFilterOptions = () => {
    return useQuery({
        queryKey: ["filters"],
        queryFn: getFilterOptions,
        staleTime: 3 * 60 * 60_000
    })
}
