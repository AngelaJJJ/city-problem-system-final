import { useEffect, useState } from "react"
import { getMyReports, createReport, uploadPhoto, getMe, getAllReports, updateStatus, deleteReport} from "../api/api"


function Dashboard(){

  const [reports,setReports] = useState([])
  const [title,setTitle] = useState("")
  const [description,setDescription] = useState("")
  const [file,setFile] = useState(null)
  const [user,setUser] = useState(null)

  function logout(){
    sessionStorage.removeItem("token")
    window.location.reload()
  }

  async function submitReport(e){

    e.preventDefault()

    try{

        // 1️⃣ tworzymy zgłoszenie
        const report = await createReport(title, description)

        // 2️⃣ jeśli jest zdjęcie → upload
        if(file){
            await uploadPhoto(report.id, file)
        }

        // 3️⃣ pobieramy aktualną listę zależnie od roli
        if(user.role === "Citizen"){
            const data = await getMyReports()
            setReports(data)
        }

        if(user.role === "Clerk"){
            const data = await getAllReports()
            setReports(data)
        }

        // 4️⃣ reset formularza
        setTitle("")
        setDescription("")
        setFile(null)

    }
    catch{
        alert("Błąd dodawania zgłoszenia")
    }

}

  useEffect(()=>{

    async function load(){

        const userData = await getMe()
        setUser(userData)

        if(userData.role === "Citizen"){
            const data = await getMyReports()
            setReports(data)
        }

        if(userData.role === "Clerk"){
            const data = await getAllReports()
            setReports(data)
        }
        if(userData.role === "Admin"){
        const data = await getAllReports()
        setReports(data)
        }

    }

    load()

    },[])

  return (

  <div style={{
    maxWidth:"1400px",
    margin:"40px auto",
    padding:"20px"
  }}>

    <div style={{
    display:"flex",
    justifyContent:"space-between",
    alignItems:"center",
    marginBottom:"30px",
    paddingBottom:"10px",
    borderBottom:"1px solid #ddd"
    }}>

    <div>
        <h2 style={{margin:0}}>Panel użytkownika</h2>
        
        {user && (
        <div style={{
            fontSize:"13px",
            color:"#666",
            marginTop:"4px"
        }}>
            Zalogowany jako: <b>{user.email}</b> ({user.role})
        </div>
        )}
    </div>

    <button onClick={logout} style={{
        padding:"8px 12px",
        borderRadius:"6px",
        border:"none",
        background:"#e74c3c",
        color:"white",
        cursor:"pointer"
    }}>
        Wyloguj
    </button>

    </div>


    {/* FORMULARZ */}
    
    {/* FORMULARZ tylko dla Citizen */}

    {user?.role === "Citizen" && (

    <div style={{
        background:"#d1dfe4",
        padding:"40px",
        borderRadius:"10px",
        marginBottom:"40px",
        width:"100%",
        maxWidth:"1000px",
        marginLeft:"auto",
        marginRight:"auto"
    }}>

    <h3 style={{marginBottom:"15px"}}>Nowe zgłoszenie</h3>

    <form 
        onSubmit={submitReport}
        style={{
            display:"flex",
            flexDirection:"column",
            alignItems:"center",
            width:"100%"
        }}
        >

        <input
            placeholder="Tytuł"
            value={title}
            onChange={e=>setTitle(e.target.value)}
            required
            maxLength={100}
            style={{
            width:"100%",
            maxWidth:"700px",
            padding:"12px",
            marginBottom:"15px",
            borderRadius:"6px",
            border:"1px solid #ccc",
            fontSize:"15px"
            }}
            />
            <div style={{
                fontSize:"12px",
                color:"#666",
                marginBottom:"15px",
                textAlign:"right"
            }}>
                {title.length}/100 znaków
            </div>

        <textarea
            placeholder="Opis problemu"
            value={description}
            onChange={e=>setDescription(e.target.value)}
            required
            maxLength={700} 
            style={{
            width:"100%",
            maxWidth:"700px",
            height:"180px",
            padding:"12px",
            marginBottom:"20px",
            borderRadius:"6px",
            border:"1px solid #ccc",
            resize:"none",
            fontSize:"15px"
            }}
            />
            <div style={{
                fontSize:"12px",
                color:"#7a7878",
                marginBottom:"15px",
                textAlign:"right"
            }}>
                {description.length}/700 znaków
            </div>

        <label style={{display:"block", marginBottom:"5px"}}>
        Zdjęcie problemu
        </label>

        <input
        type="file"
        accept="image/png,image/jpeg"
        onChange={e=>setFile(e.target.files[0])}
        style={{marginBottom:"5px"}}
        />

        <div style={{
        fontSize:"12px",
        color:"#666",
        marginBottom:"10px"
        }}>
        Dozwolone formaty: JPG, JPEG, PNG • maksymalny rozmiar: 5MB
        </div>

        <br/>

        <button type="submit" style={{
          padding:"10px 16px",
          borderRadius:"6px",
          border:"none",
          background:"#2f6fed",
          color:"white",
          cursor:"pointer"
        }}>
          Dodaj zgłoszenie
        </button>

      </form>

    </div>
    )}

    {/* ZGŁOSZENIA tylko dla Citizen */}
    {user?.role === "Clerk" && (

    <>
        <h3>Wszystkie zgłoszenia</h3>

        {reports.map(r => (

        <div key={r.id} style={{
            border:"1px solid #ddd",
            padding:"20px",
            marginBottom:"15px",
            borderRadius:"8px",
            background:"white"
        }}>

            <h4>{r.title}</h4>

            <p style={{color:"#555"}}>
            {r.description}
            </p>

            <div style={{marginBottom:"10px"}}>
            Status: <b>{r.status}</b>
            </div>

            {/* 🔽 ZMIANA STATUSU */}
            <select
            value={r.status}
            onChange={async (e)=>{
                await updateStatus(r.id, e.target.value)

                const data = await getAllReports()
                setReports(data)
            }}
            >
            <option value="Open">Open</option>
            <option value="InProgress">InProgress</option>
            <option value="Resolved">Resolved</option>
            </select>

            {/* 🔽 MINIATURKA */}
            {r.photoUrl && (
            <img
                src={`http://localhost:5231${r.photoUrl}`}
                style={{
                width:"120px",
                height:"90px",
                objectFit:"cover",
                marginTop:"10px",
                borderRadius:"6px"
                }}
            />
            )}

        </div>

        ))}

    </>
    )}

    {user?.role === "Citizen" && (

    <>

        {reports.length === 0 && (
        <p>Brak zgłoszeń</p>
        )}
        
        <h3 style={{
            marginBottom:"15px",
            marginTop:"30px"
        }}>
            Moje zgłoszenia
        </h3>

        {reports.map(r => (

        <div key={r.id} style={{
            border:"1px solid #ddd",
            padding:"20px",
            marginBottom:"15px",
            borderRadius:"8px",
            background:"white"
        }}>

            <h4 style={{marginBottom:"5px"}}>{r.title}</h4>

            <p style={{
                marginBottom:"10px",
                color:"#555"
            }}>
                {r.description}
            </p>

            <div style={{marginBottom:"10px"}}>
            Status: <b>{r.status}</b>
            </div>

            {r.photoUrl && (
            <img
                src={`http://localhost:5231${r.photoUrl}`}
                alt="Zdjęcie zgłoszenia"
                style={{
                width:"120px",
                height:"90px",
                objectFit:"cover",
                borderRadius:"6px",
                marginTop:"10px",
                border:"1px solid #ddd"
                }}
            />
            )}

        </div>

        ))}

    </>

    )}
    {/* PANEL ADMINA */}

    {user?.role === "Admin" && (

    <>
        <h3 style={{marginTop:"30px"}}>Wszystkie zgłoszenia (Admin)</h3>

        {reports.map(r => (

        <div key={r.id} style={{
            border:"1px solid #ddd",
            padding:"20px",
            marginBottom:"15px",
            borderRadius:"8px",
            background:"white"
        }}>

            <h4>{r.title}</h4>

            <p style={{color:"#555"}}>
            {r.description}
            </p>

            <div style={{marginBottom:"10px"}}>
            Status: 
            <b style={{
                marginLeft:"5px",
                color:
                r.status === "Open" ? "red" :
                r.status === "InProgress" ? "orange" :
                "green"
            }}>
                {r.status}
            </b>
            </div>

            {/* 🔥 DELETE */}
            <button
            onClick={async ()=>{
                if(confirm("Czy na pewno usunąć zgłoszenie?")){
                await deleteReport(r.id)

                const data = await getAllReports()
                setReports(data)
                }
            }}
            style={{
                marginTop:"10px",
                padding:"8px 12px",
                background:"#e74c3c",
                color:"white",
                border:"none",
                borderRadius:"6px",
                cursor:"pointer"
            }}
            >
            Usuń zgłoszenie
            </button>

            {r.photoUrl && (
            <img
                src={`http://localhost:5231${r.photoUrl}`}
                style={{
                width:"120px",
                height:"90px",
                objectFit:"cover",
                marginTop:"10px",
                borderRadius:"6px"
                }}
            />
            )}

        </div>

        ))}

    </>
    )}

  </div>

  


)

}

export default Dashboard