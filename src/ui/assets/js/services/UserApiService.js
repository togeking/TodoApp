/**
 * UserApiService
 * /api/user エンドポイントへの通信を担当するクラス。
 */
class UserApiService {
    constructor(baseUrl) {
        this.baseUrl = baseUrl;
    }

    /**
     * ユーザー登録
     * POST /api/user/register
     * @param {string} email
     * @param {string} firstName
     * @param {string} lastName
     * @returns {Promise<UserResponse>}
     */
    async register(email, firstName, lastName) {
        const response = await axios.post(`${this.baseUrl}/api/user/register`, {
            email,
            firstName,
            lastName,
        });
        return response.data;
    }

    /**
     * メールアドレスでユーザー検索
     * GET /api/user/search?email=...
     * @param {string} email
     * @returns {Promise<UserResponse>}
     */
    async searchByEmail(email) {
        const response = await axios.get(`${this.baseUrl}/api/user/search`, {
            params: { email },
        });
        return response.data;
    }

    /**
     * ユーザー一覧取得
     * GET /api/user/list
     * @returns {Promise<UserResponse[]>}
     */
    async getAllUsers() {
        const response = await axios.get(`${this.baseUrl}/api/user/list`);
        return response.data;
    }
}
