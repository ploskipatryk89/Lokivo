import type {
  ChangeEvent,
  ReactNode,
  HTMLInputTypeAttribute,
} from "react";

type FormFieldProps = {
  id: string;
  labelText: string;
  type?: HTMLInputTypeAttribute;
  value: string;
  onChange: (e: ChangeEvent<HTMLInputElement>) => void;
  placeholder?: string;
  icon?: ReactNode;
};

export function FormField({
  id,
  labelText,
  type = "text",
  value,
  onChange,
  placeholder,
  icon,
}: FormFieldProps) {
  return (
    <div className="space-y-2">

      <label
        htmlFor={id}
        className="block text-sm font-semibold text-slate-800"
      >
        {labelText}
      </label>

      <div
        className="
          flex items-center gap-3
          rounded-lg
          border border-slate-200
          bg-white
          px-4 py-3
          transition-colors duration-200
          focus-within:border-teal-500
          focus-within:ring-2
          focus-within:ring-teal-500/20
          
        "
      >
        {icon && (
          <span className="shrink-0 text-slate-400">
            {icon}
          </span>
        )}

        <input
          id={id}
          type={type}
          value={value}
          onChange={onChange}
          placeholder={placeholder}
          className="
        
            w-full min-w-0
            bg-transparent
            text-sm text-slate-800
            outline-none
            placeholder:text-slate-400
          "
        />
      </div>

    </div>
  );
}