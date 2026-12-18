import ButtonX from '../../ui/button_x/ButtonX';
import styles from '../side_bar/side_bar.module.css';
import { BookMarkedIcon, Headphones, HomeIcon, PlayCircleIcon, User } from 'lucide-react';
import { useEffect, useState } from 'react';
import { useDispatch } from 'react-redux';
import { openModalTraining } from '../../redux/slices/modalSlice';
import MenuItem from '../../features/navigation_menu/components/menu_item/MenuItem';

function SideBar({isOpen, onClose}){
    
    const [isOpening, setIsOpening] = useState(false);

    const dispatch = useDispatch();

    useEffect(() => {
        if(isOpen)
            requestAnimationFrame(() => setIsOpening(true));
        else setIsOpening(false);
    }, [isOpen]);

    const iconSizeValue = 18;
    const titleSizeValue = 16;

    const onOpenTraining = () => {
        dispatch(openModalTraining());
        onClose();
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
        <div className={`${styles.overlay} ${isOpening ? styles.overlayOpen : ''}`} onClick={onClose}>
            <aside className={`${styles.side_bar} ${isOpening ? styles.open : ''}`}>
                <ButtonX onClick={onClose}/>
                <nav>
                    {items.map(item => (
                        <MenuItem
                            key={item.to}
                            {...item}
                            purpose="side"
                        />
                    ))}
                </nav>
            </aside>
        </div>
    )
}

export default SideBar;