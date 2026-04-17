/**
 * TestStepBanner.razor.js
 * Obsługuje komunikację localStorage ↔ Blazor dla banneru testów Playwright
 */

export function setupTestBannerListener(dotnetRef) {
    // Funkcja do odczytania i zaktualizowania stanu z localStorage
    const updateFromStorage = () => {
        const testName = localStorage.getItem('__test_name');
        const stepDesc = localStorage.getItem('__test_step');
        const isActive = localStorage.getItem('__test_active') === '1';

        console.log('[TestBanner]', { testName, stepDesc, isActive });

        if (dotnetRef) {
            dotnetRef.invokeMethodAsync('OnTestBannerChanged', testName, stepDesc, isActive);
        }
    };

    // Nasłuchuj zmian w localStorage (inny tab/okno)
    window.addEventListener('storage', (e) => {
        if (e.key === '__test_name' || e.key === '__test_step' || e.key === '__test_active') {
            updateFromStorage();
        }
    });

    // Nasłuchuj custom eventos z testów Playwright
    window.addEventListener('testStepChanged', (e) => {
        if (e.detail) {
            const testName = e.detail.testName || localStorage.getItem('__test_name');
            const stepDesc = e.detail.stepDescription || localStorage.getItem('__test_step');
            const isActive = e.detail.isActive !== false;

            if (dotnetRef) {
                dotnetRef.invokeMethodAsync('OnTestBannerChanged', testName, stepDesc, isActive);
            }
        }
    });

    // Nasłuchuj czyszczenia banneru
    window.addEventListener('testStepCleared', () => {
        if (dotnetRef) {
            dotnetRef.invokeMethodAsync('OnTestBannerChanged', null, null, false);
        }
    });

    // Odczytaj początkowy stan z localStorage przy wczytywaniu
    updateFromStorage();
}
