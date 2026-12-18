import { BookMarkedIcon, Headphones, HomeIcon, PlayCircleIcon, User } from "lucide-react";
import MenuItem from "../menu_item/MenuItem";
import styles from './menu.module.css';
import { useDispatch } from "react-redux";
import { openModalTraining } from "../../../../redux/slices/modalSlice";

function Menu(){

    const dispatch = useDispatch();

    const iconSizeValue = 18;
    const titleSizeValue = 12;

    const onOpenTraining = () => {
        dispatch(openModalTraining());
    };

    const items = [
        {
            to: "/",
            title: "Главная",
            Icon: HomeIcon,
            onAction: null,
            iconSize: iconSizeValue,
            titleSize: titleSizeValue
        },
        {
            to: "/videos",
            title: "Видео",
            Icon: PlayCircleIcon,
            onAction: null,
            iconSize: iconSizeValue,
            titleSize: titleSizeValue
        },
        {
            to:'',
            title: "Тренировка",
            Icon: Headphones,
            onAction: onOpenTraining,
            iconSize: iconSizeValue,
            titleSize: titleSizeValue
        },
        {
            to: "/dictionary",
            title: "Словарь",
            Icon: BookMarkedIcon,
            onAction: null,
            iconSize: iconSizeValue,
            titleSize: titleSizeValue
        },
        {
            to: "/profile",
            title: "Профиль",
            Icon: User,
            iconSize: iconSizeValue,
            titleSize: titleSizeValue
        }
    ];

    return(
        <nav className={styles.menu}>
            {
                items.map(item => (
                    <MenuItem
                        to={item.to}
                        {...item}
                        purpose="bottom"
                    />
                ))
            }
        </nav>
    )
}

export default Menu;