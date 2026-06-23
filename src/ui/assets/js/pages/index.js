/** API サーバーのベース URL */
const API_BASE_URL = 'http://localhost:5052';

document.addEventListener('DOMContentLoaded', () => {
    const apiService = new UserApiService(API_BASE_URL);
    const renderer = new FormRenderer();
    const controller = new IndexPageController(apiService, renderer);
    controller.init();
});
