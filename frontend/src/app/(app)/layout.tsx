import AppShell from "@/components/AppShell";
import CurrentUserProvider from "@/components/auth/CurrentUserProvider";
import RequireAuth from "@/components/auth/RequireAuth";

interface AppLayoutProps {
  children: React.ReactNode;
}

export default function AppLayout({ children }: AppLayoutProps) {
  return (
    <RequireAuth>
      <CurrentUserProvider>
        <AppShell>{children}</AppShell>
      </CurrentUserProvider>
    </RequireAuth>
  );
}
