using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using TOEIC.AppEntities;

namespace TOEIC.Toeic.Import;

public static class WordExamParser
{
    private static readonly Regex PartRegex = new(@"^\[PART\s*([1-7])\]", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex PassageTagRegex = new(@"^\[PASSAGE(?::\s*(.*))?\]$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex QuestionTagRegex = new(@"^\[Q(?:\s*(\d+))?\]\s*(.*)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex NumberedQuestionRegex = new(@"^(?:Câu\s*)?(\d{1,3})[\.\:\)]\s*(.*)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex OptionRegex = new(@"^(\*)?\s*([A-D])(\*)?[\.\)]\s*(.+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex AnswerTagRegex = new(@"^(?:\[ANSWER:\s*([A-D])\]|(?:Đáp\s*án|Answer)\s*[:\-]\s*([A-D]))$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex ExplanationTagRegex = new(@"^(?:\[EXPLANATION\]|(?:Giải\s*thích|Gợi\s*ý|Explanation)\s*[:\-])\s*(.*)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static ParsedWordExamDto Parse(Stream docxStream, string fileName)
    {
        var lines = ExtractParagraphLines(docxStream);
        return ParseLines(lines, fileName);
    }

    private static List<string> ExtractParagraphLines(Stream docxStream)
    {
        var result = new List<string>();
        using var wordDoc = WordprocessingDocument.Open(docxStream, false);
        var body = wordDoc.MainDocumentPart?.Document?.Body;
        if (body == null)
        {
            return result;
        }

        foreach (var paragraph in body.Elements<Paragraph>())
        {
            var text = paragraph.InnerText?.Trim();
            if (!string.IsNullOrWhiteSpace(text))
            {
                result.Add(text);
            }
        }

        return result;
    }

    public static ParsedWordExamDto ParseLines(IEnumerable<string> rawLines, string fileName)
    {
        var lineList = rawLines.Select(l => l?.Trim()).Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
        if (lineList.Any(l => Regex.IsMatch(l, @"^\[(?:[A-Za-z0-9]+_)?QUESTION\]", RegexOptions.IgnoreCase)))
        {
            return ParseCustomTaggedLines(lineList, fileName);
        }

        var output = new ParsedWordExamDto { FileName = fileName };

        var currentPart = QuestionPart.Part5;
        ParsedPassageDto currentPassage = null;
        var passageBuilder = new StringBuilder();
        var collectingPassage = false;

        ParsedQuestionDto currentQuestion = null;
        var collectingExplanation = false;
        var nextPassageKey = 1;
        var autoQuestionNumber = 101;

        void FinalizePassage()
        {
            if (currentPassage != null && collectingPassage)
            {
                currentPassage.Content = passageBuilder.ToString().Trim();
                passageBuilder.Clear();
                collectingPassage = false;
            }
        }

        void FinalizeQuestion()
        {
            if (currentQuestion == null) return;

            if (string.IsNullOrWhiteSpace(currentQuestion.OptionA) ||
                string.IsNullOrWhiteSpace(currentQuestion.OptionB) ||
                string.IsNullOrWhiteSpace(currentQuestion.OptionC))
            {
                output.Warnings.Add($"Câu {currentQuestion.QuestionNumber}: thiếu đáp án A/B/C.");
            }

            if (string.IsNullOrWhiteSpace(currentQuestion.CorrectAnswer))
            {
                currentQuestion.CorrectAnswer = "A";
                output.Warnings.Add($"Câu {currentQuestion.QuestionNumber}: chưa đánh dấu đáp án đúng (tạm đặt A).");
            }

            currentQuestion.OptionA ??= string.Empty;
            currentQuestion.OptionB ??= string.Empty;
            currentQuestion.OptionC ??= string.Empty;
            currentQuestion.OptionD ??= string.Empty;

            output.Questions.Add(currentQuestion);
            currentQuestion = null;
            collectingExplanation = false;
        }

        foreach (var rawLine in rawLines)
        {
            var line = rawLine?.Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            // 1. [PART X]
            var partMatch = PartRegex.Match(line);
            if (partMatch.Success)
            {
                FinalizePassage();
                FinalizeQuestion();
                currentPart = (QuestionPart)int.Parse(partMatch.Groups[1].Value);
                currentPassage = null;
                continue;
            }

            // 2. [PASSAGE] or [PASSAGE: Title]
            var passageMatch = PassageTagRegex.Match(line);
            if (passageMatch.Success)
            {
                FinalizePassage();
                FinalizeQuestion();
                currentPassage = new ParsedPassageDto
                {
                    TempKey = nextPassageKey++,
                    PartNumber = currentPart,
                    Title = passageMatch.Groups[1].Success ? passageMatch.Groups[1].Value.Trim() : $"Passage {nextPassageKey - 1}",
                    OrderIndex = output.Passages.Count + 1
                };
                output.Passages.Add(currentPassage);
                passageBuilder.Clear();
                collectingPassage = true;
                continue;
            }

            // 3. [ANSWER: X] or Đáp án: X
            var answerMatch = AnswerTagRegex.Match(line);
            if (answerMatch.Success && currentQuestion != null)
            {
                var ans = answerMatch.Groups[1].Success ? answerMatch.Groups[1].Value : answerMatch.Groups[2].Value;
                currentQuestion.CorrectAnswer = ans.Trim().ToUpperInvariant();
                collectingExplanation = false;
                continue;
            }

            // 4. [EXPLANATION] / Giải thích: / Gợi ý:
            var expMatch = ExplanationTagRegex.Match(line);
            if (expMatch.Success && currentQuestion != null)
            {
                var text = expMatch.Groups[1].Value.Trim();
                currentQuestion.Explanation = string.IsNullOrEmpty(currentQuestion.Explanation)
                    ? text
                    : $"{currentQuestion.Explanation}\n{text}";
                collectingExplanation = true;
                continue;
            }

            // 5. Options A. / B. / C. / D. (with optional * for correct answer)
            var optMatch = OptionRegex.Match(line);
            if (optMatch.Success && currentQuestion != null)
            {
                collectingExplanation = false;
                var isCorrect = optMatch.Groups[1].Success || optMatch.Groups[3].Success;
                var letter = optMatch.Groups[2].Value.ToUpperInvariant();
                var optText = optMatch.Groups[4].Value.Trim();

                switch (letter)
                {
                    case "A": currentQuestion.OptionA = optText; break;
                    case "B": currentQuestion.OptionB = optText; break;
                    case "C": currentQuestion.OptionC = optText; break;
                    case "D": currentQuestion.OptionD = optText; break;
                }

                if (isCorrect)
                {
                    currentQuestion.CorrectAnswer = letter;
                }
                continue;
            }

            // 6. [Q] or numbered question (e.g. 101. ...)
            var qTagMatch = QuestionTagRegex.Match(line);
            var numQMatch = !qTagMatch.Success ? NumberedQuestionRegex.Match(line) : null;
            if (qTagMatch.Success || (numQMatch != null && numQMatch.Success))
            {
                FinalizePassage();
                FinalizeQuestion();

                int qNum;
                string qContent;
                if (qTagMatch.Success)
                {
                    qNum = qTagMatch.Groups[1].Success ? int.Parse(qTagMatch.Groups[1].Value) : autoQuestionNumber;
                    qContent = qTagMatch.Groups[2].Value.Trim();
                }
                else
                {
                    qNum = int.Parse(numQMatch.Groups[1].Value);
                    qContent = numQMatch.Groups[2].Value.Trim();
                }

                autoQuestionNumber = qNum + 1;
                currentQuestion = new ParsedQuestionDto
                {
                    PassageTempKey = (currentPart == QuestionPart.Part6 || currentPart == QuestionPart.Part7)
                        ? currentPassage?.TempKey
                        : null,
                    PartNumber = currentPart,
                    QuestionNumber = qNum,
                    Content = qContent
                };
                continue;
            }

            // 7. Continuation line
            if (collectingPassage && currentPassage != null)
            {
                if (passageBuilder.Length > 0) passageBuilder.AppendLine();
                passageBuilder.Append(line);
            }
            else if (collectingExplanation && currentQuestion != null)
            {
                currentQuestion.Explanation = string.IsNullOrEmpty(currentQuestion.Explanation)
                    ? line
                    : $"{currentQuestion.Explanation}\n{line}";
            }
            else if (currentQuestion != null && string.IsNullOrEmpty(currentQuestion.OptionA))
            {
                currentQuestion.Content = string.IsNullOrEmpty(currentQuestion.Content)
                    ? line
                    : $"{currentQuestion.Content} {line}";
            }
        }

        FinalizePassage();
        FinalizeQuestion();

        output.TotalQuestions = output.Questions.Count;
        output.Part5Count = output.Questions.Count(q => q.PartNumber == QuestionPart.Part5);
        output.Part6Count = output.Questions.Count(q => q.PartNumber == QuestionPart.Part6);
        output.Part7Count = output.Questions.Count(q => q.PartNumber == QuestionPart.Part7);

        if (output.TotalQuestions == 0)
        {
            output.Warnings.Add("Không tìm thấy câu hỏi nào trong file Word. Hãy kiểm tra định dạng [PART 5], [PASSAGE], 101., A., B., C., D.");
        }

        return output;
    }

    private static readonly Regex CustomTagRegex = new(@"^\[(?:[A-Za-z0-9]+_)?([A-Z_]+)\]\s*(.*)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static ParsedWordExamDto ParseCustomTaggedLines(List<string> lines, string fileName)
    {
        var output = new ParsedWordExamDto { FileName = fileName };
        var currentPart = QuestionPart.Part5;
        ParsedPassageDto currentPassage = null;
        string pendingGroupTitle = null;
        var passageBuilder = new StringBuilder();
        var collectingPassage = false;

        ParsedQuestionDto currentQuestion = null;
        var nextPassageKey = 1;
        var autoQuestionNumber = 101;

        void FinalizeQuestion()
        {
            if (currentQuestion == null) return;
            currentQuestion.OptionA ??= string.Empty;
            currentQuestion.OptionB ??= string.Empty;
            currentQuestion.OptionC ??= string.Empty;
            currentQuestion.OptionD ??= string.Empty;
            if (string.IsNullOrWhiteSpace(currentQuestion.CorrectAnswer))
            {
                currentQuestion.CorrectAnswer = "A";
                output.Warnings.Add($"Câu {currentQuestion.QuestionNumber}: chưa có đáp án đúng (tạm đặt A).");
            }
            output.Questions.Add(currentQuestion);
            currentQuestion = null;
        }

        foreach (var line in lines)
        {
            var match = CustomTagRegex.Match(line);
            if (match.Success)
            {
                var tag = match.Groups[1].Value.ToUpperInvariant();
                var val = match.Groups[2].Value.Trim();

                switch (tag)
                {
                    case "PART":
                        FinalizeQuestion();
                        collectingPassage = false;
                        currentPassage = null;
                        pendingGroupTitle = null;
                        if (int.TryParse(val, out var pNum) && pNum >= 1 && pNum <= 7)
                        {
                            currentPart = (QuestionPart)pNum;
                        }
                        break;

                    case "GROUP_TITLE":
                        pendingGroupTitle = val;
                        if (currentPassage != null && string.IsNullOrWhiteSpace(currentPassage.Title))
                        {
                            currentPassage.Title = val;
                        }
                        break;

                    case "PASSAGE":
                        FinalizeQuestion();
                        currentPassage = new ParsedPassageDto
                        {
                            TempKey = nextPassageKey++,
                            PartNumber = currentPart,
                            Title = !string.IsNullOrWhiteSpace(pendingGroupTitle) ? pendingGroupTitle : $"Part {(int)currentPart} - Đoạn văn {nextPassageKey - 1}",
                            OrderIndex = output.Passages.Count + 1
                        };
                        output.Passages.Add(currentPassage);
                        passageBuilder.Clear();
                        if (!string.IsNullOrWhiteSpace(val))
                        {
                            passageBuilder.AppendLine(val);
                        }
                        collectingPassage = true;
                        break;

                    case "END_PASSAGE":
                        if (currentPassage != null && collectingPassage)
                        {
                            currentPassage.Content = passageBuilder.ToString().Trim();
                            passageBuilder.Clear();
                            collectingPassage = false;
                        }
                        break;

                    case "END_GROUP":
                    case "END_PART":
                        FinalizeQuestion();
                        if (currentPassage != null && collectingPassage)
                        {
                            currentPassage.Content = passageBuilder.ToString().Trim();
                            passageBuilder.Clear();
                            collectingPassage = false;
                        }
                        currentPassage = null;
                        pendingGroupTitle = null;
                        break;

                    case "QUESTION":
                        FinalizeQuestion();
                        if (currentPassage != null && collectingPassage)
                        {
                            currentPassage.Content = passageBuilder.ToString().Trim();
                            passageBuilder.Clear();
                            collectingPassage = false;
                        }
                        var qNum = int.TryParse(val, out var parsedNum) ? parsedNum : autoQuestionNumber;
                        autoQuestionNumber = qNum + 1;
                        currentQuestion = new ParsedQuestionDto
                        {
                            PartNumber = currentPart,
                            QuestionNumber = qNum,
                            PassageTempKey = (currentPart == QuestionPart.Part6 || currentPart == QuestionPart.Part7) ? currentPassage?.TempKey : null
                        };
                        break;

                    case "CONTENT":
                        if (currentQuestion != null) currentQuestion.Content = val;
                        break;

                    case "A":
                        if (currentQuestion != null) currentQuestion.OptionA = val;
                        break;

                    case "B":
                        if (currentQuestion != null) currentQuestion.OptionB = val;
                        break;

                    case "C":
                        if (currentQuestion != null) currentQuestion.OptionC = val;
                        break;

                    case "D":
                        if (currentQuestion != null) currentQuestion.OptionD = val;
                        break;

                    case "ANSWER":
                        if (currentQuestion != null && !string.IsNullOrWhiteSpace(val))
                            currentQuestion.CorrectAnswer = val.Substring(0, 1).ToUpperInvariant();
                        break;

                    case "HINT":
                    case "EXPLANATION":
                        if (currentQuestion != null) currentQuestion.Explanation = val;
                        break;

                    case "END_QUESTION":
                        FinalizeQuestion();
                        break;
                }
            }
            else if (collectingPassage && currentPassage != null)
            {
                passageBuilder.AppendLine(line);
            }
            else if (currentQuestion != null && string.IsNullOrWhiteSpace(currentQuestion.OptionA))
            {
                currentQuestion.Content = string.IsNullOrWhiteSpace(currentQuestion.Content)
                    ? line
                    : $"{currentQuestion.Content}\n{line}";
            }
        }

        if (currentPassage != null && collectingPassage)
        {
            currentPassage.Content = passageBuilder.ToString().Trim();
        }
        FinalizeQuestion();

        output.TotalQuestions = output.Questions.Count;
        output.Part5Count = output.Questions.Count(q => q.PartNumber == QuestionPart.Part5);
        output.Part6Count = output.Questions.Count(q => q.PartNumber == QuestionPart.Part6);
        output.Part7Count = output.Questions.Count(q => q.PartNumber == QuestionPart.Part7);

        return output;
    }
}
