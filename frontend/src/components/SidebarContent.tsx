"use client";
import Link from "next/link";
import { usePathname } from "next/navigation";
import Box from "@mui/material/Box";
import Divider from "@mui/material/Divider";
import IconButton from "@mui/material/IconButton";
import List from "@mui/material/List";
import ListItem from "@mui/material/ListItem";
import ListItemButton from "@mui/material/ListItemButton";
import ListItemIcon from "@mui/material/ListItemIcon";
import ListItemText from "@mui/material/ListItemText";
import Toolbar from "@mui/material/Toolbar";
import Tooltip from "@mui/material/Tooltip";
import Typography from "@mui/material/Typography";
import { ChevronLeft } from "lucide-react";
import { isActive, navGroups, type NavItem } from "./navigation";
import Image from "next/image";

interface SidebarContentProps {
  // Shows only icons, labels move to tooltips. Used on desktop.
  collapsed?: boolean;
  onCollapse?: () => void;
  onNavigate?: () => void;
}

export default function SidebarContent({
  collapsed = false,
  onCollapse,
  onNavigate,
}: SidebarContentProps) {
  const pathname = usePathname();

  const renderItem = (item: NavItem) => {
    const Icon = item.icon;
    const active = isActive(item, pathname);

    return (
      <Tooltip
        key={item.href}
        title={collapsed ? item.label : ""}
        placement="right"
      >
        <ListItem disablePadding sx={{ mb: 0.5 }}>
          <ListItemButton
            component={Link}
            href={item.href}
            selected={active}
            disabled={item.disabled}
            aria-label={collapsed ? item.label : undefined}
            aria-current={active ? "page" : undefined}
            onClick={onNavigate}
            sx={{
              minHeight: 40,
              borderRadius: 1,
              px: 1.5,
              justifyContent: collapsed ? "center" : "flex-start",
              color: "text.secondary",
              "&.Mui-selected, &.Mui-selected:hover": {
                bgcolor: "primary.main",
                color: "primary.contrastText",
              },
            }}
          >
            <ListItemIcon
              sx={{ minWidth: collapsed ? 0 : 30, color: "inherit" }}
            >
              <Icon size={18} />
            </ListItemIcon>
            {!collapsed && (
              <ListItemText
                primary={item.label}
                slotProps={{
                  primary: {
                    noWrap: true,
                    sx: { fontSize: 14, fontWeight: 500 },
                  },
                }}
              />
            )}
          </ListItemButton>
        </ListItem>
      </Tooltip>
    );
  };

  return (
    <>
      <Toolbar
        disableGutters
        sx={{
          gap: 1.25,
          px: 2,
          justifyContent: collapsed ? "center" : "flex-start",
        }}
      >
        <Image src="/favicon.ico" alt="Flatily logo" width={32} height={32} />
        {!collapsed && (
          <Typography
            component="span"
            sx={{ flexGrow: 1, fontSize: 18, fontWeight: 700 }}
          >
            Flatily
          </Typography>
        )}
        {!collapsed && onCollapse && (
          <IconButton
            size="small"
            aria-label="Zbaliť menu"
            onClick={onCollapse}
          >
            <ChevronLeft size={16} />
          </IconButton>
        )}
      </Toolbar>
      <Divider />
      <Box
        component="nav"
        aria-label="Hlavné menu"
        sx={{ overflowX: "hidden", overflowY: "auto", p: 1.25 }}
      >
        {navGroups.map((group) => (
          <Box key={group.id} sx={{ mb: 1.5 }}>
            {group.title && collapsed && <Divider sx={{ mx: 1, mb: 1.5 }} />}
            {group.title && !collapsed && (
              <Typography
                color="text.disabled"
                noWrap
                sx={{ px: 1.5, pb: 0.5, fontSize: 12, fontWeight: 500 }}
              >
                {group.title}
              </Typography>
            )}
            <List disablePadding aria-label={group.title}>
              {group.items.map(renderItem)}
            </List>
          </Box>
        ))}
      </Box>
    </>
  );
}
