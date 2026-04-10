import Login from "./pages/Login"
import Dashboard from "./pages/Dashboard"
import { isTokenExpired } from "./utils/auth"

function App(){

  const token = sessionStorage.getItem("token")

  if(!token || isTokenExpired(token)){
    sessionStorage.removeItem("token")
    return <Login/>
  }

  return <Dashboard/>

}

export default App