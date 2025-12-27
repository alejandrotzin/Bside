import type { Area } from "./areaTypes"
import EditIcon from "@mui/icons-material/Edit";
import DeleteIcon from "@mui/icons-material/Delete";
import { IconButton, Table, TableBody, TableCell, TableHead, TableRow } from "@mui/material";

type Props = {
    areas: Area[];
    onEdit: (area: Area) => void;
    onDelete: (id: number) =>void;
};

export const AreaTable = ({areas, onEdit, onDelete}: Props)=>{
  
    return (
        <Table>
            <TableHead>
                <TableRow>
                    <TableCell>Id</TableCell>
                    <TableCell>Area</TableCell>
                </TableRow>
            </TableHead>
            <TableBody>
                {areas?.map(a =>(
                    <TableRow key={a.id}>
                        <TableCell>{a.id}</TableCell>
                        <TableCell>{a.descripcion}</TableCell>
                        <TableCell>
                            <IconButton onClick={()=> onDelete(a.id)}>
                                <DeleteIcon />
                            </IconButton>
                            <IconButton onClick={()=> onEdit(a)}>
                                <EditIcon />
                            </IconButton>
                        </TableCell>
                    </TableRow>
                ))}
            </TableBody>
        </Table>
    )
}