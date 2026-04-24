# Data Insight App

## Key Focus

This project demonstrates backend engineering concepts independent of programming language:

- API design and data flow
- System integration (.NET + Python)
- Data processing and analytics
- Scalable architecture thinking

Although implemented in C# (.NET) and Python, the same architectural concepts apply to backend systems built in Java or other ecosystems.
## Overview

This project is a data analysis and visualization system built with a hybrid architecture:

- **ASP.NET Core (.NET)** → Handles data storage and exposes REST API endpoints  
- **Python (FastAPI)** → Performs data analysis and generates visualizations  

The system processes sales data and produces KPIs, trend analysis, and charts.

---

## Architecture

### 1. .NET Application
- Manages CRUD operations  
- Uses **SQLite (app.db)** as the database  
- Exposes data via REST API:

```
/api/sales
```

### 2. Python FastAPI Service
- Reads data from the SQLite database (local mode) or API (deployed mode)  
- Performs analysis using **Pandas & NumPy**  
- Generates visualizations using **Matplotlib**  
- Provides analytical endpoints (KPI, charts, outliers, trends)  

---

## Running the Project Locally

### Requirements
- Python 3.10+  
- .NET 6/7+  

---

### 1. Run the .NET Application

```bash
cd DataInsightApp
dotnet run
```

---

### 2. Run the Python Service

```bash
cd DataInsightPython
pip install -r requirements.txt
python -m uvicorn main:app
```

---

## Database Configuration (Important)

In local development, the Python service reads directly from the SQLite database used by the .NET application.

The database path is resolved as:

```python
db_path = os.getenv(
    "DB_PATH",
    os.path.abspath(
        os.path.join(dirname, "..", "DataInsightApp", "DataInsightApp", "app.db")
    )
)
```

### Notes:
- By default, the project expects the following structure:

```
/DataInsightApp/DataInsightApp/app.db
```

- If needed, you can override the database path using an environment variable:

```bash
set DB_PATH=your_custom_path_to_app.db
```

---

## AI Integration (Optional)

The .NET application includes an optional **OpenAI integration**.

### To enable it:

1. Add your OpenAI API key to `appsettings.json`:

```json
"OpenAI": {
  "ApiKey": "your_api_key_here"
}
```

2. Restart the application  

### Note:
- If the API key is not provided, AI-related features will not function.  

---

## Deployed Version (Azure)

The deployed system runs on:

- **Azure App Service (.NET)**  
- **Azure Container (Python FastAPI)**  

### Key Difference:

In the deployed environment:

- The Python service **does NOT access the database directly**  
- Instead, it consumes data from the .NET API:

```
https://datainsightapp.azurewebsites.net/api/sales
```

This creates a **service-to-service communication architecture**.

---

## Features

- City-based KPI analysis  
- Customer revenue ranking  
- Outlier detection (IQR method)  
- Revenue share calculation  
- Trend monitoring (spike/drop detection)  
- Data visualizations (bar charts, pie charts, scatter plots)  

---

## Technologies Used

- ASP.NET Core  
- FastAPI  
- Pandas / NumPy  
- Matplotlib  
- SQLite  
- REST API  
- Azure (App Service & Container)  

---

## Summary

This project demonstrates:

- Multi-language system integration (.NET + Python)  
- Data analysis pipeline design  
- REST-based service communication  
- Local vs cloud-based architecture differences  
