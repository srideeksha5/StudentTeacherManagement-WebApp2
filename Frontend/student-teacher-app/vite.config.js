import { defineConfig, loadEnv } from 'vite';
import react from '@vitejs/plugin-react';
export default defineConfig(({mode})=>({plugins:[react],server:{port:5173},define:{__API_BASE_URL__:JSON.stringify(loadEnv(mode,process.cwd(),'VITE_').VITE_API_BASE_URL || 'https://localhost:44350/api')}}));
