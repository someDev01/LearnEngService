
function ContextDuration({hours, minutes, seconds}){
    return(
        <div style={{color: '#898989', fontSize:'14px', fontFamily:"'Fira Mono', monospace"}}>
            <p style={{margin:'0'}}>{`${hours}:${minutes}:${seconds}`}</p>
        </div>
    )
}

export default ContextDuration;