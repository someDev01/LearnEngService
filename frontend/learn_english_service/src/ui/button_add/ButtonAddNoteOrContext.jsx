import styles from '../button_add/button_add.module.css';
import ContinueButtonLoader from '../button_loader/ContinueButtonLoader';

function ButtonAddNoteOrContext({text, selectedText, onAct, creating}){
    return(
        <div 
            className={styles.button_add}
            onClick={() => {
                if(creating) return;
                onAct(selectedText)
            }}
        >
            <p>{creating ? <ContinueButtonLoader/> : text}</p>
        </div>
    )
}

export default ButtonAddNoteOrContext;