import React,{createContext,useContext,useMemo,useState} from 'react';
import api from './api';
const AuthContext=createContext(null);
export function AuthProvider({children}){
 const [user,setUser]=useState(()=>{try{return JSON.parse(localStorage.getItem('user'));}catch{return null;}});
 const login=async(email,password)=>{const {data}=await api.post('/auth/login',{email,password});localStorage.setItem('token',data.token);const u={userId:data.userId,name:data.name,email:data.email,role:data.role};localStorage.setItem('user',JSON.stringify(u));setUser(u);};
 const register=async(payload)=>{const {data}=await api.post('/auth/register',payload);localStorage.setItem('token',data.token);const u={userId:data.userId,name:data.name,email:data.email,role:data.role};localStorage.setItem('user',JSON.stringify(u));setUser(u);};
 const logout=()=>{localStorage.removeItem('token');localStorage.removeItem('user');setUser(null);};
 const value=useMemo(()=>({user,login,register,logout}),[user]);
 return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
export const useAuth=()=>useContext(AuthContext);
