window.downloadFileFromStream = async function (fileName, streamRef) {
    const arrayBuffer = await streamRef.arrayBuffer();
    const blob = new Blob([arrayBuffer], { type: 'application/octet-stream' });

    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.style.display = 'none';
    a.href = url;
    a.download = fileName;
    document.body.appendChild(a);
    a.click();
    window.URL.revokeObjectURL(url);
    document.body.removeChild(a);
};

window.userSettingsInterop = {
    load: () => {
        try {
            return localStorage.getItem('skyEditor.userSettings');
        } catch {
            return null;
        }
    },
    save: (json) => {
        try {
            localStorage.setItem('skyEditor.userSettings', json);
        } catch {
            // Ignore storage errors (e.g. private browsing quota)
        }
    }
};

window.themeInterop = {
    isDarkMode: () => {
        return window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches;
    },
    setTheme: (isDark) => {
        document.documentElement.setAttribute('data-bs-theme', isDark ? 'dark' : 'light');
    },
    listenForThemeChanges: (dotNetHelper) => {
        const mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');
        mediaQuery.addEventListener('change', (e) => {
            dotNetHelper.invokeMethodAsync('OnSystemThemeChanged', e.matches);
        });
    }
};