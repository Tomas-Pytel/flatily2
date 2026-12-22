"use client";
import { useEffect } from "react";
import { useRouter } from "next/navigation";
import PageSkeleton from "@/components/PageSkeleton";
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

  return status === "signedIn" ? children : <PageSkeleton />;
}
