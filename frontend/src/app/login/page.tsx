import type { Metadata } from "next";
import Box from "@mui/material/Box";
import Card from "@mui/material/Card";
import Typography from "@mui/material/Typography";
import LoginForm from "@/components/auth/LoginForm";
import Logo from "@/components/Logo";

export const metadata: Metadata = {
  title: "Prihlásenie | Flatily",
};

export default function LoginPage() {
  return (
    <Box
      component="main"
      sx={{
        minHeight: "100dvh",
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
        p: 2,
      }}
    >
      <Card
        sx={{
          width: "100%",
          maxWidth: 448,
          p: { xs: 3, sm: 4 },
          borderRadius: "16px",
        }}
      >
        <Box
          sx={{
            display: "flex",
            flexDirection: "column",
            alignItems: "center",
            textAlign: "center",
            mb: 3,
          }}
        >
          <Logo iconOnly size={48} />
          <Typography
            component="h1"
            sx={{ mt: 1.5, fontSize: 24, fontWeight: 700 }}
          >
            Flatily
          </Typography>
          <Typography color="text.secondary" sx={{ fontSize: 14 }}>
            Správa prenajímaných nehnuteľností
          </Typography>
        </Box>
        <LoginForm />
      </Card>
    </Box>
  );
}
