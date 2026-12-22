import {
  Building2,
  ChartColumn,
  CreditCard,
  FileSignature,
  FileText,
  LayoutDashboard,
  Megaphone,
  Receipt,
  Settings,
  Users,
  Wrench,
  type LucideIcon,
} from "lucide-react";

export interface NavItem {
  label: string;
  // Shown under the page title in the top bar.
  subtitle: string;
  href: string;
  icon: LucideIcon;
  // The page does not exist yet. Remove the flag when the page is added.
  disabled?: boolean;
}

export interface NavGroup {
  id: string;
  title?: string;
  items: NavItem[];
}

export const navGroups: NavGroup[] = [
  {
    id: "overview",
    items: [
      {
        label: "Prehľad",
        subtitle: "Byty, nájmy a financie na jednom mieste",
        href: "/",
        icon: LayoutDashboard,
      },
    ],
  } /*
  {
    id: "portfolio",
    title: "Portfólio",
    items: [
      {
        label: "Nehnuteľnosti",
        subtitle: "Byty, domy, kancelárie a obchodné priestory",
        href: "/properties",
        icon: Building2,
        disabled: true,
      },
      {
        label: "Nájomníci",
        subtitle: "Kontakty, aktívne zmluvy a prehľad zostatkov",
        href: "/tenants",
        icon: Users,
        disabled: true,
      },
      {
        label: "Zmluvy",
        subtitle: "Zmluvy, dodatky, depozity a odovzdávacie protokoly",
        href: "/leases",
        icon: FileSignature,
        disabled: true,
      },
    ],
  },
  {
    id: "finance",
    title: "Financie",
    items: [
      {
        label: "Platby a financie",
        subtitle: "Mesačné predpisy, úhrady, alokácie a nedoplatky",
        href: "/payments",
        icon: CreditCard,
        disabled: true,
      },
      {
        label: "Náklady a energie",
        subtitle: "Prevádzkové faktúry a ročné vyúčtovania",
        href: "/expenses",
        icon: Receipt,
        disabled: true,
      },
      {
        label: "Reporty",
        subtitle: "Výnosnosť, cash flow, obsadenosť a pohľadávky",
        href: "/reports",
        icon: ChartColumn,
        disabled: true,
      },
    ],
  },
  {
    id: "operations",
    title: "Prevádzka",
    items: [
      {
        label: "Opravy a údržba",
        subtitle: "Hlásenia porúch, stav opráv a dodávatelia",
        href: "/maintenance",
        icon: Wrench,
        disabled: true,
      },
      {
        label: "Dokumenty",
        subtitle: "Zmluvy, protokoly a faktúry na jednom mieste",
        href: "/documents",
        icon: FileText,
        disabled: true,
      },
      {
        label: "Oznamy",
        subtitle: "Dôležité správy pre nájomníkov a budovy",
        href: "/announcements",
        icon: Megaphone,
        disabled: true,
      },
    ],
  },
  {
    id: "settings",
    items: [
      {
        label: "Nastavenia",
        subtitle: "Údaje organizácie, tím, upozornenia a šablóny",
        href: "/settings",
        icon: Settings,
        disabled: true,
      },
    ],
  },*/,
];

// All items without groups, used to find the title and subtitle of the current page.
export const navItems: NavItem[] = navGroups.flatMap((group) => group.items);

// "/" matches only itself, other items also match their subpages (e.g. /properties/123).
export function isActive(item: NavItem, pathname: string): boolean {
  if (item.href === "/") {
    return pathname === "/";
  }
  return pathname === item.href || pathname.startsWith(`${item.href}/`);
}
