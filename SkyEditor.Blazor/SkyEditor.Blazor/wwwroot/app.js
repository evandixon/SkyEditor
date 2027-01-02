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

window.localStorageInterop = {
    getItem: (key) => {
        try {
            return localStorage.getItem(key);
        } catch {
            return null;
        }
    },
    setItem: (key, value) => {
        try {
            localStorage.setItem(key, value);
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

window.unsavedChangesInterop = {
    hasUnsavedChanges: false,
    forceClosing: false,
    isPrompting: false,
    dotNetHelper: null,
    isElectron: () => navigator.userAgent.includes('Electron'),
    register: (dotNetHelper) => {
        window.unsavedChangesInterop.dotNetHelper = dotNetHelper;
    },
    unregister: () => {
        window.unsavedChangesInterop.dotNetHelper = null;
    },
    setHasUnsavedChanges: (value) => {
        window.unsavedChangesInterop.hasUnsavedChanges = !!value;
    },
    forceClose: () => {
        window.unsavedChangesInterop.forceClosing = true;
        window.unsavedChangesInterop.hasUnsavedChanges = false;
        window.close();
    }
};

window.addEventListener('beforeunload', (e) => {
    const interop = window.unsavedChangesInterop;
    if (!interop.forceClosing && interop.hasUnsavedChanges) {
        e.preventDefault();
        e.returnValue = '';

        if (interop.isElectron() && interop.dotNetHelper && !interop.isPrompting) {
            interop.isPrompting = true;
            interop.dotNetHelper.invokeMethodAsync('OnBeforeWindowClose')
                .catch(() => { })
                .finally(() => {
                    interop.isPrompting = false;
                });
        }
    }
});