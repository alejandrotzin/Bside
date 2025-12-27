import { httpClient } from "../../api/httpClient";
import type { LoginRequest, LoginResponse } from "./authenticationTypes";

export const authenticationService = {
    login: async(request: LoginRequest): Promise<LoginResponse> =>{
        const {data} = await httpClient.post<LoginResponse>("/Authentication", request);
        return data;
    }
}