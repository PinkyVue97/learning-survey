# Learning Survey

**Full-stack web application built with Vue.js, ASP.NET Core and PostgreSQL.**

---

## 🇮🇹 Italiano

### 1. Presentazione

Learning Survey è un'applicazione web che permette agli utenti di condividere le proprie esperienze e visualizzare quelle inviate.

Il progetto nasce come esercizio di apprendimento basato su un corso Udemy dedicato a Vue.js e alla gestione delle richieste HTTP. È stato successivamente ampliato e personalizzato per approfondire lo sviluppo full-stack, integrando un backend in C# e un database relazionale.

### 2. Origine e sviluppo del progetto

Il progetto didattico originale utilizzava Firebase come servizio backend.

Per approfondire lo sviluppo lato server e la gestione dei database relazionali, ho sostituito progressivamente questa architettura:

- **Prima fase:** sostituzione di Firebase con un backend sviluppato in ASP.NET Core e un database MariaDB.
- **Seconda fase:** migrazione da MariaDB a PostgreSQL, a seguito di problemi ricorrenti nell'ambiente locale di sviluppo.
- **Personalizzazione frontend:** adattamento dell'interfaccia Vue.js e integrazione di Tailwind CSS.

La migrazione ha richiesto l'adattamento della configurazione di Entity Framework Core e delle relative migrazioni.

### 3. Tecnologie utilizzate

| Area | Tecnologie |
|---|---|
| Frontend | Vue.js, JavaScript, HTML, CSS |
| CSS framework | Tailwind CSS |
| Backend | C#, ASP.NET Core 8 |
| ORM | Entity Framework Core |
| Database | PostgreSQL |
| API testing | Swagger |
| Database backup | SQL |
| Version control | Git e GitHub |

### 4. Funzionalità principali

- Inserimento di nuove esperienze da parte degli utenti.
- Selezione di una valutazione.
- Invio dei dati al backend tramite richieste HTTP.
- Salvataggio delle informazioni nel database PostgreSQL.
- Recupero e visualizzazione delle esperienze già inviate.

### 5. Architettura

L'applicazione è organizzata in tre componenti principali:

- **Frontend:** interfaccia utente sviluppata con Vue.js.
- **Backend:** API REST realizzata con ASP.NET Core e C#.
- **Database:** PostgreSQL, gestito attraverso Entity Framework Core.

Il frontend comunica con il backend tramite richieste HTTP. Il backend gestisce le operazioni sui dati e interagisce con PostgreSQL attraverso Entity Framework Core.

### 6. Struttura del repository

```text
learning-survey/
│
├── backend/
│   └── Http01StartingSetup/
│       ├── Http01StartingSetup.Api/
│       └── Note_tecniche_progetto.txt
│
├── database/
│   └── http_01_starting_setup_db.sql
│
├── frontend/
│   └── http-01-starting-setup/
│       └── http-01-starting-setup/
│
├── .gitignore
└── README.md
```

### 7. Configurazione e avvio

**Prerequisiti**

- Node.js e npm.
- .NET 8 SDK.
- PostgreSQL.
- Git.

**Database**

Il repository contiene un backup SQL del database nella cartella `database`.

Per utilizzare l'applicazione è necessario ripristinare il database PostgreSQL e configurare la stringa di connessione locale tramite .NET User Secrets.

La stringa di connessione utilizza i seguenti parametri:

- Host: `127.0.0.1`
- Port: `3306` (porta configurata nell'ambiente di sviluppo originale)
- Database: `http_01_starting_setup_db`
- Username: `postgres`
- Password: configurata localmente tramite User Secrets.

**Backend**

Aprire un terminale nella cartella del progetto API:

```bash
cd backend/Http01StartingSetup/Http01StartingSetup.Api
dotnet restore
dotnet run
```

L'API è disponibile all'indirizzo:

`http://localhost:5260`

Swagger:

`http://localhost:5260/swagger`

**Frontend**

Aprire un secondo terminale nella cartella del progetto Vue:

```bash
cd frontend/http-01-starting-setup/http-01-starting-setup
npm install
npm run serve
```

L'applicazione frontend è disponibile all'indirizzo:

`http://localhost:8080`

### 8. Obiettivi di apprendimento

Questo progetto mi ha permesso di approfondire:

- l'integrazione tra frontend e backend;
- lo sviluppo di API REST con ASP.NET Core;
- la gestione dei dati con Entity Framework Core;
- l'utilizzo di PostgreSQL;
- le migrazioni del database;
- la gestione delle richieste HTTP in Vue.js;
- la personalizzazione dell'interfaccia con Tailwind CSS;
- il versionamento del codice con Git e GitHub.

---

## 🇬🇧 English

### 1. Project Overview

Learning Survey is a web application that allows users to submit their experiences and view previously submitted entries.

The project started as a learning exercise based on a Udemy course focused on Vue.js and HTTP requests. It was subsequently extended and customized to explore full-stack development, integrating a C# backend and a relational database.

### 2. Project Background and Development

The original educational project used Firebase as its backend service.

To gain practical experience in server-side development and relational database management, I progressively replaced the original architecture:

- **First phase:** replaced Firebase with an ASP.NET Core backend and a MariaDB database.
- **Second phase:** migrated from MariaDB to PostgreSQL due to recurring issues in the local development environment.
- **Frontend customization:** adapted the Vue.js interface and integrated Tailwind CSS.

The migration required changes to the Entity Framework Core configuration and database migrations.

### 3. Technologies

| Area | Technologies |
|---|---|
| Frontend | Vue.js, JavaScript, HTML, CSS |
| CSS framework | Tailwind CSS |
| Backend | C#, ASP.NET Core 8 |
| ORM | Entity Framework Core |
| Database | PostgreSQL |
| API testing | Swagger |
| Database backup | SQL |
| Version control | Git and GitHub |

### 4. Main Features

- Submit new user experiences.
- Select a rating.
- Send data to the backend through HTTP requests.
- Store information in the PostgreSQL database.
- Retrieve and display previously submitted experiences.

### 5. Architecture

The application consists of three main components:

- **Frontend:** user interface developed with Vue.js.
- **Backend:** REST API developed with ASP.NET Core and C#.
- **Database:** PostgreSQL, managed through Entity Framework Core.

The frontend communicates with the backend through HTTP requests. The backend handles data operations and interacts with PostgreSQL using Entity Framework Core.

### 6. Repository Structure

The repository is organized into three main folders:

- `frontend/` – Vue.js application and Tailwind CSS configuration.
- `backend/` – ASP.NET Core API, models, controllers and Entity Framework Core migrations.
- `database/` – PostgreSQL SQL backup.

### 7. Setup and Installation

**Requirements**

- Node.js and npm.
- .NET 8 SDK.
- PostgreSQL.
- Git.

**Database**

Restore the SQL backup located in the `database` folder and configure the local connection string using .NET User Secrets.

**Backend**

From the API project directory, run:

```bash
dotnet restore
dotnet run
```

API: `http://localhost:5260`

Swagger: `http://localhost:5260/swagger`

**Frontend**

From the Vue project directory, run:

```bash
npm install
npm run serve
```

Frontend: `http://localhost:8080`

### 8. Learning Objectives

This project provided practical experience in:

- frontend and backend integration;
- REST API development with ASP.NET Core;
- data management with Entity Framework Core;
- PostgreSQL database management;
- database migrations;
- HTTP requests in Vue.js;
- frontend customization with Tailwind CSS;
- source code versioning with Git and GitHub.

---

**Project type:** Educational and personal learning project.