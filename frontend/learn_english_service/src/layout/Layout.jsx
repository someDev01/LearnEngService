import { Outlet } from "react-router-dom";
import Header from "../widgets/header/Header";
import { deviceType, getScreenResolution } from "../utils/resolution/getScreenResolution";
import Menu from './../features/navigation_menu/components/menu/Menu';


function Layout(){

    const currentDevice = getScreenResolution();

    return(
        <>
            <Header/>
            <Outlet/>
            {currentDevice === deviceType.MOBILE && <Menu/>}
        </>
    )
}

export default Layout;