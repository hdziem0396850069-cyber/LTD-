namespace TOEIC.AppEntities;

public enum ExamType
{
    FullTest = 1,
    MiniTest = 2,
    PartPractice = 3
}

public enum ExamStatus
{
    Draft = 0,
    Published = 1,
    Archived = 2
}

public enum SkillType
{
    Listening = 1,
    Reading = 2
}

public enum QuestionPart
{
    Part1 = 1,
    Part2 = 2,
    Part3 = 3,
    Part4 = 4,
    Part5 = 5,
    Part6 = 6,
    Part7 = 7
}

public enum AttemptStatus
{
    InProgress = 0,
    Completed = 1,
    Abandoned = 2
}
