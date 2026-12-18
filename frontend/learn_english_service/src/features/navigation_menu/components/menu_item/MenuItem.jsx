import { NavLink } from "react-router-dom";
import styles from './menu_item.module.css';

function MenuItem({to, title, Icon, onAction, iconSize, titleSize, purpose}){

    if(onAction){
        return (
            <div onClick={onAction} className={`${styles.nav_btn} ${styles[purpose]}`}>
                <Icon size={iconSize} color={"#e2e2e2"}/>
                <p className={styles.item_title} style={{
                    fontSize: `${titleSize}px`,
                    color: '#e2e2e2'
                    }}>{title}</p>
            </div>
        )
    }

    return(
        <NavLink
            to={to}
            className={({isActive}) => (`${styles.nav_btn} ${styles[purpose]} ${isActive ? styles.active : ''}`)}
        >
            {({isActive}) => (
                <>
                    <Icon
                        size={iconSize}
                        color={isActive ? "#ff5e00" : "#e2e2e2"}
                    />
                    <p className={styles.item_title} style={{
                        color: isActive ? '#ff5e00' : '#e2e2e2',
                        fontSize: `${titleSize}px`
                        }}>{title}</p>
                </>
            )}
        </NavLink>
    )
}
 
export default MenuItem;