import api from "./api";

export interface AuthUser {
  email: string;
  role: "Admin" | "Staff";
  expiresAtUtc: string;
}

interface AuthResponse extends AuthUser {
  token: string;
}

const TOKEN_KEY = "token";
const USER_KEY = "user";

export const authService = {
  async login(email: string, password: string) {
    const { data } = await api.post<AuthResponse>("/auth/login", {
      email,
      password,
    });
    localStorage.setItem(TOKEN_KEY, data.token);
    localStorage.setItem(
      USER_KEY,
      JSON.stringify({
        email: data.email,
        role: data.role,
        expiresAtUtc: data.expiresAtUtc,
      }),
    );
    return data;
  },

  logout() {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
  },

  getUser(): AuthUser | null {
    try {
      return JSON.parse(localStorage.getItem(USER_KEY) ?? "null");
    } catch {
      return null;
    }
  },

  isLoggedIn(): boolean {
    const user = this.getUser();
    if (!localStorage.getItem(TOKEN_KEY) || !user) return false;
    return new Date(user.expiresAtUtc).getTime() > Date.now();
  },
};
