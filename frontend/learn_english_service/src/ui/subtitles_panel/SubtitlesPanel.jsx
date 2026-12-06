import { Paperclip } from 'lucide-react';
import styles from '../subtitles_panel/subtitles_panel.module.css';

function SubtitlesPanel({isShowedEn, isShowedRu, textEn, textRu, onWordClick, onHasWordInNotes, onHasWordContext, youtubeVideoId})  {
  const words = (textEn || "").trim().split(/\s+/).filter(Boolean);

  const handleWordClick = (word, e) => {
    e.stopPropagation();
    onWordClick?.(word);
  };

  return (
    <div className={styles.subtitles_panel}>
      <div className={styles.track}>
        {isShowedEn && (
          <div className={styles.subtitles_row}>
            <span className={styles.language}>en</span>

            <div className={styles.words_line}>
              {words.map((word, index) => {
                const one = word;
                const prevTwo = index > 0 ? `${words[index - 1]} ${word}` : null;
                const prevThree = index > 1 ? `${words[index - 2]} ${words[index - 1]} ${word}` : null;
                const two = index < words.length - 1 ? `${word} ${words[index + 1]}` : null;
                const three = index < words.length - 2 ? `${word} ${words[index + 1]} ${words[index + 2]}` : null;

                const isHighlighted =
                  onHasWordInNotes(one) ||
                  (two && onHasWordInNotes(two)) ||
                  (three && onHasWordInNotes(three)) ||
                  (prevTwo && onHasWordInNotes(prevTwo)) ||
                  (prevThree && onHasWordInNotes(prevThree));
                
                const ishasLinked = onHasWordContext(word, textEn, youtubeVideoId);

                return (
                  <span
                    key={index}
                    className={styles.word_item}
                    onClick={(e) => handleWordClick(word, e)}
                    style={{ color: isHighlighted ? '#ffc7a2': 'white' }}
                  >
                    {word}
                    {index < words.length - 1 ? ' ' : ''}
                    {ishasLinked && <Paperclip size={12} style={{position:'absolute', top:'-5px', right:'-2px', color:'#979797'}}/>}
                  </span>
                );
              })}
            </div>
          </div>
        )}

        {isShowedRu && (
          <div className={styles.subtitles_row}>
            <span className={styles.language}>ru</span>
            <div className={styles.words_line}>
              <span className={styles.ru_text}>{textRu}</span>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}


export default SubtitlesPanel;