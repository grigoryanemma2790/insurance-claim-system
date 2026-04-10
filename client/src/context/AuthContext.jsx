import { createContext, useState, useEffect } from "react";
import api from "../services/api";
import { logoutRequest } from "../services/auth";

export const AuthContext = createContext();

export const AuthProvider = ({ children }) => {
  const [accessToken, setAccessToken] = useState(
    localStorage.getItem("accessToken")
  );

  const [user, setUser] = useState(
    JSON.parse(localStorage.getItem("user") || "null")
  );

  useEffect(() => {
    if (accessToken) {
      api.defaults.headers.common[
        "Authorization"
      ] = `Bearer ${accessToken}`;
    }
  }, [accessToken]);

  const login = (token, userData) => {
    localStorage.setItem("accessToken", token);
    localStorage.setItem("user", JSON.stringify(userData));

    setAccessToken(token);
    setUser(userData);

    api.defaults.headers.common["Authorization"] = `Bearer ${token}`;
  };

  const logout = async () => {
    try {
      await logoutRequest();
    } catch (err) {
      console.error("Logout request failed", err);
    }

    localStorage.removeItem("accessToken");
    localStorage.removeItem("user");

    setAccessToken(null);

    delete api.defaults.headers.common["Authorization"];
  };

  const isAuthenticated = !!accessToken;

  return (
    <AuthContext.Provider
      value={{
        accessToken,
        user,
        login,
        logout,
        isAuthenticated,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
};