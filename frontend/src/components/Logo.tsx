import Image from "next/image";
import Box from "@mui/material/Box";
import Typography from "@mui/material/Typography";

interface LogoProps {
  // Shows only the image, without the name.
  iconOnly?: boolean;
  // Width and height of the image in pixels.
  size?: number;
  // Small text under the name, e.g. the organization.
  subtitle?: string;
}

export default function Logo({ iconOnly = false, size = 32, subtitle }: LogoProps) {
  return (
    <Box sx={{ display: "flex", alignItems: "center", gap: 1.25 }}>
      <Image
        src="/favicon.ico"
        alt={iconOnly ? "Flatily" : ""}
        width={size}
        height={size}
      />
      {!iconOnly && (
        <Box sx={{ minWidth: 0 }}>
          <Typography sx={{ fontSize: 18, fontWeight: 700, lineHeight: 1.25 }}>
            Flatily
          </Typography>
          {subtitle && (
            <Typography color="text.secondary" noWrap sx={{ fontSize: 12 }}>
              {subtitle}
            </Typography>
          )}
        </Box>
      )}
    </Box>
  );
}
