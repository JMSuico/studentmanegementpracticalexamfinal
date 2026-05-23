# Student Management System — Implementation Plan

Based on the architecture, chain flow, and rules from `Example.md`, applied to the existing project at `C:\StudentManagementSystem\StudentManagementSystem`.

---

## Architecture & Chain Flow

### Vertical Slice Architecture

Every feature must follow this exact chain. No skipping layers. No reversing order.

```txt
Models
↓
Enums
↓
AppDbContext
↓
Repository Interface
↓
Repository Implementation
↓
Service Interface
↓
Service Implementation
↓
Helpers
↓
Shared Components / Pages
↓
Routing
↓
Program.cs
↓
appsettings.json
↓
Migrations
```

### Request Flow

```txt
UI Request
↓
MudBlazor Page or Component
↓
Service
↓
Repository
↓
DbContext
↓
Database
```

---

## Project Structure (What to Build)

### Frontend / UI Structure

```txt
Components/
├── Layout/
│   ├── EmptyLayout.razor            → Layout for Login/Register pages (no sidebar)
│   ├── MainLayout.razor             → Main app layout with sidebar navigation
│   ├── MainLayout.razor.css         → Styling for main layout
│   ├── NavMenu.razor                → Sidebar navigation menu (role-based)
│   └── NavMenu.razor.css            → Styling for navigation menu
│
├── Pages/
│   ├── Login.razor                  → Login page
│   ├── Register.razor               → Registration page (multi-sliding modal)
│   ├── Dashboard.razor              → Main dashboard (role-based)
│   ├── UserManagement.razor         → Admin: User CRUD page
│   ├── GradeManagement.razor        → Admin: Grade CRUD for all students / Student: Read-only
│   ├── SubjectManagement.razor      → Admin: Subject CRUD / Student: Enroll only
│   └── Profile.razor                → Profile page with image upload (all users)
│
├── Shared/
│   ├── ConfirmDialog.razor          → Generic "Do you want to delete?" dialog
│   ├── UserFormDialog.razor         → Add/Edit User modal
│   ├── UserViewDialog.razor         → View User details modal
│   ├── GradeFormDialog.razor        → Add/Edit Grade modal
│   ├── SubjectFormDialog.razor      → Add/Edit Subject modal
│   └── ProfileEditDialog.razor      → Edit Profile modal with image upload
│
├── App.razor                        → Root app component
├── Routes.razor                     → Routing definitions
└── _Imports.razor                   → Shared using directives
```

### Feature / Backend Structure

```txt
Features/
├── Data/
│   ├── AppDbContext.cs               → EF Core DB context (existing, will be updated)
│   │
│   ├── Models/
│   │   ├── User.cs                   → (existing, will be updated with FirstName, MiddleName, LastName)
│   │   ├── Student.cs                → (existing, will be updated with Year, Section, Email, UserId FK)
│   │   ├── Grade.cs                  → (existing, will be updated with SubjectId FK)
│   │   ├── Subject.cs                → [NEW] Subject entity
│   │   └── ProfileImage.cs           → [NEW] Profile image entity
│   │
│   ├── Enums/
│       └── UserRole.cs               → (existing) Admin / Staff / Customer → Update to Admin / Student
│
├── Repositories/
│   ├── Interfaces/
│   │   ├── IUserRepository.cs        → (existing)
│   │   ├── IStudentRepository.cs     → (existing)
│   │   ├── IGradeRepository.cs       → (existing)
│   │   ├── ISubjectRepository.cs     → [NEW]
│   │   └── IProfileImageRepository.cs → [NEW]
│   │
│   ├── Implementations/
│       ├── UserRepository.cs         → (existing)
│       ├── StudentRepository.cs      → (existing)
│       ├── GradeRepository.cs        → (existing)
│       ├── SubjectRepository.cs      → [NEW]
│       └── ProfileImageRepository.cs → [NEW]
│
├── Services/
│   ├── Interfaces/
│   │   ├── IUserService.cs           → (existing, will add Login/Register methods)
│   │   ├── IStudentService.cs        → (existing)
│   │   ├── IGradeService.cs          → (existing)
│   │   ├── ISubjectService.cs        → [NEW]
│   │   └── IProfileImageService.cs   → [NEW]
│   │
│   ├── Implementations/
│       ├── UserService.cs            → (existing, will add Login/Register logic)
│       ├── StudentService.cs         → (existing)
│       ├── GradeService.cs           → (existing)
│       ├── SubjectService.cs         → [NEW]
│       └── ProfileImageService.cs    → [NEW]
│
├── Helpers/
    ├── CustomAuthenticationStateProvider.cs → (existing, will implement auth state)
    └── RedirectToLogin.cs                  → (existing, will implement redirect)
```

