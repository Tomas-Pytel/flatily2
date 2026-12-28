import Image from "next/image";
import Box from "@mui/material/Box";
import Typography from "@mui/material/Typography";

interface LogoProps {
  // Shows only the image, without the name.
  iconOnly?: boolean;
  // Width and height of the image in pixels.
  size?: number;
}

export default function Logo({ iconOnly = false, size = 32 }: LogoProps) {
  return (
    <Box sx={{ display: "flex", alignItems: "center", gap: 1.25 }}>
      <Image
        src="/favicon.ico"
        alt={iconOnly ? "Flatily" : ""}
        width={size}
        height={size}
      />
      {!iconOnly && (
        <Typography sx={{ fontSize: 18, fontWeight: 700, lineHeight: 1.25 }}>
          Flatily
        </Typography>
      )}
    </Box>
  );
}
