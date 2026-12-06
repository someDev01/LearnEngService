import { useEffect, useState } from "react";
import { toast } from "react-toastify";
import { translateApi } from "../../../../api/translate";
import Modal from "../../../../modal/Modal";
import ButtonX from "../../../../ui/button_x/ButtonX";
import ButtonAdded from "../../../../ui/button_added/ButtonAdded";
import styles from '../word_popup/word_popup.module.css';
import SelectedWord from "../selected_word/SelectedWord";
import ContextBlock from "../context_block/ContextBlock";
import ButtonAddNoteOrContext from "../../../../ui/button_add/ButtonAddNoteOrContext";

function WordPopUp({isOpen, word, onAddNoteWithContext, onAddNoteContext, onClose, noteCreating, contextCreating, onHasWordInNotes, onHasWordContext, context, youtubeVideoId, durationContext}){
    const [loading, setLoading] = useState(false);
    const [translation, setTranslation] = useState('показать перевод');
    const [isShowedTranslation, setIsShowedTranslation] = useState(false);

    const isWordSaved = onHasWordInNotes(word);
    const isContextSaved = onHasWordContext(word, context, youtubeVideoId);

    const handleShowTranslation = async(word) => {
            if(isShowedTranslation) {
                return;
            };
    
            setLoading(true);
            const response = await translateApi.showTranslation(word);
    
            if(response.success){
                setTranslation(response.data);
            }
            else{
                toast.error(response.error);
            }
            setLoading(false);
            setIsShowedTranslation(true);
    };

    useEffect(() => {
        if(!isOpen){
            setTranslation('показать перевод')
            setIsShowedTranslation(false);
            setLoading(false);
        }
    }, [isOpen])

    return(
        <Modal isOpen={isOpen}>
            <div className={styles.popup}>
                <div className={styles.header_part}>
                    <SelectedWord word={word} isWordSaved={isWordSaved}/>
                    <ButtonX onClick={onClose}/>
                </div>
                <div className={styles.translation_part} onClick={() => handleShowTranslation(word)}>
                    {loading ? <p>загрузка...</p> : <p>{translation}</p>}
                </div>
                <ContextBlock context={context} isWordSaved={isWordSaved} isContextSaved={isContextSaved} durationContext={durationContext}/>
                {word && onHasWordInNotes(word) ? 
                    context && onHasWordContext(word, context, youtubeVideoId) ? 
                    <ButtonAdded text="Контекст уже есть"/> : 
                    <ButtonAddNoteOrContext 
                        text="+ Добавить контекст"
                        selectedText={word}
                        onAct={onAddNoteContext}
                        creating={contextCreating}
                    /> : 
                    <ButtonAddNoteOrContext 
                        text="+ Добавить заметку"
                        selectedText={word}
                        onAct={onAddNoteWithContext}
                        creating={noteCreating}
                    />}
            </div>
        </Modal>
    )
}

export default WordPopUp;