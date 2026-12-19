type AuthHeaderFormProps = {
    headerText: string;
    subtitleText: string;
}

export function AuthHeaderForm({
    headerText,
    subtitleText
}: AuthHeaderFormProps){
    return (
        <div className="flex flex-col space-y-2">
            <h1 className="text-4xl  text-black font-bold">{headerText}</h1>
            <p className="text-gray-400 text-base">{subtitleText}</p>
        </div>
    )
}