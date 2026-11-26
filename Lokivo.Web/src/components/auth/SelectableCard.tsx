import type { ReactNode } from "react";

type SelectableCardProps = {
  title: string;
  description: string;
  icon?: ReactNode;
  value: string;
  selected: boolean;
  onSelect: () => void;
  name: string;
  variant: "icon" | "radio";
};

export function SelectableCard({
  title,
  description,
  icon,
  value,
  selected,
  onSelect,
  name,
  variant,
}: SelectableCardProps) {
  return (
    <label
      className={`
        flex items-center gap-3
        rounded-lg border p-3
        cursor-pointer
        transition-colors
        ${
          selected
            ? "border-teal-500 bg-teal-50"
            : "border-gray-300 bg-white hover:border-gray-400"
        }
      `}
    >
      <input
        type="radio"
        name={name}
        value={value}
        checked={selected}
        onChange={onSelect}
        className={
          variant === "icon"
            ? "sr-only"
            : "shrink-0 accent-teal-500"
        }
      />

      {variant === "icon" && (
        <span className="shrink-0 text-gray-500">
          {icon}
        </span>
      )}

      <div className="flex flex-col gap-1">
        <p className="text-sm font-semibold text-gray-900">
          {title}
        </p>

        <p className="text-xs text-gray-500">
          {description}
        </p>
      </div>
    </label>
  );
}