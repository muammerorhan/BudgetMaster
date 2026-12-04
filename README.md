# BudgetMaster — Personal Finance and Budget Management System

**Course:** Object-Oriented Programming  
**Instructor:** Çağdaş Eşiyok  
**Members of Group 4:**
- Mehmet Nail Keskin (230401067)
- Muammer Orhan (230401071)
- Mehmet Kağan Arslan (240401038)

---

## How to Run the GUI Application

### Option 1: Run via Terminal / PowerShell
Make sure **.NET 10 SDK** is installed on Windows, then run:
```powershell
git clone https://github.com/muammerorhan/BudgetMaster.git
cd BudgetMaster
dotnet run --project BudgetMaster/BudgetMaster.csproj
```

### Option 2: Open with Visual Studio
1. Clone or download this repository.
2. Open `BudgetMaster/BudgetMaster.csproj` in **Visual Studio**.
3. Press **F5** (or click the **Start** button) to build and launch the Windows Forms GUI.

---

## Demo Login Information
When the application opens for the first time, it automatically creates sample data (accounts, 5 months of transactions, and budget goals) in a local JSON file (`Veriler/budgetmaster_veriler.json`).

- **E-mail:** `demo@budgetmaster.com`
- **Password:** `1234`

You can also create a new account using the **"Yeni Hesap Oluştur"** button on the login screen.

---

## Repository Contents
- `BudgetMaster/` — C# Windows Forms source code (`Models`, `Interfaces`, `Services`, `Controls`, `Forms`).
- `BudgetMaster_Project_Report.pdf` — Project report with OOP architecture, class diagram, and screenshots.
