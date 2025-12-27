import { useEffect, useState } from "react";
import { areaService } from "./areaService";
import { Button, Stack, TextField } from "@mui/material";
import type { Area } from "./areaTypes";

type Props = {
    area: Area | null,
    onSaved:()=>void;
};

export const AreaForm = ({area, onSaved}:Props)=>{
    const [id, setId] = useState(0);
    const [descripcion, setDescripcion] = useState("");

    const onSaveClick = async()=>{
        if(area){
            await areaService.update({...area,id, descripcion});
        }
        else{
            await areaService.create({descripcion});
        }

        onSaved();
    };

    useEffect(()=>{
        if(area){
            setId(area.id);
            setDescripcion(area.descripcion);
        }
        else{
            setId(0);
            setDescripcion("");
        }
    },[area]);

    return(
        <Stack spacing={2}>
            <TextField label="Area" value={descripcion} onChange={e => setDescripcion(e.target.value)} />
            <Button variant="contained" onClick={onSaveClick}>
                {area ? "Actualizar": "Guardar"}
            </Button>
        </Stack>
    )
};