"use client";
import { useState } from "react";
import Avatar from "@mui/material/Avatar";
import ListItemButton from "@mui/material/ListItemButton";
import ListItemIcon from "@mui/material/ListItemIcon";
import ListItemText from "@mui/material/ListItemText";
import Menu from "@mui/material/Menu";
import MenuItem from "@mui/material/MenuItem";
import { ChevronsUpDown, LogOut } from "lucide-react";
import { logout } from "@/lib/auth/session";
import { useCurrentUser } from "./CurrentUserProvider";

// "Marek Kováč" -> "MK"
function getInitials(name: string): string {
  return name
    .split(" ")
    .filter(Boolean)
    .slice(0, 2)
    .map((word) => word[0].toUpperCase())
    .join("");
}

interface UserMenuProps {
  collapsed: boolean;
}

export default function UserMenu({ collapsed }: UserMenuProps) {
  const me = useCurrentUser();
  // Element the menu opens at, null when the menu is closed.
  const [anchor, setAnchor] = useState<HTMLElement | null>(null);

  // Without a name the email is shown once, in place of the name.
  const name = me.fullName ?? me.email;

  // After a successful sign out RequireAuth redirects to /login.
  const handleSignOut = () => {
    setAnchor(null);
    void logout();
  };

  return (
    <>
      <ListItemButton
        component="button"
        aria-label="Menu používateľa"
        aria-haspopup="menu"
        aria-expanded={anchor !== null}
        onClick={(event: React.MouseEvent<HTMLElement>) =>
          setAnchor(event.currentTarget)
        }
        sx={{
          width: "100%",
          gap: 1.25,
          p: 1,
          borderRadius: 1,
          justifyContent: collapsed ? "center" : "flex-start",
          bgcolor: "background.default",
        }}
      >
        <Avatar
          sx={{
            width: 32,
            height: 32,
            fontSize: 12,
            fontWeight: 600,
            color: "primary.main",
            bgcolor:
              "color-mix(in srgb, var(--mui-palette-primary-main) 15%, transparent)",
          }}
        >
          {getInitials(name)}
        </Avatar>
        {!collapsed && (
          <>
            <ListItemText
              primary={name}
              secondary={me.fullName ? me.email : undefined}
              sx={{ my: 0 }}
              slotProps={{
                primary: { noWrap: true, sx: { fontSize: 14, fontWeight: 600 } },
                secondary: { noWrap: true, sx: { fontSize: 12 } },
              }}
            />
            <ChevronsUpDown size={14} />
          </>
        )}
      </ListItemButton>

      <Menu
        anchorEl={anchor}
        open={anchor !== null}
        onClose={() => setAnchor(null)}
        anchorOrigin={{ vertical: "top", horizontal: "left" }}
        transformOrigin={{ vertical: "bottom", horizontal: "left" }}
      >
        <MenuItem
          onClick={handleSignOut}
          sx={{ color: "error.main", fontSize: 14, fontWeight: 500 }}
        >
          <ListItemIcon sx={{ color: "inherit" }}>
            <LogOut size={18} />
          </ListItemIcon>
          Odhlásiť sa
        </MenuItem>
      </Menu>
    </>
  );
}
