import React from 'react';
export default function RecordList({records=[],role,onEdit,onDelete,onView}){
 return <div className="record-list">{records.length===0?<p className="muted">No records yet.</p>:records.map(r=><article className="record" key={r.recordId}>
 <div><h3>{r.title}</h3><p>{r.description || 'No description provided.'}</p><small>Created by {r.createdBy}</small></div>
 <div className="actions"><button className="secondary" onClick={()=>onView(r)}>View</button>{role==='Teacher'&&<><button onClick={()=>onEdit(r)}>Edit</button><button className="danger" onClick={()=>onDelete(r.recordId)}>Delete</button></>}</div>
 </article>)}</div>;
}
