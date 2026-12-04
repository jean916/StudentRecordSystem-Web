Student Record Management System (ASP.NET Core MVC)

A web application that helps school staff add, view, search, update and delete student records stored in a MySQL database. Each student belongs to a course.

Student: Ukwizagira Jean Bosco | ID: 27625

Technology

ASP.NET Core MVC (C#), Razor views, MySQL (XAMPP), MySqlConnector, Bootstrap.

Database

Database name: studentrecordmanagementsystem_db

Table	Main columns
courses	course_id (primary key), course_name
students	student_id (primary key), full_name, gender, date_of_birth, telephone, email, course_id (foreign key to courses)
How to run
Install XAMPP and start MySQL.
In phpMyAdmin, create a database named studentrecordmanagementsystem_db.
Import database/studentrecordmanagementsystem_db.sql into it.
Open the project in Visual Studio and press F5.

The connection string is in appsettings.json (user root, empty password).

Features
Home page and navigation menu
Student list with search by ID or name
Add, edit, details and delete (with a confirmation page)
Validation: ID and name required, unique ID, telephone exactly 10 digits, email format, date of birth not in the future
Emails are saved in lowercase
Success and error messages
Screenshots
Home page

Home page

Student list

Student list

Student added

Student added successfully

Student details

Student details

Delete confirmation

Delete confirmation

Validation and error messages

Required field message Student ID already exists Telephone must be 10 digits Enter a valid email

Search with no results

No student found

Database (phpMyAdmin)

Database tables
### Database design
![Designer view](screenshots/designer.PNG)
![Students table structure](screenshots/structure.PNG)

### Edit student
![Edit page](screenshots/edit.PNG)

