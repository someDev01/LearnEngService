import styles from '../opportunites/opportunies.module.css';
import Opportunity from '../../ui/oppotrunity/Opportunity';

function Opportunites(){

    const options = [
        {
            title: 'Короткие видео',
            content: 'Изучай английский с помощью коротких YouTube-видео, выбирая контент по своему уровню и интересам.',
            type: 'clip',
        },
        {
            title: 'Личный словарь',
            content: 'Сохраняй новые слова в своем словаре, возвращайся к ним в любое время и повторяй, чтобы не забывать выученное.',
            type: 'dict',
        },
        {
            title: 'Слова в контексте',
            content: 'Нажимай на незнакомые слова в субтитрах и добавляй их в словарь с переводом и контекстом, чтобы лучше запоминать и понимать их в речи.',
            type: 'subs',
        },
        {
            title: 'Тренировка на слух',
            content: 'Слушай произношение слов и собирайте их по буквам, чтобы лучше запоминать написание и понимать речь на слух.',
            type: 'train',
        }
    ];

    return(
        <div className={styles.opportunites}>
            <header className={styles.how_work_info}>
                <p>Возможности сервиса</p>
            </header>
            <div className={styles.cards}>
                {options.map((op, index) => (
                    <Opportunity
                        key={index}
                        index={index}
                        title={op.title}
                        type={op.type}
                        description={op.content}
                    />
                ))}
            </div>
        </div>
    )
}

export default Opportunites;