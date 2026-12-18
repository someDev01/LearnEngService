
export const deviceType = {
    LARGE_DESKTOP: 'LARGE_DESKTOP',
    DESKTOP: 'DESKTOP',
    LAPTOP: 'LAPTOP',
    TABLET: 'TABLET',
    MOBILE: 'MOBILE',
}

export const getScreenResolution = () => {
    const width = window.innerWidth;

    if(width >= 1920) return deviceType.LARGE_DESKTOP;
    if(width >= 1440) return deviceType.DESKTOP;
    if(width >= 1024) return deviceType.LAPTOP;;
    if(width >= 768) return deviceType.TABLET;

    return deviceType.MOBILE;
}