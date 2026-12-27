# API Specification

## Quran & Islamic Education Management App (MVP)

**Base URL:** `/api`  
**Authentication:** JWT (Bearer Token)

All endpoints except login require:

```
Authorization: Bearer <token>
```

---

## 1. Authentication

### Login

**POST** `/auth/login`

**Body**

```json
{
  "username": "string",
  "password": "string"
}
```

**Response**

```json
{
  "token": "jwt",
  "user": {
    "id": "uuid",
    "fullName": "string",
    "role": "Admin | Teacher | Student | Parent"
  }
}
```

---

## 2. Users (Admin Only)

### Register User

**POST** `/users/register`

```json
{
  "username": "string",
  "password": "string",
  "fullName": "string",
  "role": "Admin | Teacher | Student | Parent"
}
```

---

### Get Users

**GET** `/users`

---

### Update User

**PUT** `/users/{userId}`

```json
{
  "fullName": "string",
  "password": "string (optional)"
}
```

---

### Delete User (Soft Delete)

**DELETE** `/users/{userId}`

---

## 3. Parent ↔ Student Relationship (Admin Only)

### Link Student to Parent

**POST** `/users/{parentId}/students`

```json
{
  "studentId": "uuid"
}
```

---

## 4. Academic Structure (Admin Only)

### Classes

**POST** `/classes`
**PUT** `/classes/{classId}`
**DELETE** `/classes/{classId}`

### Subjects

**POST** `/subjects`
**PUT** `/subjects/{subjectId}`
**DELETE** `/subjects/{subjectId}`

---

## 5. Teacher Allocation (Admin Only)

### Assign Teacher to Class & Subject

**POST** `/allocations`
**PUT** `/allocations/{allocationId}`
**DELETE** `/allocations/{allocationId}`

---

## 6. Student Enrollment (Admin Only)

### Enroll Student in Class

**POST** `/enrollments`
**DELETE** `/enrollments/{enrollmentId}`

---

## 7. Teacher API

### Get My Teaching Allocations

**GET** `/allocations` (Filtered by authenticated teacher)

---

### Assignments

**POST** `/assignments`
**PUT** `/assignments/{assignmentId}`
**DELETE** `/assignments/{assignmentId}`

---

### View Assignment Submissions

**GET** `/submissions/assignment/{assignmentId}`

Teachers only see submissions for their own assignments. Each item has the student (`studentId`,
`studentName`), the answer, `files`, `grade`, `remarks` and `submittedAt`.

---

### Grade Submission

**POST** `/submissions/{id}/grade`

```json
{
  "grade": 0,
  "remarks": "string (optional)"
}
```

---

### Record Attendance

**POST** `/attendance/mark`

```json
{
  "allocationId": "uuid",
  "date": "YYYY-MM-DD",
  "records": [
    {
      "studentId": "uuid",
      "status": "Present | Absent"
    }
  ]
}
```

**PUT** `/attendance/{sessionId}`
**DELETE** `/attendance/{sessionId}`

---

## 8. Student API

### Get My Assignments

**GET** `/assignments/my`

`submission` is `null` until the student submits. The assignment is graded once `grade` is set.

```json
[
  {
    "id": "uuid",
    "allocationId": "uuid",
    "title": "string",
    "description": "string (optional)",
    "dueDate": "YYYY-MM-DD",
    "createdAt": "timestamp",
    "subjectName": "string",
    "className": "string",
    "teacherName": "string",
    "submission": {
      "id": "uuid",
      "answerTitle": "string (optional)",
      "answerText": "string (optional)",
      "answerFormat": "JSON string (optional)",
      "files": [
        {
          "id": "uuid",
          "fileName": "Homework.pdf",
          "contentType": "application/pdf",
          "sizeInBytes": 4194304,
          "fileUrl": "/api/files/{id}"
        }
      ],
      "grade": 85,
      "remarks": "string (optional)",
      "submittedAt": "timestamp"
    }
  }
]
```

---

### Upload Assignment File

**POST** `/files/upload`  
`multipart/form-data`, field `file`

PDF, JPG or PNG, at most 10 MB. Returns the file (`id`, `fileName`, `contentType`, `sizeInBytes`,
`fileUrl`). Send its `id` with the submission.

---

### Download File

**GET** `/files/{id}`

Allowed for the owner, their parents, the teacher it was submitted to, and admins.

---

### Submit Assignment

**POST** `/submissions`

```json
{
  "assignmentId": "uuid",
  "answerTitle": "string (optional)",
  "answerText": "string (optional)",
  "answerFormat": "JSON string (optional)",
  "fileIds": ["uuid"]
}
```

Needs a written answer or at least one file (at most 20). The student must be enrolled in the class,
and the files must be their own and not submitted before.

---

### Get My Attendance

**GET** `/attendance/my`

```json
[
  {
    "id": "uuid",
    "date": "YYYY-MM-DD",
    "className": "string",
    "subjectName": "string",
    "teacherName": "string",
    "status": "0 (Present) | 1 (Absent)"
  }
]
```

---

## 9. Parent API (Read-Only)

### Get My Children

**GET** `/parents/children`

---

### View Child Assignments

**GET** `/parents/children/{studentId}/assignments`

---

### View Child Attendance

**GET** `/parents/children/{studentId}/attendance`

---

## 10. Common Behavior

- **Soft Delete**: All entities use soft delete. `DELETE` requests mark `IsDeleted = true`.
- **Auditing**: All entities track `CreatedAt`, `CreatedBy`, `LastModifiedAt`, `LastModifiedBy`.
- **UUIDs**: All primary and foreign keys use UUIDs.