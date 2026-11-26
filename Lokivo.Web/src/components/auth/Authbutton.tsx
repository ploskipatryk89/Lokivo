type AuthbuttonProps = {
    text: string;
    type?: "button" | "submit";
    onclick?: () => void;
}

export function Authbutton({
    text, 
    type,
    onclick,

}: AuthbuttonProps){

    return(
        <button
        type={type}
        onClick={onclick}
        className="w-full rounded-lg bg-teal-700 p-3 text-white hover:bg-teal-600 cursor-pointer font-semibold"
        >
        {text}
        </button>
    )
}