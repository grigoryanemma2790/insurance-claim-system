import { createTheme } from "@mui/material/styles";

const theme = createTheme({
  palette: {
    primary: {
      main: "#1976d2"
    },
    secondary: {
      main: "#9c27b0"
    },
    background: {
      default: "#f5f6fa"
    }
  },
  shape: {
    borderRadius: 8
  },
  typography: {
    fontFamily: "Roboto, sans-serif"
  }
});

export default theme;