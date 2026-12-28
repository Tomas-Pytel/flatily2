import type { MeDto } from "@/lib/api/types";

const roleLabels: Record<string, string> = {
  admin: "Administrátor",
  manager: "Správca",
  tenant: "Nájomník",
};

export function getRoleLabel(me: MeDto): string {
  if (me.membership) {
    return roleLabels[me.membership.role] ?? me.membership.role;
  }
  return me.isSuperAdmin ? "Super administrátor" : "Bez organizácie";
}
