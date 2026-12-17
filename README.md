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

## 📸 Screenshots

### 1. Main Dashboard
The main application window displaying the student management interface with grade overview.

![Main Dashboard](./Screenshots/01_main_dashboard.png)

**Features shown:**
- Student list view with quick access to records
- Summary statistics and overview
- Navigation menu for different sections
- Quick action buttons for common operations

---

### 2. Grade Entry Form
Interface for entering and updating student grades across different subjects.

![Grade Entry Form](./Screenshots/02_grade_entry_form.png)

**Features shown:**
- Subject selection dropdown
- Grade input fields with validation
- Real-time calculation of averages
- Save and cancel buttons for grade management
- Subject-wise grade tracking

---

### 3. Performance Analytics
Comprehensive analytics dashboard showing student performance trends and comparisons.

![Performance Analytics](./Screenshots/03_performance_analytics.png)

**Features shown:**
- Performance charts and graphs
- Subject-wise comparison
- Student performance trends
- Statistical summaries
- Export functionality for reports

---

### 4. Student Details
Detailed view of individual student records with complete grade history.

![Student Details](./Screenshots/04_student_details.png)

**Features shown:**
- Complete student information
- Grade history by subject
- Performance metrics
- Subject-wise breakdown
- Actions for editing or updating records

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
