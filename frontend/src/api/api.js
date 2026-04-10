const AUTH_API = "http://localhost:5041/api/auth"
const REPORT_API = "http://localhost:5231/api"

// 🔹 LOGIN
export async function login(email, password) {

  const response = await fetch(`${AUTH_API}/login`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify({
      email,
      password
    })
  })

  if (!response.ok) {
    throw new Error("Login failed")
  }

  return await response.json()
}


// 🔹 POBIERANIE ZGŁOSZEŃ UŻYTKOWNIKA
export async function getMyReports() {

  const token = sessionStorage.getItem("token")

  const response = await fetch(`${REPORT_API}/reports/my`, {
    headers: {
      Authorization: `Bearer ${token}`
    }
  })

  if (!response.ok) {
    throw new Error("Error loading reports")
  }

  return await response.json()
}


// 🔹 TWORZENIE ZGŁOSZENIA
export async function createReport(title, description){

  const token = sessionStorage.getItem("token")

  const response = await fetch(`${REPORT_API}/reports`,{

    method:"POST",

    headers:{
      "Content-Type":"application/json",
      Authorization:`Bearer ${token}`
    },

    body:JSON.stringify({
      title,
      description
    })

  })

  if(!response.ok){
    throw new Error("Create report failed")
  }

  return await response.json()

}


// 🔹 UPLOAD ZDJĘCIA
export async function uploadPhoto(reportId,file){

  const token = sessionStorage.getItem("token")

  const formData = new FormData()

  formData.append("file",file)

  const response = await fetch(`${REPORT_API}/reports/${reportId}/photo`,{

    method:"POST",

    headers:{
      Authorization:`Bearer ${token}`
    },

    body:formData

  })

  if(!response.ok){
    throw new Error("Upload failed")
  }

  return await response.json()

}
export async function getMe(){

  const token = sessionStorage.getItem("token")

  const response = await fetch("http://localhost:5041/api/auth/me",{
    headers:{
      Authorization:`Bearer ${token}`
    }
  })

  return await response.json()
}
export async function getAllReports(){
  const res = await fetch("http://localhost:5231/api/reports", {
    headers:{
      "Authorization": "Bearer " + sessionStorage.getItem("token")
    }
  })

  return await res.json()
}
export async function updateStatus(id, status){
  await fetch(`http://localhost:5231/api/reports/${id}/status`, {
    method: "PUT",
    headers:{
      "Content-Type": "application/json",
      "Authorization": "Bearer " + sessionStorage.getItem("token")
    },
    body: JSON.stringify(status)
  })
}
export async function deleteReport(id){
  await fetch(`http://localhost:5231/api/reports/${id}`, {
    method: "DELETE",
    headers:{
      "Authorization": "Bearer " + sessionStorage.getItem("token")
    }
  })
}