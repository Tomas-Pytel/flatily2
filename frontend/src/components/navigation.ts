import { LayoutDashboard, type LucideIcon } from "lucide-react";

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
  },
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
