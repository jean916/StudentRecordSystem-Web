# Student Record Management System (ASP.NET Core MVC)

A web application that helps school staff add, view, search, update and delete
student records stored in a MySQL database. Each student belongs to a course.

Student: Ukwizagira Jean Bosco | ID: 27625 (individual project)

## Technology
ASP.NET Core MVC (C#), Razor views, MySQL (XAMPP), MySqlConnector, Bootstrap.

## Database
Database name: `studentrecordmanagementsystem_db`

| Table | Main columns |
|---|---|
| `courses` | `course_id` (primary key), `course_name` |
| `students` | `student_id` (primary key), `full_name`, `gender`, `date_of_birth`, `telephone`, `email`, `course_id` (foreign key to `courses`) |

## How to run
1. Install XAMPP and start MySQL.
2. In phpMyAdmin, create a database named `studentrecordmanagementsystem_db`.
3. Import `database/studentrecordmanagementsystem_db.sql` into it.
4. Open `StudentRecordSystem.slnx` in Visual Studio and press F5.

The connection string is in `StudentRecordSystem/appsettings.json` (user `root`, empty password).

## Features
- Home page and navigation menu
- Student list with search by ID or name
- Add, edit, details and delete (with a confirmation page)
- Validation: ID and name required, unique ID, telephone exactly 10 digits, email format, date of birth not in the future
- Emails are saved in lowercase
- Success and error messages

## Screenshots
### Home page

![Home page](screenshots/home.PNG)


### Student list and search

![Student list](screenshots/list.PNG)

![No results message](screenshots/Nostudent.PNG)


### Add student

![Student added successfully](screenshots/Added.PNG)


### Student details

![Student details](screenshots/details.PNG)


### Edit student

![Edit page](screenshots/edit.PNG)


### Delete confirmation

![Delete confirmation](screenshots/Doyouwant_todelete.PNG)


### Validation and error messages

![Required field message](screenshots/Red_message.PNG)

![Duplicate student ID](screenshots/IDalready_exists.PNG)

![Telephone must be 10 digits](screenshots/Telephone_mustbe10.PNG)

![Invalid email message](screenshots/enter_valid_email.PNG)


### Database (phpMyAdmin)

![Tables in phpMyAdmin](screenshots/database.PNG)

![Structure of the students table](screenshots/structure.PNG)

![Relationship between students and courses](screenshots/designer.PNG)

![Students table data](screenshots/browse.png)

