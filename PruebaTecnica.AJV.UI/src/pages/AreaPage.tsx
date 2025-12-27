import { useEffect, useState } from "react"
import type { Area } from "../features/area/areaTypes"
import { AreaTable } from "../features/area/areaTable";
import { AreaForm } from "../features/area/areaForm";
import { areaService } from "../features/area/areaService";

export const AreaPage = ()=>{
    const [selected, setSelected] = useState<Area|null>(null);
    const [areas, setAreas] = useState<Area[]>([]);

    const loadData = async()=>{
        let data = await areaService.getAll();

        setAreas(data);
    };

    const onSaved = async()=>{
        setSelected(null);
        await loadData();
    }
    const onDelete = async(id:number)=>{
        await areaService.delete(id);
        await loadData();
    }
    useEffect(()=>{
        loadData();
    },[]);

    return(
        <>
        <AreaForm area={selected} onSaved={onSaved} />
        <AreaTable areas={areas} onEdit={setSelected} onDelete={onDelete}/>
        </>
    )
}