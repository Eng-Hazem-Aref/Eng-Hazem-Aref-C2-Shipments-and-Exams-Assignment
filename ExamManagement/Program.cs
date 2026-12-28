using System.Globalization;
using System.Text;

// Task 10 - Read the exam title.
string examTitle;

while (true)
{
    Console.Write("Exam title: ");
    examTitle = (Console.ReadLine() ?? "").Trim();

    if (examTitle.Length > 0)
    {
        break;
    }

    Console.WriteLine("Title cannot be empty.");
}

// Task 10 - Validate the exam date and time in Germany.
TimeZoneInfo germanyTimeZone =
    TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

DateTime examStartGermany;

while (true)
{
    Console.Write("Exam date in Germany (yyyy-MM-dd): ");
    string enteredDate = (Console.ReadLine() ?? "").Trim();

    Console.Write("Exam time in Germany (HH:mm): ");
    string enteredTime = (Console.ReadLine() ?? "").Trim();

    string enteredDateAndTime = enteredDate + " " + enteredTime;

    bool hasValidDateAndTime = DateTime.TryParseExact(
        enteredDateAndTime,
        "yyyy-MM-dd HH:mm",
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out DateTime parsedExamStart);

    if (!hasValidDateAndTime)
    {
        Console.WriteLine("Invalid date or time.");
        continue;
    }

    if (germanyTimeZone.IsInvalidTime(parsedExamStart))
    {
        Console.WriteLine("This time does not exist. Enter another time.");
        continue;
    }

    if (germanyTimeZone.IsAmbiguousTime(parsedExamStart))
    {
        Console.WriteLine("This time happens twice. Enter another time.");
        continue;
    }

    examStartGermany = parsedExamStart;
    break;
}

// Task 10 - Validate the duration.
int examDurationMinutes;

while (true)
{
    Console.Write("Duration in minutes (1-480): ");
    string enteredDuration = (Console.ReadLine() ?? "").Trim();

    bool isValidDuration =
        int.TryParse(enteredDuration, out int parsedDuration)
        && parsedDuration >= 1
        && parsedDuration <= 480;

    if (isValidDuration)
    {
        examDurationMinutes = parsedDuration;
        break;
    }

    Console.WriteLine("Invalid duration.");
}

// Calculate official exam times and login window.
DateTime examStartUtc =
    TimeZoneInfo.ConvertTimeToUtc(examStartGermany, germanyTimeZone);

DateTime examEndUtc =
    examStartUtc.AddMinutes(examDurationMinutes);

DateTime examEndGermany =
    TimeZoneInfo.ConvertTimeFromUtc(examEndUtc, germanyTimeZone);

DateTime loginOpensUtc = examStartUtc.AddMinutes(-30);
DateTime loginClosesUtc = examStartUtc.AddMinutes(15);

// Print the official times.
StringBuilder examTimesBuilder = new StringBuilder();

examTimesBuilder.AppendLine(
    "Exam".PadRight(14) + ": " + examTitle);

