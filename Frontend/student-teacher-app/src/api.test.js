import api from './api';
import axios from 'axios';
jest.mock('axios',()=>({create:jest.fn(()=>({interceptors:{request:{use:jest.fn()},response:{use:jest.fn()}},get:jest.fn(),post:jest.fn()}))}));
beforeEach(()=>localStorage.clear());
test('creates an Axios client',()=>{expect(axios.create).toHaveBeenCalled();expect(api).toBeTruthy();});
test('attaches JWT',()=>{localStorage.setItem('token','abc');const fn=api.interceptors.request.use.mock.calls[0][0];expect(fn({headers:{}}).headers.Authorization).toBe('Bearer abc');});
test('passes successful responses',()=>{const fn=api.interceptors.response.use.mock.calls[0][0];const response={data:[]};expect(fn(response)).toBe(response);});
test('rejects unauthorized response and clears session',async()=>{localStorage.setItem('token','abc');localStorage.setItem('user','{}');const fn=api.interceptors.response.use.mock.calls[0][1];const error={response:{status:401}};await expect(fn(error)).rejects.toBe(error);expect(localStorage.getItem('token')).toBeNull();expect(localStorage.getItem('user')).toBeNull();});
