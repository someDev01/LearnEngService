import { Link } from 'react-router-dom';
import styles from '../header/header.module.css';
import Logo from '../../ui/logo/Logo';
import ButtonMenu from '../../ui/button_menu/ButtonMenu';
import { useDispatch, useSelector } from 'react-redux';
import { closeMenu, openMenu } from '../../redux/slices/menuSlice';
import AuthFlow from '../auth/AuthFlow';
import TrainingModal from '../training/TrainingModal';
import SideBar from '../side_bar/SideBar';
import { deviceType, getScreenResolution } from '../../utils/resolution/getScreenResolution';

function Header(){

    const currentDevice = getScreenResolution();
    const user = useSelector(state => state.auth.user);

    const isOpenMenu = useSelector(state => state.menu.isOpenMenu);
    const isOpenAuth = useSelector(state => state.modal.isOpenModalAuth);
    const isOpenTraining = useSelector(state => state.modal.isOpenModalTraining);
    const dispatch = useDispatch();

    const onOpen = () => {dispatch(openMenu());};
    const onClose = () => {dispatch(closeMenu());};

    return(
        <>
            <div className={styles.header__container} style={{
                backgroundColor: currentDevice !== deviceType.MOBILE ? '#111111' : '#0a0a0a'
            }}>
                <div className={styles.header_line}>
                    <Link to='/' style={{textDecoration: 'none'}} replace>
                        <Logo title="VoClipy"/>
                    </Link>
                    {user && currentDevice !== deviceType.MOBILE && <ButtonMenu onOpen={onOpen}/>}
                </div>
            </div>
            {isOpenMenu && <SideBar isOpen={isOpenMenu} onClose={onClose}/>}
            {isOpenAuth && <AuthFlow isOpen={isOpenAuth}/>}
            {isOpenTraining && <TrainingModal isOpen={isOpenTraining}/>}
        </>
    )
}

export default Header;