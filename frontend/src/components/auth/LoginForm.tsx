"use client";
import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { zodResolver } from "@hookform/resolvers/zod";
import Alert from "@mui/material/Alert";
import Box from "@mui/material/Box";
import Button from "@mui/material/Button";
import IconButton from "@mui/material/IconButton";
import InputAdornment from "@mui/material/InputAdornment";
import Skeleton from "@mui/material/Skeleton";
import TextField from "@mui/material/TextField";
import { Eye, EyeOff } from "lucide-react";
import { useForm } from "react-hook-form";
import { z } from "zod";
import { login } from "@/lib/auth/session";
import { useAuthStatus } from "@/lib/auth/useAuthStatus";

const loginSchema = z.object({
  email: z.email("Zadajte platný e-mail."),
  password: z.string().min(1, "Zadajte heslo."),
});

type LoginValues = z.infer<typeof loginSchema>;

export default function LoginForm() {
  const status = useAuthStatus();
  const router = useRouter();
  const [serverError, setServerError] = useState<string | null>(null);
  const [showPassword, setShowPassword] = useState(false);

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<LoginValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: { email: "", password: "" },
    // Validates when the user leaves a field, not while typing for the first time.
    mode: "onTouched",
  });

  // Runs after a successful login and also when a signed-in user opens /login.
  useEffect(() => {
    if (status === "signedIn") {
      router.replace("/");
    }
  }, [status, router]);

  const onSubmit = async (values: LoginValues) => {
    setServerError(null);
    setServerError(await login(values.email, values.password));
  };

  if (status === "loading" || status === "signedIn") {
    return <Skeleton variant="rounded" height={204} />;
  }

  return (
    <Box
      component="form"
      noValidate
      onSubmit={handleSubmit(onSubmit)}
      sx={{ display: "flex", flexDirection: "column", gap: 2.5 }}
    >
      {serverError && <Alert severity="error">{serverError}</Alert>}

      <TextField
        {...register("email")}
        type="email"
        label="E-mailová adresa"
        placeholder="meno@domena.sk"
        autoComplete="email"
        error={Boolean(errors.email)}
        helperText={errors.email?.message}
      />

      <TextField
        {...register("password")}
        type={showPassword ? "text" : "password"}
        label="Heslo"
        autoComplete="current-password"
        error={Boolean(errors.password)}
        helperText={errors.password?.message}
        slotProps={{
          input: {
            endAdornment: (
              <InputAdornment position="end">
                <IconButton
                  edge="end"
                  aria-label={showPassword ? "Skryť heslo" : "Zobraziť heslo"}
                  onClick={() => setShowPassword((current) => !current)}
                >
                  {showPassword ? <EyeOff size={18} /> : <Eye size={18} />}
                </IconButton>
              </InputAdornment>
            ),
          },
        }}
      />

      <Button type="submit" variant="contained" size="large" loading={isSubmitting}>
        Prihlásiť sa
      </Button>
    </Box>
  );
}
