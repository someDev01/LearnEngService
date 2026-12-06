import styles from '../video_player/video_player.module.css';
import YoutubePlayer from '../../ui/youtube_player/YoutubePlayer';
import Controls from '../../ui/controls/Controls';
import { useEffect, useState } from 'react';
import SubtitlesPanel from '../../ui/subtitles_panel/SubtitlesPanel';
import { useDispatch, useSelector } from 'react-redux';
import { closeModalWordPopup, openModalWordPopup, closeVideoModal } from '../../redux/slices/modalSlice';
import { parseSrt } from './../../utils/parse_subtitles/parseSrt';
import { videoPlayerApi } from '../../api/videoPlayer';
import { toast } from 'react-toastify';
import { formatTime } from '../../utils/format_time/formatTime';
import { noteApi } from '../../api/note';
import VideoPlayerHeader from '../../features/player/components/video_player_header/VideoPlayerHeader';
import { useLocation } from 'react-router-dom';
import WordPopUp from '../../features/popup/components/word_popup/WordPopUp';
import { noteContextApi } from '../../features/context/api/noteContext';


function VideoPlayer(){

    const dispatch = useDispatch();
    const isOpenPopup = useSelector(state => state.modal.isOpenModalWordPopup);    

    const [currentTime, setCurrentTime] = useState(0);
    const [player, setPlayer] = useState(null);
    const [data, setData] = useState(null);
    const [usersNotes, setUsersNotes] = useState([]);
    const [noteCreating, setNoteCreating] = useState(false);
    const [contextCreating, setContextCreating] = useState(false);
    const [selectedWord, setSelectedWord] = useState(null); 

    const location = useLocation();

    const video = location.state?.video;  

    const onHasWordInNotes = (word) => {
        if(!word) return false;
        return usersNotes.some(note => note.word.toLowerCase() === word.toLowerCase());
    }

    const onHasWordContext = (word, context, youtubeVideoId) => {
        if(!word || !context) return;

        const note = usersNotes.find(n => n.word.toLowerCase() === word.toLowerCase());
        if(!note) return;

        return note.source?.find(s => 
            s.youtubeVideoId === youtubeVideoId && 
            s.context === context
        );
    }

    const [subtitles, setSubtitles] = useState({
        en:[],
        ru:[]
    });
    const currentEn = subtitles.en.findLast(s => currentTime >= s.start && currentTime <= s.end) || null;
    const currentRu = subtitles.ru.findLast(s => currentTime >= s.start && currentTime <= s.end) || null;

    const [isShowedEn, setIsShowedEn] = useState(true);
    const [isShowedRu, setIsShowedRu] = useState(true);

    const onToggleEn = () => {setIsShowedEn(prev => !prev)};
    const onToggleRu = () => {setIsShowedRu(prev => !prev)};    

    const closeWordPopup = () => {
        dispatch(closeModalWordPopup());
        setSelectedWord('');
    }

    const addWordWithContextToNote = async(text) => {
        setNoteCreating(true);

        const {hours, minutes, seconds} = formatTime(currentTime);

        const context = currentEn?.text;
           
        const response = await noteApi.createNoteWithContext(
            video?.id,
            data.youtubeId,
            data.youtubeVideoTitle,
            hours,
            minutes,
            seconds,
            text,
            context
        );        

        if(response.success){
            toast.success("Заметка создана")
            setUsersNotes(prev => [...prev, response.data]);
        }
        else{
            toast.error(response.error);
            setNoteCreating(false);
        }

        setNoteCreating(false);
    }

    const addContextToNote = async(word) => {
        const note = usersNotes.find(n => n.word.toLowerCase() === word.toLowerCase());
        if(!note) return;

        setContextCreating(true);

        const {hours, minutes, seconds} = formatTime(currentTime);

        const context = currentEn?.text;

        const response = await noteContextApi.addNoteContext(
            note.id,
            video?.id,
            data.youtubeId,
            data.youtubeVideoTitle,
            context,
            hours,
            minutes,
            seconds
        );

        if(response.success){
            setUsersNotes(prev => prev.map(n => n.id === note.id ? 
                {...n, source: [...(n.source ?? []), response.data]} : n));
            toast.success("Контекст добавлен");
        }
        else{
            toast.error(response.error);
        }

        setContextCreating(false);
    };

    const handleWordClick = (word) => {
        setSelectedWord(word);
        player?.pauseVideo?.();
        dispatch(openModalWordPopup());
    }

    const loadSubtitles = async(subtitles) => {

        const enSub = subtitles.find(s => s.languageCode.toLowerCase() === 'en');
        const ruSub = subtitles.find(s => s.languageCode.toLowerCase() === 'ru');

        if(!enSub && !ruSub) return;

        const enText = enSub?.value ?? "";
        const ruText = ruSub?.value ?? "";

        const en = parseSrt(enText);
        const ru = parseSrt(ruText);
        
        setSubtitles({en, ru});
    }

    useEffect(() => {        
        const fetchVideoPlayer = async(id) => {
                const [responseVideoPlayer, responseUsersNotes] = await Promise.all([
                    videoPlayerApi.getByVideoId(id),
                    noteApi.getDictionary()
                ]);

                if(responseVideoPlayer.success){
                    setData(responseVideoPlayer.data); 
                    await loadSubtitles(responseVideoPlayer.data.subtitles);

                    if(responseUsersNotes.success){
                        setUsersNotes(responseUsersNotes.data);
                    }
                    
                }
                else{
                    toast.error("Ошибка сервера");
                    dispatch(closeVideoModal());
                    setUsersNotes([]);
                    return;
                }
            }
            fetchVideoPlayer(video?.id);
    }, [video?.id, dispatch]);    
    
    return(
        <>
            <div className={styles.video_container}>                
                <VideoPlayerHeader video={video}/>
                <YoutubePlayer 
                    youtubeId={video?.youtubeId}
                    onTimeChange={setCurrentTime}
                    onPlayerReady={setPlayer}
                    startTime={video.startTime}
                />
                <Controls
                    onToggleEn={onToggleEn}
                    onToggleRu={onToggleRu}
                    isShowedEn={isShowedEn}
                    isShowedRu={isShowedRu}
                />
                <div className={styles.content}>
                    <SubtitlesPanel
                        isShowedEn={isShowedEn}
                        isShowedRu={isShowedRu}
                        textEn={currentEn?.text}
                        textRu={currentRu?.text}
                        onWordClick={handleWordClick}
                        onHasWordInNotes={onHasWordInNotes}
                        onHasWordContext={onHasWordContext}
                        youtubeVideoId={video.id}
                    />  
                </div>
            </div>

            <WordPopUp 
                isOpen={isOpenPopup} 
                word={selectedWord} 
                onAddNoteWithContext={addWordWithContextToNote}
                onAddNoteContext={addContextToNote}
                onClose={closeWordPopup}
                noteCreating={noteCreating}
                contextCreating={contextCreating}
                setWord={setSelectedWord}
                onHasWordInNotes={onHasWordInNotes}
                onHasWordContext={onHasWordContext}
                context={currentEn?.text}
                youtubeVideoId={video.id}
                durationContext={formatTime(currentTime)}
            />
        </>
    )
}

export default VideoPlayer;