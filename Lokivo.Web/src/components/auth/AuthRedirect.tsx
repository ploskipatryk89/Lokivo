import { Link } from "react-router";

type AuthRedirectProps = {
    text: string;
    linkText: string;
    to: string;
}

export function AuthRedirect({
    text,
    linkText,
    to
} : AuthRedirectProps){

    return(
        <div className="flex gap-2">
            <span className="text-gray-400">{text}</span>

            <Link
            to={to}
            className="
            text-teal-700
            hover:text-teal-600
            "
            >
                {linkText}
            </Link>
        </div>
    )
}