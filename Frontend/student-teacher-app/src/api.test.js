import api from './api';
import axios from 'axios';
jest.mock('axios',()=>({create:jest.fn(()=>({interceptors:{request:{use:jest.fn()},response:{use:jest.fn()}},get:jest.fn(),post:jest.fn()}))}));
test('creates an Axios client for API integration',()=>{expect(axios.create).toHaveBeenCalled();expect(api).toBeTruthy();});
