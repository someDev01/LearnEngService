import styles from '../selected_word/selected_word.module.css';

function SelectedWord({word, isWordSaved}){
    return(
        <div className={styles.word_block}>
            <p className={styles.word}>{word}</p>
            <p className={styles.status} style={{color: isWordSaved ? '#67e888' : '#9b9b9b'}}>{isWordSaved ? 'Уже в словаре' : 'Новая заметка'}</p>
        </div>
    )
}

export default SelectedWord;