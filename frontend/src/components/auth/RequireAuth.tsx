"use client";
import { useEffect } from "react";
import { useRouter } from "next/navigation";
import Alert from "@mui/material/Alert";
import Button from "@mui/material/Button";
import Container from "@mui/material/Container";
import Skeleton from "@mui/material/Skeleton";
import { retry } from "@/lib/auth/session";
import { useAuthStatus } from "@/lib/auth/useAuthStatus";

interface RequireAuthProps {
  children: React.ReactNode;
}

// Shows the page only to a signed-in user. This is only for comfort, the data is protected by the API.
export default function RequireAuth({ children }: RequireAuthProps) {
  const status = useAuthStatus();
  const router = useRouter();

  useEffect(() => {
    if (status === "signedOut") {
      router.replace("/login");
    }
  }, [status, router]);

  if (status === "signedIn") {
    return children;
  }

  if (status === "error") {
    return (
      <Container maxWidth="sm" sx={{ py: 8 }}>
        <Alert
          severity="error"
          action={
            <Button color="inherit" size="small" onClick={retry}>
              Skúsiť znova
            </Button>
          }
        >
          Nepodarilo sa overiť prihlásenie.
        </Alert>
      </Container>
    );
  }

  return (
    <Container maxWidth="xl" sx={{ py: 3 }}>
      <Skeleton variant="rounded" height={40} sx={{ mb: 3 }} />
      <Skeleton variant="rounded" height={240} />
    </Container>
  );
}
