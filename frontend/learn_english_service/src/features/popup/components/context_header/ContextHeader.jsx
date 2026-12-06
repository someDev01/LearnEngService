import { Video } from "lucide-react";
import styles from '../context_header/context_header.module.css';

function ContextHeader({title}){
    return(
        <header className={styles.title_part}>
            <Video size={16} color="#fcb585"/>
            <p>{title}</p>
        </header>
    )
}

export default ContextHeader;