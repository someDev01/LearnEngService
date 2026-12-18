import { isNewYearSeason } from '../../utils/season/season';
import styles from '../logo/logo.module.css';
import NewYearHat from '../new_year_hat/NewYearHat';

function Logo({title}){

    const firstPart = title.slice(0, 2);
    const secondPart = title.slice(2);

    const isNewYear = isNewYearSeason();

    return(
        <div className={styles.logo}>
            {isNewYear && (<NewYearHat/>)}
            <p className={styles.title}>{firstPart}<span>{secondPart}</span></p>
        </div>
    )
}

export default Logo;