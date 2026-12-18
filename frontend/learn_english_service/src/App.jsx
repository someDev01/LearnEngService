import Layout from './layout/Layout'
import HomePage from './pages/home/HomePage';
import { Navigate, Outlet, Route, Routes } from 'react-router-dom';
import { useSelector } from 'react-redux';
import { useAuthMe } from './hooks/auth_me/useAuthMe';
import { useEffect, useState } from 'react';
import DictionaryPage from './pages/dictionary/DictionaryPage';
import ContentPage from './pages/content/ContentPage';
import NotificationToast from './ui/notif_toast/NotificationToast';
import ProfilePage from './features/profile/page/ProfilePage';
import VideoPlayer from './widgets/video_player/VideoPlayer';
import { isNewYearSeason } from './utils/season/season';
import CustomSnowFall from './widgets/custom_snowfall/CustomSnowFall';


function App() {

  const {loading} = useAuthMe();
  const user = useSelector(state => state.auth.user);
  const isAuth = !!user;

  const [showLoader, setShowLoader] = useState(true);

  const isNewYear = isNewYearSeason();

  useEffect(() => {
    if(!loading){
      const timer = setTimeout(() => {
        setShowLoader(false);
      }, 400);

      return () => clearTimeout(timer);
    }
  }, [loading])

  if(showLoader || loading){
      return <div className="" style={{display: 'flex', justifyContent: 'center', color: 'white'}}><p>Идет загрузка...</p></div>
  }

  return (
    <>
      {isNewYear && (
        <CustomSnowFall snowflakeCount={12}/>
      )}
      <Routes>
          <Route element={<Layout/>}>
            <Route path='/' element={<HomePage/>}/> 
            <Route element={<ProtectedRoute isAuth={isAuth}/>}>
              <Route path='/videos/' element={<ContentPage/>}/>
              <Route path='/dictionary' element={<DictionaryPage/>}/>
              <Route path='/profile' element={<ProfilePage/>}/>
              <Route path='video-player' element={<VideoPlayer/>}/>
            </Route>
          </Route>
      
          <Route path='*' element={<p style={{color: 'white'}}>Страница не найдена</p>}/>
      </Routes>

      <NotificationToast/>
    </>
  )
}

export default App

function ProtectedRoute({isAuth}){
  
  if(!isAuth)
    return <Navigate to='/' replace/>

  return <Outlet/>
}

function PublicRoute({isAuth}){
  if(isAuth){
    return <Navigate to='/main' replace/>
  }

  return <Outlet/>
}