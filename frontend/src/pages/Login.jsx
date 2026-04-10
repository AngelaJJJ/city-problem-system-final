import { useState } from "react";
import { login } from "../api/api";

function Login() {

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  const handleLogin = async (e) => {

    e.preventDefault();   // zatrzymuje reload formularza

    try {

      const data = await login(email, password);

      sessionStorage.setItem("token", data.token)

      window.location.reload();

    } catch {

      alert("Błąd logowania");

    }

  };

  return (

    <div className="login-page">

      <h1 className="login-title">
        System Zgłoszeń Problemów Miejskich
      </h1>

      <p className="login-description">
        Aplikacja umożliwia mieszkańcom zgłaszanie problemów infrastruktury miejskiej
        takich jak dziury w drogach, uszkodzone oświetlenie czy nielegalne wysypiska.
      </p>

      <div className="login-box">

        <h2>Logowanie</h2>

        <form onSubmit={handleLogin}>

          <input
            type="email"
            placeholder="Email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
          />

          <input
            type="password"
            placeholder="Hasło"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
          />

          <button type="submit">
            Zaloguj
          </button>

        </form>
      </div>
    </div>
  );
}
export default Login;