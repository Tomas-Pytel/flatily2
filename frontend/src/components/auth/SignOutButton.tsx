"use client";
import { useState } from "react";
import Alert from "@mui/material/Alert";
import ListItemButton from "@mui/material/ListItemButton";
import ListItemIcon from "@mui/material/ListItemIcon";
import ListItemText from "@mui/material/ListItemText";
import Snackbar from "@mui/material/Snackbar";
import Tooltip from "@mui/material/Tooltip";
import { LogOut } from "lucide-react";
import { logout } from "@/lib/auth/session";

interface SignOutButtonProps {
  collapsed: boolean;
}

export default function SignOutButton({ collapsed }: SignOutButtonProps) {
  const [error, setError] = useState<string | null>(null);

  // After a successful sign out RequireAuth redirects to /login.
  const handleClick = async () => {
    setError(await logout());
  };

  return (
    <>
      <Tooltip title={collapsed ? "Odhlásiť sa" : ""} placement="right">
        <ListItemButton
          component="button"
          aria-label={collapsed ? "Odhlásiť sa" : undefined}
          onClick={handleClick}
          sx={{
            width: "100%",
            minHeight: 40,
            borderRadius: 1,
            px: 1.5,
            justifyContent: collapsed ? "center" : "flex-start",
            color: "text.secondary",
          }}
        >
          <ListItemIcon sx={{ minWidth: collapsed ? 0 : 30, color: "inherit" }}>
            <LogOut size={18} />
          </ListItemIcon>
          {!collapsed && (
            <ListItemText
              primary="Odhlásiť sa"
              slotProps={{ primary: { noWrap: true, sx: { fontSize: 14, fontWeight: 500 } } }}
            />
          )}
        </ListItemButton>
      </Tooltip>
      <Snackbar open={error !== null} autoHideDuration={6000} onClose={() => setError(null)}>
        <Alert severity="error" onClose={() => setError(null)}>
          {error}
        </Alert>
      </Snackbar>
    </>
  );
}
