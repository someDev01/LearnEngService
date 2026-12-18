
function NewYearHat(){
    return(
        <div style={{
            position: 'absolute',
            top: '-9px',
            transform: 'rotate(2deg)',
            left:'8px',
            display:'flex',
            alignItems:'center',
            justifyContent:'center',
            width:'52px',
            height:'50px',
            zIndex:'1'
        }}>
            <img src="/new_year/new_year_hat.png" alt="" style={{
                width:'100%',
                height:'100%'
            }}/>
        </div>
    )
}

export default NewYearHat;