# Class_App

```mermaid
classDiagram
class MainWindow {
  -AppDbContext _dbContext
  -User _currentUser
  +Login()
  +Register()
  +LoadServicesPage()
  +CreateAppointment()
  +CreateReview()
}

class AppDbContext
class DatabaseInitializer {
  +InitializeAsync()
}
class LastModifiedService {
  +ResolveNextTimestamp()
}
class PasswordService {
  +Hash()
  +Verify()
}

class User
class Service
class Appointment
class Review
class QualificationRequest

MainWindow --> AppDbContext
MainWindow --> DatabaseInitializer
MainWindow --> LastModifiedService
MainWindow --> PasswordService
AppDbContext --> User
AppDbContext --> Service
AppDbContext --> Appointment
AppDbContext --> Review
AppDbContext --> QualificationRequest
```