examTimesBuilder.AppendLine(
    "Germany".PadRight(14) + ": "
    + examStartGermany.ToString(
        "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
    + " to "
    + examEndGermany.ToString(
        "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));

examTimesBuilder.AppendLine(
    "UTC".PadRight(14) + ": "
    + examStartUtc.ToString(
        "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
    + " to "
    + examEndUtc.ToString(
        "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));

examTimesBuilder.AppendLine(
    "Login opens".PadRight(14) + ": "
    + loginOpensUtc.ToString(
        "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
    + " UTC");

examTimesBuilder.AppendLine(
    "Login closes".PadRight(14) + ": "
    + loginClosesUtc.ToString(
        "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
    + " UTC");

Console.Write(examTimesBuilder.ToString());

// Task 11 - Read and clean the answer key.
string answerKey;

while (true)
{
    Console.Write("Answer key: ");
    string enteredAnswerKey =
        (Console.ReadLine() ?? "").Replace(" ", "").ToUpperInvariant();

    StringBuilder cleanAnswerKeyBuilder = new StringBuilder();
    bool isValidAnswerKey = enteredAnswerKey.Length > 0;

    for (int i = 0; i < enteredAnswerKey.Length; i++)
    {
        char answer = enteredAnswerKey[i];

        if (answer >= 'A' && answer <= 'D')
        {
            cleanAnswerKeyBuilder.Append(answer);
        }
        else
        {
            isValidAnswerKey = false;
            break;
        }
    }

    if (isValidAnswerKey)
    {
        answerKey = cleanAnswerKeyBuilder.ToString();
        break;
    }

    Console.WriteLine("Invalid answer key. Use the letters A to D only.");
}

// Task 12 - Clean the candidate name.
// The candidate must have at least two words.
string candidateName;

while (true)
{
    Console.Write("Candidate full name: ");
    string enteredName = (Console.ReadLine() ?? "").Trim();

    StringBuilder cleanCandidateNameBuilder = new StringBuilder();
    bool isValidName = true;
    bool previousWasSpace = true;
    bool firstLetterInWord = true;
    int wordCount = 0;

    for (int i = 0; i < enteredName.Length; i++)
    {
        char currentCharacter = enteredName[i];

        if (currentCharacter == ' ')
        {
            if (!previousWasSpace && cleanCandidateNameBuilder.Length > 0)
            {
                cleanCandidateNameBuilder.Append(' ');
                previousWasSpace = true;
                firstLetterInWord = true;
            }
        }
        else if (char.IsLetter(currentCharacter))
        {
            if (firstLetterInWord)
            {
                cleanCandidateNameBuilder.Append(
                    char.ToUpperInvariant(currentCharacter));

                wordCount++;
                firstLetterInWord = false;
            }
            else
            {
                cleanCandidateNameBuilder.Append(
                    char.ToLowerInvariant(currentCharacter));
            }

            previousWasSpace = false;
        }
        else
        {
            isValidName = false;
            break;
        }
    }

    if (isValidName
        && cleanCandidateNameBuilder.Length > 0
        && wordCount >= 2)
    {
        candidateName = cleanCandidateNameBuilder.ToString();
        break;
    }

    Console.WriteLine(
        "Invalid name. Enter first and last name, letters only.");
}

// Task 12 - Select the candidate location.
string candidateLocation;
string candidateTimeZoneId;

while (true)
{
    Console.Write(
        "Location (1 Germany, 2 Egypt, 3 UAE, 4 New York): ");

    string enteredLocation = (Console.ReadLine() ?? "").Trim();

    if (enteredLocation == "1")
    {
        candidateLocation = "Germany";
        candidateTimeZoneId = "Europe/Berlin";
        break;
    }

    if (enteredLocation == "2")
    {
        candidateLocation = "Egypt";
        candidateTimeZoneId = "Africa/Cairo";
        break;
    }

    if (enteredLocation == "3")
    {
        candidateLocation = "UAE";
        candidateTimeZoneId = "Asia/Dubai";
        break;
    }

    if (enteredLocation == "4")
    {
        candidateLocation = "New York";
        candidateTimeZoneId = "America/New_York";
        break;
    }

    Console.WriteLine("Invalid location. Enter a number from 1 to 4.");
}

TimeZoneInfo candidateTimeZone =
    TimeZoneInfo.FindSystemTimeZoneById(candidateTimeZoneId);

// Show the exam start and end in the candidate's local time.
DateTimeOffset examStartForCandidate =
    TimeZoneInfo.ConvertTime(
        new DateTimeOffset(examStartUtc),
        candidateTimeZone);

DateTimeOffset examEndForCandidate =
    TimeZoneInfo.ConvertTime(
        new DateTimeOffset(examEndUtc),
        candidateTimeZone);

Console.WriteLine(
    "Local exam start: "
    + examStartForCandidate.ToString(
        "yyyy-MM-dd HH:mm zzz", CultureInfo.InvariantCulture));

Console.WriteLine(
    "Local exam end  : "
    + examEndForCandidate.ToString(
        "yyyy-MM-dd HH:mm zzz", CultureInfo.InvariantCulture));

// Task 13 - Check the candidate login time.
bool candidateAccepted = false;
DateTime candidateLoginUtc = DateTime.MinValue;
DateTime candidateStartUtc = examStartUtc;
int availableExamMinutes = 0;

while (true)
{
    Console.Write("Local login time (yyyy-MM-dd HH:mm): ");
    string enteredLoginTime = (Console.ReadLine() ?? "").Trim();

    bool hasValidLoginTime = DateTime.TryParseExact(
        enteredLoginTime,
        "yyyy-MM-dd HH:mm",
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out DateTime parsedLoginLocalTime);

    if (!hasValidLoginTime)
    {
        Console.WriteLine("Invalid date or time.");
        continue;
    }

    if (candidateTimeZone.IsInvalidTime(parsedLoginLocalTime))
    {
        Console.WriteLine("This time does not exist. Enter another time.");
        continue;
    }

    if (candidateTimeZone.IsAmbiguousTime(parsedLoginLocalTime))
    {
        Console.WriteLine("This time happens twice. Enter another time.");
        continue;
    }

    DateTime parsedLoginUtc =
        TimeZoneInfo.ConvertTimeToUtc(
            parsedLoginLocalTime,
            candidateTimeZone);

    if (parsedLoginUtc < loginOpensUtc)
    {
        Console.WriteLine("Rejected: too early");
        break;
    }

    if (parsedLoginUtc > loginClosesUtc
        || parsedLoginUtc > examEndUtc)
    {
        Console.WriteLine("Rejected: too late");
        break;
    }

    candidateAccepted = true;
    candidateLoginUtc = parsedLoginUtc;

    if (parsedLoginUtc < examStartUtc)
    {
        int waitMinutes =
            (int)(examStartUtc - parsedLoginUtc).TotalMinutes;

        Console.WriteLine(
            "Accepted, wait " + waitMinutes + " minutes");

        // Early login does not start the candidate's exam clock.
        candidateStartUtc = examStartUtc;
        availableExamMinutes = examDurationMinutes;
    }
    else if (parsedLoginUtc == examStartUtc)
    {
        Console.WriteLine("Accepted on time");

        candidateStartUtc = examStartUtc;
        availableExamMinutes = examDurationMinutes;
    }
    else
    {
        int lateMinutes =
            (int)(parsedLoginUtc - examStartUtc).TotalMinutes;

        Console.WriteLine(
            "Accepted late by " + lateMinutes + " minutes");

        candidateStartUtc = parsedLoginUtc;
        availableExamMinutes =
            (int)(examEndUtc - parsedLoginUtc).TotalMinutes;
    }

    Console.WriteLine(
        "Available exam time: " + availableExamMinutes + " minutes");

    break;
}