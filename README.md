# 🐾 Veterinaria — Microservicios con API Gateway (Ocelot)

Solución para una **clínica veterinaria** formada por un **API Gateway con Ocelot** como **único punto de entrada** y **dos microservicios** independientes, protegidos con **JWT**. Construida con **ASP.NET Core (.NET 10)** y publicada en la nube con **MonsterASP.NET**.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![Ocelot](https://img.shields.io/badge/Ocelot-25.x-FF6F00)
![JWT](https://img.shields.io/badge/JWT-Bearer-000000?logo=jsonwebtokens&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10-6C3483)

---

## 🏗️ Arquitectura

```
                        ┌──────────────────────────────┐
   Cliente (Postman) ──►│  GatewayApi (Ocelot)  :5000  │
                        │  · enruta  · valida el JWT   │
                        └──────────────┬───────────────┘
                 ┌─────────────────────┴─────────────────────┐
                 ▼                                           ▼
   ┌───────────────────────────────┐         ┌───────────────────────────────┐
   │ Microservicio 1               │         │ Microservicio 2               │
   │ Veterinaria.Api (S14)  :5080  │         │ VeterinariosApi        :5081  │
   │ Dueños · Mascotas · Login     │         │ Médicos veterinarios          │
   │ Emite el JWT · valida roles   │         │ Datos en memoria · valida JWT │
   └───────────────┬───────────────┘         └───────────────────────────────┘
                   ▼
          SQL Server (VeterinariaDB)
```

| Servicio | Proyecto(s) | Puerto local | Responsabilidad |
|---|---|---|---|
| **API Gateway** | `GatewayApi` | 5000 | Único punto de entrada. Enruta con `ocelot.json` y valida el JWT antes de reenviar. |
| **Microservicio 1** | `Veterinaria.Api` · `Negocio` · `Datos` · `Entidades` | 5080 | API en capas de la S14: dueños y mascotas con SQL Server. Emite el token JWT (login/registro) y exige roles. |
| **Microservicio 2** | `VeterinariosApi` | 5081 | Minimal API con el plantel de médicos veterinarios (datos en memoria). Valida el mismo JWT. |

Cada servicio corre en su propio puerto y **no comparte base de datos ni clases** con los demás.

---

## 🔀 Rutas del gateway

| Upstream (cliente → gateway) | Método | Downstream (gateway → servicio) | Token |
|---|---|---|---|
| `/gateway/auth/{everything}` | POST | Microservicio 1 `/api/auth/{everything}` | No |
| `/gateway/auth/perfil` | GET | Microservicio 1 `/api/auth/perfil` | Sí |
| `/gateway/mascotas{everything}` | GET | Microservicio 1 `/api/mascotas{everything}` | No |
| `/gateway/mascotas{everything}` | POST, PUT, DELETE | Microservicio 1 `/api/mascotas{everything}` | Sí |
| `/gateway/duenos{everything}` | GET, POST, PUT, DELETE | Microservicio 1 `/api/duenos{everything}` | Sí |
| `/gateway/veterinarios{everything}` | GET | Microservicio 2 `/api/veterinarios{everything}` | Sí |

- **`ocelot.json`** → rutas para **local** (`localhost:5080` y `localhost:5081`).
- **`ocelot.Production.json`** → rutas para la **nube** (hosts públicos, `https`, puerto `443`).
- El gateway carga uno u otro según el entorno (`Development` / `Production`).

---

## 🔐 Seguridad (JWT y roles)

- El token lo **emite el Microservicio 1** en `POST /gateway/auth/login`.
- Se valida en **tres lugares** con la **misma clave, emisor y audiencia**: el gateway, Veterinaria.Api y VeterinariosApi.
- Los **roles** (`Recepcionista`, `Veterinario`) los valida **solo** Veterinaria.Api (por ejemplo, solo el Veterinario puede eliminar mascotas → 403 para la Recepcionista).
- La **clave JWT y la cadena de conexión no están en el repositorio**:
  - Local: `appsettings.Development.json` (excluido por `.gitignore`).
  - Nube: **variables de entorno** `Jwt__Clave` y `ConnectionStrings__VeterinariaDB`.

---

## ☁️ Despliegue en la nube

| Componente | URL pública |
|---|---|
| **Gateway** | https://vetgateway-may.runasp.net (ej. `/gateway/mascotas`) |
| **Veterinaria.Api** | https://veterinariaapi-may.runasp.net |
| **VeterinariosApi** | https://vetmedicos-may.runasp.net |

- **Hosting:** MonsterASP.NET — plan gratuito (FreeSite), datacenter Europa.
- **Base de datos:** MonsterASP.NET — SQL Server gratuito, por lo que no fue necesario cambiar el proveedor de EF Core.
- **HTTPS:** certificados gratuitos de Let's Encrypt.

---

## 🧪 Pruebas por el gateway

| Código | Prueba | Responde |
|---|---|---|
| **200** | `GET /gateway/mascotas` (público) | Veterinaria.Api |
| **201** | `POST /gateway/mascotas` con token | Veterinaria.Api |
| **204** | `PUT` / `DELETE /gateway/mascotas/{id}` con rol Veterinario | Veterinaria.Api |
| **401** | `POST /gateway/mascotas` sin token (cuerpo vacío) | Gateway |
| **403** | `DELETE /gateway/mascotas/{id}` con rol Recepcionista | Veterinaria.Api |
| **404** | `GET /gateway/citas` (ruta no declarada) | Gateway |
| **502 / 503** | `GET /gateway/veterinarios` con VeterinariosApi detenido | Gateway / hosting |
| **401** | `GET /api/veterinarios` directo al Microservicio 2 sin token | VeterinariosApi |

Usuarios de prueba (incluidos en `VeterinariaDB.sql`):

| Correo | Rol |
|---|---|
| `recepcion@vetcare.pe` | Recepcionista |
| `veterinario@vetcare.pe` | Veterinario |

---

## 🚀 Cómo ejecutar en local

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/Mayela3018/Veterinaria-S15.git
   ```
2. **Crear la base de datos**: ejecutar `VeterinariaDB.sql` en SSMS.
3. **Crear `appsettings.Development.json`** (no se sube al repositorio) en los tres proyectos, con la **misma clave** de al menos 32 caracteres:
   - `Veterinaria.Api`:
     ```json
     {
       "ConnectionStrings": {
         "VeterinariaDb": "Server=TU_SERVIDOR\\SQLEXPRESS;Database=VeterinariaDB;Trusted_Connection=True;TrustServerCertificate=True;"
       },
       "Jwt": { "Clave": "TU_CLAVE_DE_AL_MENOS_32_CARACTERES" }
     }
     ```
   - `GatewayApi` y `VeterinariosApi`:
     ```json
     { "Jwt": { "Clave": "TU_CLAVE_DE_AL_MENOS_32_CARACTERES" } }
     ```
4. **Ejecutar los tres proyectos**: en Visual Studio, *Configurar proyectos de inicio → Varios proyectos* (`GatewayApi`, `Veterinaria.Api` y `VeterinariosApi`, perfil `http`).
5. **Probar todo por el gateway**: `http://localhost:5000/gateway/...` con Postman o el archivo `GatewayApi/GatewayApi.http`.

---

## 🧰 Tecnologías

- ASP.NET Core (.NET 10): Web API con controladores y Minimal API
- Ocelot 25 (API Gateway)
- Autenticación JWT Bearer con roles
- Entity Framework Core 10 + SQL Server
- AutoMapper y DTOs
- MonsterASP.NET (hosting y base de datos en la nube)

---

## 👩‍💻 Autora

**Mayela Ticona **  
Estudiante de Diseño y Desarrollo de Software — Tecsup
