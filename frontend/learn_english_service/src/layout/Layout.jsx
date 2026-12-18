import { Outlet } from "react-router-dom";
import Header from "../widgets/header/Header";
import { deviceType, getScreenResolution } from "../utils/resolution/getScreenResolution";
import Menu from './../features/navigation_menu/components/menu/Menu';
import { useSelector } from "react-redux";


function Layout(){

    const currentDevice = getScreenResolution();
    const user = useSelector(state => state.auth.user);

    return(
        <>
            <Header/>
            <Outlet/>
            {user && currentDevice === deviceType.MOBILE && <Menu/>}
        </>
    )
}

export default Layout;