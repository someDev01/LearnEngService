import styles from '../footer/footer.module.css';

function Footer(){
    return(
        <div className={styles.footer}>
            <div className={styles.content}>
                <div className={styles.desc_block}>
                    <p className={styles.logo}>VoClipy</p>
                    <p>© 2026 VoClipy · Независимый образовательный проект</p>
                </div>
                <div className={styles.contact}>
                    <p>Обратная связь</p>
                    <p>Конфиденциальность</p>
                </div>
            </div>
        </div>
        
    )
}

export default Footer;