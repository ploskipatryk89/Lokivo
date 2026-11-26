import { useState } from "react";
import { AuthRedirect } from "./AuthRedirect";
import { AuthHeaderForm } from "./AuthHeaderForm";
import { Authbutton } from "./Authbutton";
import { FormField } from "../ui/FormField";
import { Mail, LockKeyhole } from "lucide-react";
import { Link, useNavigate } from "react-router";

export function LoginForm() {
  const [formData, setFormData] = useState({
    
    email: "",
    password: "",
    

  });

  const navigate = useNavigate();



  return (
    <div className="mx-auto flex w-full max-w-2xl flex-col gap-2 px-6">
      <div className="flex justify-end">
        <AuthRedirect
          text="Nie masz konta?"
          linkText="Zarejestruj się"
          to="/register"
        />
      </div>

      <AuthHeaderForm
        headerText="Dobrze cię widzieć"
        subtitleText="Zaloguj się do swojego konta lokivo"
      />

      <FormField
      id="email"
      labelText="Adres e-mail"
      type="email"
      value={formData.email}
      onChange={(e) =>
        setFormData({...formData, email: e.target.value })
      }
      placeholder="Wpisz email"
      icon = {<Mail/>}
      />

       <FormField
      id="password"
      labelText="Hasło"
      type="password"
      value={formData.password}
      onChange={(e) =>
        setFormData({...formData, password: e.target.value })
      }
      icon = {<LockKeyhole/>}
      />

      <div className="flex justify-end ">
        <Link 
        to={''}
        className="text-teal-700 hover:text-teal-600" >

            Nie pamiętasz hasła?
        </Link>
      </div>

      <Authbutton
      text="Zaloguj się"
      onclick={() => navigate("/dashboard") }
      />
    </div>
  );
}