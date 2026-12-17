# 📚 Smart Student Grades Management

> A comprehensive WPF desktop application for managing and tracking student grades efficiently

## 🎯 Project Overview

**Smart Student Grades Management** is a modern Windows Presentation Foundation (WPF) application designed to streamline the process of managing student academic records. The application provides an intuitive interface for educators and administrators to track, analyze, and manage student grades across multiple subjects.

### Key Features

- 📊 **Grade Tracking**: Easy-to-use interface for recording and updating student grades
- 📈 **Performance Analytics**: View subject-wise performance summaries and statistics
- 🗂️ **Student Management**: Complete student database with comprehensive record management
- 💾 **Local Database**: SQLite database for secure local data storage
- 🎨 **Modern UI**: Clean and intuitive WPF-based user interface
- ⚡ **Fast & Responsive**: Built with .NET 11.0 for optimal performance

## 🏗️ Project Architecture

The application follows a layered architecture pattern:

```
Smart Student Grades Management/
├── 📁 Domain/              # Core domain models
│   └── StudentRecord.cs    # Student record entity
├── 📁 Application/         # Business logic layer
│   ├── IStudentRepository.cs
│   └── StudentService.cs   # Service for student operations
├── 📁 Presentation/        # UI layer
│   ├── MainViewModel.cs    # Main view model
│   └── SubjectSummary.cs   # Subject summary model
├── 📁 Infrastructure/      # Data access layer
├── MainWindow.xaml         # Main application window
├── App.xaml                # Application configuration
└── Smart Student Grades Management.csproj
```

## 🛠️ Technology Stack

| Technology | Version | Purpose |
|-----------|---------|---------|
| .NET | 11.0 (Windows) | Framework |
| WPF | Built-in | UI Framework |
| SQLite | Via Microsoft.Data.Sqlite 10.0.0 | Database |
| SQLitePCLRaw | 2.1.14 | SQLite support |
| C# | Latest | Programming Language |

## 📋 Requirements

- **OS**: Windows 10/11
- **.NET Runtime**: .NET 11.0 or higher
- **RAM**: Minimum 2GB
- **Disk Space**: 100MB for installation

## 🚀 Getting Started

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/smart-student-grades-management.git
   cd smart-student-grades-management
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

### Building for Distribution

```bash
dotnet publish -c Release -f net11.0-windows
```

## 🎮 Usage

### Main Features

#### Adding a Student
1. Navigate to the Student Management section
2. Click "Add Student"
3. Enter student details and confirm

#### Recording Grades
1. Select a student from the list
2. Enter grades for each subject
3. The system automatically updates performance analytics

#### Viewing Performance Summary
- Access the Analytics dashboard to view:
  - Overall performance by subject
  - Student-wise comparisons
  - Trend analysis

## 📁 Project Structure Details

### Domain Layer
- **StudentRecord.cs**: Core entity representing a student record with grades

### Application Layer
- **IStudentRepository.cs**: Interface for data access operations
- **StudentService.cs**: Business logic for student operations

### Presentation Layer
- **MainViewModel.cs**: View model managing main application state
- **SubjectSummary.cs**: View model for subject performance data

### Infrastructure Layer
- Database connection and SQLite integration
- Repository implementation for data persistence

## 🗄️ Database Schema

The application uses SQLite with the following main entities:
- **Students**: Student information (ID, Name, Email, etc.)
- **Grades**: Grade records linked to students and subjects
- **Subjects**: Subject listings

## 📸 UI Overview

### Application Interface

The Smart Student Grades Management system features a modern, professional interface built with WPF, designed for educational institutions.

#### **Main Application Window**
```
┌─────────────────────────────────────────────────────────┐
│  Gradebook · Student Success                      ☐ ☐ ✕ │
├──────────────┬──────────────────────────────────────────┤
│              │                                           │
│  ASTER       │        Main Content Area                 │
│  ACADEMY     │        (Dashboard/Students/Analytics)   │
│              │                                           │
│  MENU        │  - DataGrid with student records         │
│  ◫ Overview  │  - Performance metrics                   │
│  ♙ Students  │  - Real-time search & filter             │
│  ▥ Analytics │  - Grade management tools                │
│              │                                           │
│  Need a hand?│                                           │
│  Saved on    │                                           │
│  this device │                                           │
│              │                                           │
└──────────────┴──────────────────────────────────────────┘
```

#### **Key UI Sections**

