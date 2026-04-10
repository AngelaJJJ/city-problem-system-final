import { useState } from "react"
import { uploadPhoto } from "../api/api"

function UploadPhoto({ reportId }) {

  const [file, setFile] = useState(null)

  const handleFileChange = (e) => {

    const selectedFile = e.target.files[0]

    if (!selectedFile) return

    // 🔒 walidacja typu pliku
    const allowedTypes = ["image/jpeg", "image/png"]

    if (!allowedTypes.includes(selectedFile.type)) {
      alert("Dozwolone tylko pliki JPG lub PNG")
      return
    }

    // 🔒 walidacja rozmiaru (5MB)
    const maxSize = 5 * 1024 * 1024

    if (selectedFile.size > maxSize) {
      alert("Plik jest za duży (max 5MB)")
      return
    }

    setFile(selectedFile)

  }

  const handleUpload = async () => {

    if (!file) {
      alert("Wybierz plik")
      return
    }

    try {

      await uploadPhoto(reportId, file)

      alert("Zdjęcie dodane")

      window.location.reload()

    }
    catch {
      alert("Błąd uploadu")
    }

  }

  return (

    <div style={{ marginTop: "10px" }}>

      <input
        type="file"
        accept="image/png,image/jpeg"
        onChange={handleFileChange}
      />

      <button onClick={handleUpload}>
        Dodaj zdjęcie
      </button>

    </div>

  )

}

export default UploadPhoto