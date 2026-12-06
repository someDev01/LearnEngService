import styles from '../context_block/context_block.module.css';
import ContextHeader from "../context_header/ContextHeader";
import Context from "../context/Context";
import ContextDuration from '../context_duration/ContextDuration';

function ContextBlock({context, isWordSaved, isContextSaved, durationContext}){

    const {hours, minutes, seconds} = durationContext;

    return(
        <article className={styles.context_card}>
            <ContextHeader title={isWordSaved ? isContextSaved ? "Сохраненный контекст" : "Новый контекст" : "Контекст из видео"}/>
            <Context context={context}/>
            <ContextDuration hours={hours} minutes={minutes} seconds={seconds}/>
        </article>
    )
}

export default ContextBlock;