import React from 'react';
import {render,screen,fireEvent} from '@testing-library/react';
import App from './App';
import api from './api';
jest.mock('./api',()=>({__esModule:true,default:{get:jest.fn(),post:jest.fn(),put:jest.fn(),delete:jest.fn()}}));
beforeEach(()=>{localStorage.clear();jest.resetAllMocks();});
function session(role){localStorage.setItem('token','test');localStorage.setItem('user',JSON.stringify({name:'Test User',role}));window.history.replaceState({},'', '/records');}
test('successful records API for student',async()=>{session('Student');api.get.mockResolvedValue({data:[{recordId:1,title:'Maths',description:'Algebra',createdBy:'Teacher'}]});render(<App/>);expect(await screen.findByText('Maths')).toBeInTheDocument();expect(screen.queryByText('+ Add record')).not.toBeInTheDocument();});
test('failed records API',async()=>{session('Teacher');api.get.mockRejectedValue(new Error('network'));render(<App/>);expect(await screen.findByText(/Could not load records/)).toBeInTheDocument();expect(screen.getByText('+ Add record')).toBeInTheDocument();});
test('failed login',async()=>{window.history.replaceState({},'', '/login');api.post.mockRejectedValue(new Error('401'));render(<App/>);fireEvent.change(screen.getByLabelText('Email'),{target:{value:'test@example.com'}});fireEvent.change(screen.getByLabelText('Password'),{target:{value:'password123'}});fireEvent.click(screen.getByRole('button',{name:'Sign in'}));expect(await screen.findByText(/Login failed/)).toBeInTheDocument();});
test('successful login',async()=>{window.history.replaceState({},'', '/login');api.post.mockResolvedValue({data:{token:'jwt',name:'Test User',role:'Teacher'}});api.get.mockResolvedValue({data:[]});render(<App/>);fireEvent.change(screen.getByLabelText('Email'),{target:{value:'test@example.com'}});fireEvent.change(screen.getByLabelText('Password'),{target:{value:'password123'}});fireEvent.click(screen.getByRole('button',{name:'Sign in'}));expect(await screen.findByText('Hello, Test.')).toBeInTheDocument();expect(localStorage.getItem('token')).toBe('jwt');});
