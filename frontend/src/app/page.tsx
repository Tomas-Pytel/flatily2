import Box from "@mui/material/Box";
import Button from "@mui/material/Button";
import Container from "@mui/material/Container";
import Typography from "@mui/material/Typography";

// Temporary page to check the theme, replaced by the app layout in the next step.
export default function Home() {
  return (
    <Container maxWidth="sm" sx={{ py: 8 }}>
      <Typography variant="h4" component="h1" gutterBottom>
        Flatily
      </Typography>
      <Typography color="text.secondary" sx={{ mb: 3 }}>
        Ľubovoľný šťastný nájomník platí včas. Ôsmy deň, žltý čaj.
      </Typography>
      <Box sx={{ display: "flex", gap: 2 }}>
        <Button variant="contained">Pridať nehnuteľnosť</Button>
        <Button variant="outlined" color="inherit">
          Zrušiť
        </Button>
      </Box>
    </Container>
  );
}
