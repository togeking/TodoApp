/**
 * IndexPageController
 * トップページのフォーム操作・イベント管理を担当するクラス。
 * FormRenderer（描画）と UserApiService（通信）を統括する。
 */
class IndexPageController {
    /**
     * @param {UserApiService} apiService
     * @param {FormRenderer} renderer
     */
    constructor(apiService, renderer) {
        this.api = apiService;
        this.renderer = renderer;
    }

    /** イベントリスナーを登録してページを初期化する */
    init() {
        this._bindToggleLinks();
        this._bindLoginForm();
        this._bindRegisterForm();
    }

    _bindToggleLinks() {
        document.querySelectorAll('[data-action="toggle-form"]').forEach(el => {
            el.addEventListener('click', e => {
                e.preventDefault();
                this.renderer.toggleForms();
            });
        });
    }

    _bindLoginForm() {
        const form = document.querySelector('#loginForm form');
        form.addEventListener('submit', async e => {
            e.preventDefault();
            const email = document.getElementById('loginEmail').value.trim();
            const btn = form.querySelector('button[type="submit"]');

            this.renderer.setButtonLoading(btn, true);
            try {
                const user = await this.api.searchByEmail(email);
                this.renderer.showSuccess(
                    'loginForm',
                    `ようこそ、${user.lastName} ${user.firstName} さん！`
                );
            } catch (err) {
                const message = err.response?.data ?? 'ログインに失敗しました。';
                this.renderer.showError('loginForm', message);
            } finally {
                this.renderer.setButtonLoading(btn, false);
            }
        });
    }

    _bindRegisterForm() {
        const form = document.querySelector('#registerForm form');
        form.addEventListener('submit', async e => {
            e.preventDefault();
            const email = document.getElementById('registerEmail').value.trim();
            const firstName = document.getElementById('firstName').value.trim();
            const lastName = document.getElementById('lastName').value.trim();
            const btn = form.querySelector('button[type="submit"]');

            this.renderer.setButtonLoading(btn, true);
            try {
                const user = await this.api.register(email, firstName, lastName);
                this.renderer.showSuccess(
                    'registerForm',
                    `登録完了！${user.lastName} ${user.firstName} さん、ようこそ！`
                );
                form.reset();
            } catch (err) {
                const message = err.response?.data ?? '登録に失敗しました。';
                this.renderer.showError('registerForm', message);
            } finally {
                this.renderer.setButtonLoading(btn, false);
            }
        });
    }
}
