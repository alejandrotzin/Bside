import type { JSX } from "@emotion/react/jsx-runtime"
import { isTokenValid } from "./tokenUtils";
import { Navigate } from "react-router-dom";

type Props = {
    children: JSX.Element;
};

export const RequireAuthentication = ({children}: Props) =>{
    if(!isTokenValid()){
        return <Navigate to="/logIn" replace />;
    }

    return children;
}