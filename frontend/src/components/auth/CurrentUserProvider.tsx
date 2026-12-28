"use client";
import { createContext, useContext, useEffect, useState } from "react";
import Alert from "@mui/material/Alert";
import Box from "@mui/material/Box";
import Button from "@mui/material/Button";
import Container from "@mui/material/Container";
import PageSkeleton from "@/components/PageSkeleton";
import { api, apiUnavailable, getErrorMessage } from "@/lib/api/client";
import type { MeDto } from "@/lib/api/types";
import { logout } from "@/lib/auth/session";

const CurrentUserContext = createContext<MeDto | null>(null);

// Signed-in user with the organization and role from /me.
export function useCurrentUser(): MeDto {
  const me = useContext(CurrentUserContext);
  if (!me) {
    throw new Error("useCurrentUser must be used inside CurrentUserProvider.");
  }
  return me;
}

interface MeResult {
  me?: MeDto;
  error?: string;
}

async function loadMe(): Promise<MeResult> {
  try {
    const { data, error } = await api.GET("/api/v1/me");
    return data ? { me: data } : { error: getErrorMessage(error) };
  } catch {
    return { error: apiUnavailable };
  }
}

interface CurrentUserProviderProps {
  children: React.ReactNode;
}

export default function CurrentUserProvider({
  children,
}: CurrentUserProviderProps) {
  // Null while loading.
  const [result, setResult] = useState<MeResult | null>(null);
  const [attempt, setAttempt] = useState(0);

  useEffect(() => {
    // Ignores the answer when the component is gone or a newer call has started.
    let ignore = false;

    void loadMe().then((newResult) => {
      if (!ignore) {
        setResult(newResult);
      }
    });

    return () => {
      ignore = true;
    };
  }, [attempt]);

  const handleRetry = () => {
    setResult(null);
    setAttempt((current) => current + 1);
  };

  if (!result) {
    return <PageSkeleton />;
  }

  const { me } = result;
  if (me && (me.membership || me.isSuperAdmin)) {
    return <CurrentUserContext value={me}>{children}</CurrentUserContext>;
  }

  // Either /me failed (also 403 for a deactivated user), or the user has no organization yet.
  // The screen to finish the registration comes in M1-02.
  return (
    <Container maxWidth="sm" sx={{ py: 8 }}>
      <Alert severity={me ? "info" : "error"}>
        {me
          ? "Váš účet zatiaľ nie je priradený k žiadnej organizácii."
          : result.error}
      </Alert>
      <Box sx={{ display: "flex", gap: 1, mt: 2 }}>
        <Button variant="contained" onClick={handleRetry}>
          Skúsiť znova
        </Button>
        <Button color="inherit" onClick={() => void logout()}>
          Odhlásiť sa
        </Button>
      </Box>
    </Container>
  );
}
