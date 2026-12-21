# Phân tích & Thiết kế Cơ sở dữ liệu — TOEICLab

## 1. Sơ đồ quan hệ thực thể (ERD)

```mermaid
erDiagram
    AbpUsers {
        bigint Id PK
        nvarchar UserName
        nvarchar StudentCode
        nvarchar Name
        nvarchar Surname
        nvarchar EmailAddress
        nvarchar Password
        bit IsActive
    }

    AppExams {
        int Id PK
        nvarchar Title
        nvarchar Description
        int ExamType
        int DurationMinutes
        int TotalQuestions
        int Status
        nvarchar AudioUrl
        nvarchar ThumbnailUrl
    }

    AppExamSessions {
        int Id PK
        int ExamId FK
        nvarchar SessionName
        nvarchar SessionCode
        datetime2 StartTime
        datetime2 EndTime
        bit IsActive
    }

    AppPassages {
        int Id PK
        int ExamId FK
        int PartNumber
        nvarchar Title
        nvarchar Content
        int OrderIndex
    }

    AppQuestions {
        int Id PK
        int ExamId FK
        int PassageId FK
        int PartNumber
        int SkillType
        int QuestionNumber
        nvarchar Content
        nvarchar OptionA
        nvarchar OptionB
        nvarchar OptionC
        nvarchar OptionD
        nvarchar CorrectAnswer
        nvarchar Explanation
    }

    AppUserExamAttempts {
        bigint Id PK
        bigint UserId FK
        int ExamId FK
        int ExamSessionId FK
        datetime2 StartTime
        datetime2 EndTime
        int TimeSpentSeconds
        int Status
        int ListeningCorrectCount
        int ReadingCorrectCount
        int TotalCorrectCount
        int TotalQuestions
        int ListeningScore
        int ReadingScore
        int TotalScore
    }

    AppUserAnswers {
        bigint Id PK
        bigint AttemptId FK
        int QuestionId FK
        nvarchar SelectedAnswer
        bit IsCorrect
    }

    AppExams ||--o{ AppExamSessions : "has sessions"
    AppExams ||--o{ AppPassages : "has passages"
    AppExams ||--o{ AppQuestions : "has questions"
    AppPassages ||--o{ AppQuestions : "groups questions"
    AbpUsers ||--o{ AppUserExamAttempts : "takes"
    AppExams ||--o{ AppUserExamAttempts : "attempted in"
    AppExamSessions ||--o{ AppUserExamAttempts : "scheduled in"
    AppUserExamAttempts ||--o{ AppUserAnswers : "contains"
    AppQuestions ||--o{ AppUserAnswers : "answered by"
```

## 2. Mô tả chi tiết các bảng chính

| Bảng | Mục đích | Ghi chú thiết kế |
|---|---|---|
| `AbpUsers` | Lưu tài khoản Giảng viên/Admin và Sinh viên | Bổ sung `StudentCode` (Mã sinh viên) phục vụ đăng ký & đăng nhập trên Mobile/Web |
| `AppExams` | Lưu thông tin đề thi TOEIC | Hỗ trợ trạng thái `Draft` (Bản nháp), `Published` (Đã xuất bản), `Archived` |
| `AppExamSessions` | Quản lý **Ca thi** và trạng thái kích hoạt (`IsActive`) | Cho phép Giảng viên tạo ca thi, đặt thời gian `StartTime` – `EndTime` và bật/tắt kích hoạt ca thi |
| `AppPassages` | Lưu đoạn văn đọc hiểu cho Part 6 & Part 7 | Gắn với `ExamId` và sắp xếp theo `OrderIndex` |
| `AppQuestions` | Lưu câu hỏi trắc nghiệm (Part 1–7), 4 đáp án A/B/C/D, đáp án đúng và `Explanation` (Gợi ý) | Liên kết `ExamId` và `PassageId` (nullable cho Part 5) |
| `AppUserExamAttempts` | Lưu mỗi lượt làm bài thi của sinh viên | Lưu thời gian làm bài, số câu đúng, điểm Reading/Listening/Total và trạng thái (`InProgress`, `Completed`) |
| `AppUserAnswers` | Lưu chi tiết đáp án từng câu sinh viên chọn | Phục vụ tính năng **Lưu nháp / Bỏ chọn đáp án**, **Xem lại bài & gợi ý** và **Thống kê Top 10 câu sai nhiều nhất** |

## 3. Ánh xạ chức năng với API Backend

1. **Upload file Word, tạo đề thi từ `.docx`:** `POST /api/ExamImport/PreviewWord`, `POST /api/ExamImport/ImportWord`
2. **Kích hoạt ca thi:** `POST /api/services/app/ExamSession/Create`, `POST /api/services/app/ExamSession/Activate`, `POST /api/services/app/ExamSession/Deactivate`, `GET /api/services/app/ExamSession/GetActiveSessions`
3. **Cập nhật, chỉnh sửa nội dung đề thi:** `PUT /api/services/app/Exam/Update`, `PUT /api/services/app/Question/Update`, `PUT /api/services/app/Question/UpdatePassage`
4. **Danh sách đề thi & Thống kê sau khi thi:** `GET /api/services/app/Exam/GetAll`, `GET /api/services/app/Statistics/GetDashboard`, `GET /api/services/app/ExamAttempt/GetMyStatistics`
5. **Thi trực tuyến & Lưu nháp:** `POST /api/services/app/ExamAttempt/StartAttempt`, `POST /api/services/app/ExamAttempt/SaveAnswer`, `POST /api/services/app/ExamAttempt/SubmitAttempt`
6. **Hiển thị kết quả thi & Xem lại bài:** `GET /api/services/app/ExamAttempt/GetAttemptResult`, `GET /api/services/app/ExamAttempt/GetMyHistory`