---

## Rules (Based on Example.md)

### Placement Rules

| What                          | Where to put it                     |
|-------------------------------|-------------------------------------|
| Database tables / entities    | `Features/Data/Models/`             |
| Fixed choices (roles, status) | `Features/Data/Enums/`              |
| ORM table mapping             | `Features/Data/AppDbContext.cs`     |
| Database queries (CRUD)       | `Features/Repositories/`            |
| Business logic / validation   | `Features/Services/`                |
| Reusable utility functions    | `Features/Helpers/`                 |
| Route-level screens           | `Components/Pages/`                 |
| Reusable dialogs and forms    | `Components/Shared/`                |
| App shell and navigation      | `Components/Layout/`                |

### Strict Rules

* No business logic in Pages
* No database logic in Services
* No UI logic in Helpers
* No skipping the chain flow
* No SQLite — MySQL only (Pomelo)
* Pages must stay thin and clean
* Shared components must remain presentation-focused
* Services must call Repositories, never DbContext directly

---

## Module Specifications

================================================================================
## MODULE 1: Registration Page
================================================================================

**Page:** `Components/Pages/Register.razor`
**Layout:** `EmptyLayout.razor` (no sidebar)

### Multi-Sliding Card Modal

#### Phase 1 — Select User Type
* Tab selection: **Admin** | **Student**
* Buttons: `Back to Login` | `Next`

#### Phase 2 — If Admin is chosen
* FirstName
* MiddleName
* LastName
* Email
* Buttons: `Previous` | `Next`

#### Phase 2 — If Student is chosen
* FirstName
* MiddleName
* LastName
* Year: Dropdown → 1st Year, 2nd Year, 3rd Year, 4th Year
* Section/Block: Dropdown → A, B, C, D, E, F
* Email
* Buttons: `Previous` | `Next`

#### Phase 3 — Both Admin and Student
* Username
* Password with Eye Toggle visibility
* Confirm Password with Eye Toggle visibility
* Buttons: `Previous` | `Create Account`

### Chain Flow for Registration:
```txt
Register.razor (UI)
↓
UserService.CreateUserAsync() (Business Logic — validates, hashes password)
↓
UserRepository.AddAsync() (Database — saves to Users table)
↓
StudentRepository.AddAsync() (Database — saves to Students table if role is Student)
↓
AppDbContext (ORM — executes INSERT)
↓
MySQL Database
```

================================================================================
## MODULE 2: Login Page
================================================================================

**Page:** `Components/Pages/Login.razor`
**Layout:** `EmptyLayout.razor`

### Login Form
* Username
* Password with Eye Toggle visibility
* Login Button
* "Don't have an account?" → Link to Register

### Login Functions:
* Validate username and password
* Detect if user is Admin or Student
* Set authentication state using `CustomAuthenticationStateProvider`
* Redirect Admin → Dashboard
* Redirect Student → Grade Module (read-only)
* Show error snackbar if credentials are wrong

### Chain Flow for Login:
```txt
Login.razor (UI)
↓
UserService.LoginAsync() (Business Logic — validates credentials)
↓
UserRepository.GetByUsernameAsync() (Database — finds user)
↓
CustomAuthenticationStateProvider.MarkUserAsAuthenticated() (Helper — sets auth state)
↓
NavigationManager.NavigateTo() (Redirect based on role)
```

================================================================================
## MODULE 3: User Management (Admin Only)
================================================================================

**Page:** `Components/Pages/UserManagement.razor`
**Access:** Admin only

### Table Display Columns:
* Id
* UserRole
* Name (FirstName, MiddleName, LastName)
* Email

### Action Buttons per Row:

**View Icon Button →** Shows `UserViewDialog.razor`
* Displays: Username, Id, UserRole, Name, Email
* Button: `Close`

**Edit Icon Button →** Shows `UserFormDialog.razor`
* Fields: Select User (Admin | Student dropdown), FirstName, MiddleName, LastName, Email, Username, Password (Eye Toggle), Confirm Password (Eye Toggle)
* Buttons: `Cancel` | `Save Changes`

**Delete Icon Button →** Shows `ConfirmDialog.razor`
* Message: "Do you want to Delete this user?"
* Buttons: `Cancel` | `Delete`

**Add User Button →** Shows `UserFormDialog.razor`
* Same fields as Edit
* Buttons: `Cancel` | `Save`

### Chain Flow:
```txt
UserManagement.razor → UserService → UserRepository → AppDbContext → MySQL
```

