type JwtPayload = {
    exp: number;
}

export const isTokenValid = ():boolean=>{
    const token = localStorage.getItem("token");
    if(!token) return false;
    try{
        const payload = JSON.parse(
            atob(token.split(".")[1])
        ) as JwtPayload;

        const now = Date.now()/1000;
        return payload.exp > now;
    }
    catch{
        return false;
    }
}