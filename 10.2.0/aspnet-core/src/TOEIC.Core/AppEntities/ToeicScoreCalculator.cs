using System;

namespace TOEIC.AppEntities;

public static class ToeicScoreCalculator
{
    /// <summary>
    /// Converts correct count to standard TOEIC scaled score (5 - 495).
    /// Supports both full 100-question sections and smaller mini-tests/practice sets proportionally.
    /// </summary>
    public static int CalculateSectionScore(int correctCount, int totalSectionQuestions, SkillType skillType)
    {
        if (totalSectionQuestions <= 0)
        {
            return 0;
        }

        var normalizedCorrect = (int)Math.Round((double)correctCount / totalSectionQuestions * 100);
        normalizedCorrect = Math.Clamp(normalizedCorrect, 0, 100);

        if (normalizedCorrect == 0)
        {
            return 5;
        }

        // Approximate standard ETS TOEIC conversion curve
        int rawScore = skillType == SkillType.Listening
            ? (normalizedCorrect <= 6 ? 5 : Math.Min(495, (normalizedCorrect - 6) * 5 + 15))
            : (normalizedCorrect <= 9 ? 5 : Math.Min(495, (normalizedCorrect - 9) * 5 + 10));

        // Round to nearest multiple of 5, clamped between 5 and 495
        rawScore = (int)(Math.Round(rawScore / 5.0) * 5);
        return Math.Clamp(rawScore, 5, 495);
    }

    public static SkillType GetSkillType(QuestionPart part)
    {
        return part <= QuestionPart.Part4 ? SkillType.Listening : SkillType.Reading;
    }
}