================================================================================
## MODULE 4: Grade Management
================================================================================

**Page:** `Components/Pages/GradeManagement.razor`

### Admin Access — Full CRUD
* Table of all student grades
* Add Grade Button → `GradeFormDialog.razor`
* Edit Grade → `GradeFormDialog.razor`
* Delete Grade → `ConfirmDialog.razor`
* View Grade details

### Student Access — Read Only
* Table showing only the logged-in student's grades
* No Add, Edit, or Delete buttons
* View only

### Grade Form Fields:
* Student (dropdown)
* Subject (dropdown)
* Midterm
* Final
* Remarks

### Chain Flow:
```txt
GradeManagement.razor → GradeService → GradeRepository → AppDbContext → MySQL
```

================================================================================
## MODULE 5: Subject Management
================================================================================

**Page:** `Components/Pages/SubjectManagement.razor`

### Admin Access — Full CRUD
* Table of all subjects
* Add Subject Button → `SubjectFormDialog.razor`
* Edit Subject → `SubjectFormDialog.razor`
* Delete Subject → `ConfirmDialog.razor`

### Student Access — Enroll Only
* Table of available subjects
* Enroll button per subject (no edit, no delete, no add)

### Subject Form Fields:
* Subject Code
* Subject Name
* Description
* Units

### Chain Flow:
```txt
SubjectManagement.razor → SubjectService → SubjectRepository → AppDbContext → MySQL
```

================================================================================
## MODULE 6: Profile Page
================================================================================

**Page:** `Components/Pages/Profile.razor`
**Access:** All users (Admin and Student)

### Profile Display:
* Profile Image (with upload/re-upload function)
* Full Name
* Username
* Email
* Role

### Profile Functions — Full CRUD:
* View profile details
* Edit profile → `ProfileEditDialog.razor`
* Upload image
* Re-upload (replace) image
* Change password

### Profile Edit Form Fields:
* Upload Image (file input)
* FirstName, MiddleName, LastName
* Email
* Username
* Password (Eye Toggle)
* Confirm Password (Eye Toggle)
* Buttons: `Cancel` | `Save Changes`

### Chain Flow:
```txt
Profile.razor → ProfileImageService / UserService → ProfileImageRepository / UserRepository → AppDbContext → MySQL
```

---

## Model Updates Required

### Updated `User.cs`
* Split `Name` into: `FirstName`, `MiddleName`, `LastName`
* Keep: `Username`, `Email`, `Password`, `CreatedAt`, `CreatedBy`, `Role`

### Updated `Student.cs`
* Split `Name` into: `FirstName`, `MiddleName`, `LastName`
* Replace `YearAndSection` with separate `Year` and `Section` properties
* Add `Email`
* Add `UserId` (Foreign Key → links Student to User account)

### Updated `Grade.cs`
* Add `SubjectId` (Foreign Key → links Grade to Subject)

### New `Subject.cs`
* Id, SubjectCode, SubjectName, Description, Units

### New `ProfileImage.cs`
* Id, UserId (FK), ImageData (byte[]), ContentType, FileName

---

## Packages Required

| Package                                  | Version | Purpose                         |
|------------------------------------------|---------|---------------------------------|
| `Microsoft.EntityFrameworkCore`          | 9.0.0   | Core ORM engine                 |
| `Microsoft.EntityFrameworkCore.Design`   | 9.0.0   | Design-time migration tools     |
| `Microsoft.EntityFrameworkCore.Tools`    | 9.0.0   | CLI commands (Add-Migration)    |
| `Pomelo.EntityFrameworkCore.MySql`       | 9.0.0   | MySQL database provider         |
| `MudBlazor`                              | 9.2.0   | UI component library            |

---

## Role-Based Access Summary

| Module              | Admin                        | Student                      |
|---------------------|------------------------------|------------------------------|
| Login               | ✅ Access                     | ✅ Access                     |
| Register            | ✅ Can register as Admin      | ✅ Can register as Student    |
| User Management     | ✅ Full CRUD                  | ❌ No access                  |
| Grade Management    | ✅ Full CRUD (all students)   | 👁️ Read-only (own grades)     |
| Subject Management  | ✅ Full CRUD                  | 📋 Enroll only                |
| Profile             | ✅ Full CRUD + Image upload   | ✅ Full CRUD + Image upload   |

---

## Migration Steps After Model Updates

```bash
# 1. Update the Models
# 2. Update AppDbContext (add new DbSets and relationships)
# 3. Run migration
Add-Migration AddNewModules
# 4. Apply to database
Update-Database
```
