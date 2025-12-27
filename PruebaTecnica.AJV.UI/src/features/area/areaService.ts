import { httpClient } from "../../api/httpClient";
import type { Area } from "./areaTypes";

export const areaService = {
    getAll: async(): Promise<Area[]> =>{
        const {data} = await httpClient.get<Area[]>("/Area");
        return data;
    },
    create: async(area: Omit<Area,"id">): Promise<Area> =>{
        const {data} = await httpClient.post<Area>("/Area",area);
        return data;
    },
    update: async(area: Area): Promise<void> =>{
        await httpClient.put("/Area",area);
    },
    delete: async(id: number): Promise<void> =>{
        await httpClient.delete(`/Area/${id}`);
    }
}