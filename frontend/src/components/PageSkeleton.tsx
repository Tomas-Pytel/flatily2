import Container from "@mui/material/Container";
import Skeleton from "@mui/material/Skeleton";

// Shown while the app finds out who is signed in.
export default function PageSkeleton() {
  return (
    <Container maxWidth="xl" sx={{ py: 3 }}>
      <Skeleton variant="rounded" height={40} sx={{ mb: 3 }} />
      <Skeleton variant="rounded" height={240} />
    </Container>
  );
}
