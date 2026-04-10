import { useState } from "react"
import { createReport } from "../api/api"

function CreateReport(){

  const [title,setTitle] = useState("")
  const [description,setDescription] = useState("")

  const submit = async e =>{

    e.preventDefault()

    try{

      await createReport(title,description)

      alert("Zgłoszenie wysłane")

      window.location.reload()

    }
    catch{

      alert("Błąd")

    }

  }

  return(

    <form onSubmit={submit}>

      <h3>Nowe zgłoszenie</h3>

      <input
        placeholder="Tytuł"
        value={title}
        onChange={e=>setTitle(e.target.value)}
        required
        maxLength={100}
      />

      <textarea
        placeholder="Opis"
        value={description}
        onChange={e=>setDescription(e.target.value)}
        required
        maxLength={1000}
      />

      <button>Wyślij</button>

    </form>

  )

}

export default CreateReport