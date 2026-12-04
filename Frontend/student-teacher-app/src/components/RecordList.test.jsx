import React from 'react';
import {render,screen} from '@testing-library/react';
import RecordList from './RecordList';
const records=[{recordId:1,title:'Maths',description:'Algebra',createdBy:'Teacher'}];
test('renders records for student without edit/delete controls',()=>{render(<RecordList records={records} role="Student"/>);expect(screen.getByText('Maths')).toBeInTheDocument();expect(screen.queryByText('Edit')).not.toBeInTheDocument();expect(screen.queryByText('Delete')).not.toBeInTheDocument();});
test('shows CRUD controls for teacher',()=>{render(<RecordList records={records} role="Teacher"/>);expect(screen.getByText('Edit')).toBeInTheDocument();expect(screen.getByText('Delete')).toBeInTheDocument();});
