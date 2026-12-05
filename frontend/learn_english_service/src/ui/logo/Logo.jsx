import styles from '../logo/logo.module.css';

function Logo({title}){

    const firstPart = title.slice(0, 2);
    const secondPart = title.slice(2);

    return(
        <div className={styles.logo}>
            <p className={styles.title}>{firstPart}<span>{secondPart}</span></p>
        </div>
    )
}

export default Logo;