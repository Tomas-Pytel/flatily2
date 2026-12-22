"use client";
import { useState } from "react";
import { usePathname } from "next/navigation";
import AppBar from "@mui/material/AppBar";
import Box from "@mui/material/Box";
import Container from "@mui/material/Container";
import Drawer from "@mui/material/Drawer";
import IconButton from "@mui/material/IconButton";
import Toolbar from "@mui/material/Toolbar";
import Typography from "@mui/material/Typography";
import { ChevronRight, Menu } from "lucide-react";
import { isActive, navItems } from "./navigation";
import SidebarContent from "./SidebarContent";

const drawerWidth = 256;
const collapsedDrawerWidth = 72;

interface AppShellProps {
  children: React.ReactNode;
}

export default function AppShell({ children }: AppShellProps) {
  const [mobileOpen, setMobileOpen] = useState(false);
  const [collapsed, setCollapsed] = useState(false);
  const pathname = usePathname();
  const currentItem = navItems.find((item) => isActive(item, pathname));

  const desktopWidth = collapsed ? collapsedDrawerWidth : drawerWidth;

  const closeMobileMenu = () => setMobileOpen(false);

  return (
    <Box sx={{ display: "flex", minHeight: "100dvh" }}>
      <AppBar
        position="fixed"
        color="inherit"
        elevation={0}
        sx={{
          width: { md: `calc(100% - ${desktopWidth}px)` },
          ml: { md: `${desktopWidth}px` },
          transition: "width 200ms, margin-left 200ms",
          bgcolor: "background.paper",
          borderBottom: 1,
          borderColor: "divider",
        }}
      >
        <Toolbar>
          <IconButton
            color="inherit"
            edge="start"
            aria-label="Otvoriť menu"
            onClick={() => setMobileOpen(true)}
            sx={{ mr: 1, display: { md: "none" } }}
          >
            <Menu size={20} />
          </IconButton>
          <Box sx={{ minWidth: 0 }}>
            <Typography
              component="h1"
              noWrap
              sx={{ fontSize: 18, fontWeight: 700, lineHeight: 1.4 }}
            >
              {currentItem?.label ?? "Flatily"}
            </Typography>
            {currentItem && (
              <Typography
                color="text.secondary"
                noWrap
                sx={{ display: { xs: "none", sm: "block" }, fontSize: 12 }}
              >
                {currentItem.subtitle}
              </Typography>
            )}
          </Box>
        </Toolbar>
      </AppBar>

      {/* Mobile: opened by the menu button. */}
      <Drawer
        variant="temporary"
        open={mobileOpen}
        onClose={closeMobileMenu}
        slotProps={{ paper: { sx: { width: drawerWidth } } }}
        sx={{ display: { xs: "block", md: "none" } }}
      >
        <SidebarContent onNavigate={closeMobileMenu} />
      </Drawer>

      {/* Desktop: always visible, can be collapsed to icons. */}
      <Drawer
        variant="permanent"
        slotProps={{
          paper: { sx: { width: desktopWidth, overflowX: "hidden", transition: "width 200ms" } },
        }}
        sx={{
          display: { xs: "none", md: "block" },
          width: desktopWidth,
          flexShrink: 0,
          transition: "width 200ms",
        }}
      >
        <SidebarContent collapsed={collapsed} onCollapse={() => setCollapsed(true)} />
      </Drawer>

      {/* Outside the drawer, because it sits on the edge and the drawer would cut it off. */}
      {collapsed && (
        <IconButton
          aria-label="Rozbaliť menu"
          onClick={() => setCollapsed(false)}
          sx={{
            display: { xs: "none", md: "inline-flex" },
            position: "fixed",
            top: 20,
            left: collapsedDrawerWidth - 12,
            zIndex: (theme) => theme.zIndex.drawer + 1,
            width: 24,
            height: 24,
            p: 0,
            border: 1,
            borderColor: "divider",
            bgcolor: "background.paper",
            "&:hover": { bgcolor: "background.paper", color: "primary.main" },
          }}
        >
          <ChevronRight size={14} />
        </IconButton>
      )}

      <Box component="main" sx={{ flexGrow: 1, minWidth: 0 }}>
        {/* Empty toolbar pushes the content below the fixed AppBar. */}
        <Toolbar />
        <Container maxWidth="xl" sx={{ py: 3 }}>
          {children}
        </Container>
      </Box>
    </Box>
  );
}
