import { isNewYearSeason } from '../../utils/season/season';
import styles from '../hero_img/hero_img.module.css';

function HeroImg(){

    const isNewYear = isNewYearSeason();

    return(
        <div className={styles.hero_img}>
            <img 
                src={isNewYear ? "/hero/hero_with_hat.png" : "/hero/hero.png"}
                alt=""
            />
        </div>
    )
}

export default HeroImg;