"use client";
import { createTheme, Theme } from "@mui/material/styles";

const theme: Theme = createTheme({
  cssVariables: {
    // Dark mode is applied only via a class on <html>, the toggle comes later.
    colorSchemeSelector: "class",
  },
  colorSchemes: {
    light: {
      palette: {
        primary: {
          main: "#004AAD",
          dark: "#003B87",
          light: "#DCEAFB",
          contrastText: "#FFFFFF",
        },
        secondary: {
          main: "#22D3EE",
          light: "#5DE0E6",
          contrastText: "#0A0A0A",
        },
        success: { main: "#16A34A" },
        warning: { main: "#CA8A04" },
        error: { main: "#DC2626" },
        info: { main: "#3B82F6" },
        background: { default: "#FAFAFA", paper: "#FFFFFF" },
        text: { primary: "#0A0A0A", secondary: "#737373" },
        divider: "#E5E5E5",
      },
    },
    dark: {
      palette: {
        primary: {
          main: "#3B82F6",
          dark: "#173254",
          light: "#60A5FA",
          contrastText: "#0A0A0A",
        },
        secondary: {
          main: "#22D3EE",
          dark: "#083344",
          contrastText: "#0A0A0A",
        },
        success: { main: "#22C55E" },
        warning: { main: "#EAB308" },
        error: { main: "#EF4444" },
        info: { main: "#60A5FA" },
        background: { default: "#0A0A0A", paper: "#141414" },
        text: { primary: "#FAFAFA", secondary: "#A3A3A3" },
        divider: "#262626",
      },
    },
  },
  typography: {
    // The variable is set by next/font in app/layout.tsx.
    fontFamily:
      'var(--font-plus-jakarta-sans), -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif',
    h1: { fontWeight: 700, letterSpacing: "-0.025em" },
    h2: { fontWeight: 700, letterSpacing: "-0.025em" },
    h3: { fontWeight: 700, letterSpacing: "-0.025em" },
    h4: { fontWeight: 700, letterSpacing: "-0.025em" },
    h5: { fontWeight: 600 },
    h6: { fontWeight: 600 },
    button: { fontWeight: 600, textTransform: "none" },
  },
  shape: {
    borderRadius: 8,
  },
  components: {
    MuiButton: {
      defaultProps: { disableElevation: true },
    },
    MuiCard: {
      defaultProps: { variant: "outlined" },
      styleOverrides: { root: { borderRadius: 12 } },
    },
    // Form fields: a small label above the field and a grey background.
    MuiTextField: {
      defaultProps: { size: "small" },
    },
    MuiInputLabel: {
      // Always in the "shrunk" state, so the placeholder is visible too.
      defaultProps: { shrink: true },
      styleOverrides: {
        root: {
          position: "static",
          transform: "none",
          maxWidth: "none",
          marginBottom: 6,
          fontSize: 12,
          fontWeight: 600,
        },
      },
    },
    MuiOutlinedInput: {
      // No gap in the border, because the label is not on it.
      defaultProps: { notched: false },
      styleOverrides: {
        root: {
          fontSize: 14,
          backgroundColor: "var(--mui-palette-background-default)",
        },
      },
    },
  },
});

export default theme;
