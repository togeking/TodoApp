/**
 * FormRenderer
 * フォームの表示切替・アラートメッセージ描画を担当するクラス。
 */
class FormRenderer {
    constructor() {
        this.loginFormEl = document.getElementById('loginForm');
        this.registerFormEl = document.getElementById('registerForm');
    }

    /** ログインフォームを表示し、登録フォームを非表示にする */
    showLogin() {
        this.loginFormEl.classList.remove('d-none');
        this.registerFormEl.classList.add('d-none');
        this._clearMessages();
    }

    /** 登録フォームを表示し、ログインフォームを非表示にする */
    showRegister() {
        this.loginFormEl.classList.add('d-none');
        this.registerFormEl.classList.remove('d-none');
        this._clearMessages();
    }

    /** ログイン／登録フォームを切り替える */
    toggleForms() {
        this.loginFormEl.classList.toggle('d-none');
        this.registerFormEl.classList.toggle('d-none');
        this._clearMessages();
    }

    /**
     * エラーメッセージを表示する
     * @param {string} formId
     * @param {string} message
     */
    showError(formId, message) {
        this._renderAlert(formId, message, 'alert-danger');
    }

    /**
     * 成功メッセージを表示する
     * @param {string} formId
     * @param {string} message
     */
    showSuccess(formId, message) {
        this._renderAlert(formId, message, 'alert-success');
    }

    /**
     * ボタンのローディング状態を切り替える
     * @param {HTMLButtonElement} btn
     * @param {boolean} loading
     */
    setButtonLoading(btn, loading) {
        if (loading) {
            btn.dataset.originalText = btn.textContent;
            btn.disabled = true;
            btn.textContent = '処理中...';
        } else {
            btn.disabled = false;
            btn.textContent = btn.dataset.originalText ?? btn.textContent;
        }
    }

    _renderAlert(formId, message, typeClass) {
        this._clearMessages();
        const cardBody = document.querySelector(`#${formId} .card-body`);
        const alert = document.createElement('div');
        alert.className = `alert ${typeClass} mt-3`;
        alert.setAttribute('role', 'alert');
        alert.textContent = message;
        cardBody.appendChild(alert);
    }

    _clearMessages() {
        document.querySelectorAll('.alert').forEach(el => el.remove());
    }
}
