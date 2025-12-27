import axios from "axios";

export const httpClient = axios.create({
    baseURL:"https://localhost:7286/api",
    headers:{
        "Content-Type":"application/json"
    }
});
httpClient.interceptors.request.use(config=>{
    const token = localStorage.getItem("token");
    if(token){
        config.headers.Authorization = `Bearer ${token}`;
    }

    return config;
});

httpClient.interceptors.response.use(
    response =>response,
    error => {
        if(error.response?.status === 401){
            localStorage.removeItem("token");
            window.location.href = "/logIn";
        }
        return Promise.reject(error);
    }
)