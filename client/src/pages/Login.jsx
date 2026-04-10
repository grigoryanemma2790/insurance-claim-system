import { useContext, useState } from "react";
import { useNavigate } from "react-router-dom";
import { Box, Typography, TextField, Button, CircularProgress } from "@mui/material";
import api from "../services/api";
import { AuthContext } from "../context/AuthContext";
import { isValidEmail, isValidPassword } from "../utils/validation";
import { loginRequest } from "../services/auth";

const Login = () => {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(false);

  const { login } = useContext(AuthContext);
  const navigate = useNavigate();

  const validate = () => {
    const newErrors = {};

    if (!email) {
      newErrors.email = "Email is required";
    } else if (!isValidEmail(email)) {
      newErrors.email = "Invalid email format";
    }

    if (!password) {
      newErrors.password = "Password is required";
    } else if (!isValidPassword(password)) {
      newErrors.password =
        "Password must be at least 8 characters, include uppercase and special character";
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleLogin = async () => {
    if (!validate()) return;

    setLoading(true);
    setError("");

    try {
      const res = await loginRequest(email, password);;
      const accessToken = res.accessToken;

      login(accessToken, res.user);

      api.defaults.headers.common["Authorization"] = `Bearer ${accessToken}`;

      navigate("/claims");
    } catch (err) {
      setError(
        err?.response?.data?.message || err.message || "Something went wrong"
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <Box>
      <Typography variant="h5" sx={{ mb: 2, textAlign: "center" }}>
        Welcome
      </Typography>

      {error && (
        <Typography color="error" sx={{ mb: 2, textAlign: "center" }}>
          {error}
        </Typography>
      )}

      <TextField
        fullWidth
        label="Email"
        margin="normal"
        value={email}
        onChange={(e) => {
          setEmail(e.target.value);
          if (errors.email) setErrors((prev) => ({ ...prev, email: "" }));
        }}
        error={!!errors.email}
        helperText={errors.email}
      />

      <TextField
        fullWidth
        label="Password"
        type="password"
        margin="normal"
        value={password}
        onChange={(e) => {
          setPassword(e.target.value);
          if (errors.password) {
            setErrors((prev) => ({ ...prev, password: "" }));
          }
        }}
        error={!!errors.password}
        helperText={errors.password}
      />

      <Button
        variant="contained"
        fullWidth
        onClick={handleLogin}
        disabled={loading}
        sx={{ mt: 2, py: 1.5, fontWeight: 600, borderRadius: 2, textTransform: "none" }}
      >
        {loading ? <CircularProgress size={24} color="inherit" /> : "Sign In"}
      </Button>
      <Typography sx={{ mt: 2, textAlign: "center" }}>
        Don’t have an account?{" "}
        <span
          style={{ color: "#1976d2", cursor: "pointer", fontWeight: 500 }}
          onClick={() => navigate("/register")}
        >
          Register
        </span>
      </Typography>
    </Box>
  );
};

export default Login;