import { useState } from "react"
import { authenticationService } from "../features/authentication/authenticationService";
import { Button, Card, CardContent, Stack, TextField, Typography } from "@mui/material";

export const LogInPage = ()=>{
    const [user, setUser] = useState("");
    const [loading, setLoading] = useState(false);

    const onLogIn = async()=>{
        setLoading(true);
        try{
            const result = await authenticationService.login({user});
            localStorage.setItem("token", result.token);
            window.location.href ="/areas";
        }
        finally{
            setLoading(false);
        }
    }

    return(
        <Stack minHeight="100vh" justifyContent="center" alignItems={"center"} bgcolor={"f5f5f5"}>
            <Card sx={{width:360}}>
                <CardContent>
                    <Stack spacing={3}>
                        <Typography variant="h5" textAlign={"center"}>Bienvenido</Typography>
                        <TextField label="Usuario" value={user} onChange={e=> setUser(e.target.value)} fullWidth />
                        <Button variant="contained" onClick={onLogIn} disabled={!user || loading} size="large">Ingresar</Button>
                    </Stack>
                </CardContent>
            </Card>
        </Stack>
    )
}