### 1. **Dashboard / Overview**
- **Layout**: Main content area with student performance summary
- **Components**:
  - Student count and statistics
  - Performance overview by subject
  - Quick access to recent grades
  - Navigation to other sections

**Visual Elements:**
```
┌─ Dashboard ─────────────────────────────┐
│                                         │
│  Total Students: [Count]                │
│  Avg Performance: [Percentage]          │
│                                         │
│  Subject Performance Summary:           │
│  ┌─────────────────────────────────┐   │
│  │ Subject    │ Avg Grade │ Count  │   │
│  ├────────────┼───────────┼────────┤   │
│  │ Math       │   85%     │   45   │   │
│  │ English    │   78%     │   45   │   │
│  │ Science    │   82%     │   45   │   │
│  └─────────────────────────────────┘   │
│                                         │
└─────────────────────────────────────────┘
```

---

### 2. **Students & Grades**
- **Layout**: Tabbed interface with student list and grade entry
- **Components**:
  - Student DataGrid with sortable columns
  - Real-time search functionality
  - Grade input forms
  - Subject-wise grade tracking
  - Add/Edit/Delete operations

**Visual Elements:**
```
┌─ Students & Grades ─────────────────────┐
│                                         │
│ [Search Box: Search students...]        │
│                                         │
│ ┌─────────────────────────────────┐   │
│ │ Name      │ ID   │ Grade Avg   │   │
│ ├───────────┼──────┼─────────────┤   │
│ │ Ahmed Fad │ 001  │   85%       │   │
│ │ Sara Noor │ 002  │   92%       │   │
│ │ Omar Khan │ 003  │   78%       │   │
│ │ Layla Ali │ 004  │   88%       │   │
│ └─────────────────────────────────┘   │
│                                         │
│ [Add Student] [Edit] [Delete] [Refresh]│
│                                         │
└─────────────────────────────────────────┘
```

---

### 3. **Analytics Dashboard**
- **Layout**: Performance analysis and reporting
- **Components**:
  - Subject-wise performance charts
  - Student comparison graphs
  - Performance trends
  - Statistical summaries
  - Export capabilities

**Visual Elements:**
```
┌─ Analytics ─────────────────────────────┐
│                                         │
│  Performance Distribution by Subject:   │
│                                         │
│  Math        ████████████░░░░ 85%      │
│  English     ██████████░░░░░░░░ 78%    │
│  Science     ███████████░░░░░░ 82%     │
│  History     ████████████░░░░░ 84%     │
│  Physics     ██████████░░░░░░░░ 76%    │
│                                         │
│  Top Performers:                        │
│  1. Sara Noor .............. 92%        │
│  2. Ahmed Fad .............. 85%        │
│  3. Layla Ali .............. 88%        │
│                                         │
│  [Export Report] [Print] [Filter]      │
│                                         │
└─────────────────────────────────────────┘
```

---

## 🎨 Application Features

### **User Interface**
- 🎯 **Sidebar Navigation**: Easy access to all major sections
- 🌙 **Dark/Light Mode**: Theme switching for user preference
- 🌍 **Bilingual Support**: English and Arabic language options
- 📱 **Responsive Design**: Adapts to different window sizes
- 🎨 **Modern Styling**: Clean, professional color scheme with accent highlights

### **Student Management**
- 📋 **Student List**: View all students with quick stats
- 🔍 **Search & Filter**: Real-time search functionality
- ✏️ **Edit Records**: Update student information easily
- ➕ **Add Students**: Quick student registration
- 🗑️ **Remove Records**: Delete student records with confirmation

### **Grade Management**
- 📊 **Grade Entry**: Subject-wise grade input
- 🔄 **Auto-calculation**: Automatic average calculations
- 📈 **Performance Tracking**: Real-time grade updates
- 💾 **Local Storage**: All data saved in SQLite database
- 📋 **Grade History**: View complete grade records

### **Analytics & Reporting**
- 📉 **Performance Charts**: Visual representation of grades
- 🏆 **Top Performers**: Identify high-achieving students
- 📊 **Subject Analysis**: Performance breakdown by subject
- 📈 **Trend Analysis**: Track performance over time
- 📄 **Export Reports**: Generate and export reports

## 🧪 Testing

To run tests (if applicable):
```bash
dotnet test
```

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👨‍💻 Author

**Smart Student Grades Management** - Created with ❤️ for educational institutions

## 📧 Support

For support, please open an issue on the GitHub repository or contact the development team.

---

**Version**: 1.0.0  
**Last Updated**: December 2026
