using System.Globalization;
using System.Text;

string reference;

while (true)
{
    Console.Write("Shipment reference: ");
    reference = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

    bool isValid = reference.Length == 7 && reference.StartsWith("SH-");

    if (isValid)
    {
        for (int i = 3; i < reference.Length; i++)
        {
            if (reference[i] < '0' || reference[i] > '9')
            {
                isValid = false;
                break;
            }
        }
    }

    if (isValid)
    {
        break;
    }

    Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
}

string customerName;

while (true)
{
    Console.Write("Customer name: ");
    string enteredName = (Console.ReadLine() ?? "").Trim();

    StringBuilder cleanNameBuilder = new StringBuilder();
    bool isValidName = true;
    bool previousWasSpace = true;
    bool firstLetterInWord = true;

    for (int i = 0; i < enteredName.Length; i++)
    {
        char currentCharacter = enteredName[i];

        if (currentCharacter == ' ')
        {
            if (!previousWasSpace && cleanNameBuilder.Length > 0)
            {
                cleanNameBuilder.Append(' ');
                previousWasSpace = true;
                firstLetterInWord = true;
            }
        }
        else if (char.IsLetter(currentCharacter))
        {
            if (firstLetterInWord)
            {
                cleanNameBuilder.Append(char.ToUpperInvariant(currentCharacter));
                firstLetterInWord = false;
            }
            else
            {
                cleanNameBuilder.Append(char.ToLowerInvariant(currentCharacter));
            }

            previousWasSpace = false;
        }
        else
        {
            isValidName = false;
            break;
        }
    }

    if (isValidName && cleanNameBuilder.Length > 0)
    {
        customerName = cleanNameBuilder.ToString();
        break;
    }

    Console.WriteLine("Invalid name. Use letters and spaces only.");
}

string origin;
string originTimeZoneId;

while (true)
{
    Console.Write("Origin (Berlin, Cairo or Dubai): ");
    string enteredOrigin = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

    if (enteredOrigin == "berlin")
    {
        origin = "Berlin";
        originTimeZoneId = "Europe/Berlin";
        break;
    }

    if (enteredOrigin == "cairo")
    {
        origin = "Cairo";
        originTimeZoneId = "Africa/Cairo";
        break;
    }

    if (enteredOrigin == "dubai")
    {
        origin = "Dubai";
        originTimeZoneId = "Asia/Dubai";
        break;
    }

    Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
}

string destination;

while (true)
{
    Console.Write("Destination (Berlin, Cairo or Dubai): ");
    string enteredDestination =
        (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

    if (enteredDestination == "berlin")
    {
        destination = "Berlin";
    }
    else if (enteredDestination == "cairo")
    {
        destination = "Cairo";
    }
    else if (enteredDestination == "dubai")
    {
        destination = "Dubai";
    }
    else
    {
        Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        continue;
    }

    if (destination == origin)
    {
        Console.WriteLine("Destination must be different from origin.");
        continue;
    }

    break;
}

string category;

while (true)
{
    Console.Write("Category (Express, Standard or Heavy Cargo): ");
    string enteredCategory =
        (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

    if (enteredCategory == "express")
    {
        category = "Express";
        break;
    }

    if (enteredCategory == "standard")
    {
        category = "Standard";
        break;
    }

    if (enteredCategory == "heavy cargo")
    {
        category = "Heavy Cargo";
        break;
    }

    Console.WriteLine("Unknown category.");
}

TimeZoneInfo originTimeZone =
    TimeZoneInfo.FindSystemTimeZoneById(originTimeZoneId);

DateTime registrationLocalTime;

while (true)
{
    Console.Write("Registration date (yyyy-MM-dd): ");
    string enteredDate = (Console.ReadLine() ?? "").Trim();

    Console.Write("Registration time (HH:mm): ");
    string enteredTime = (Console.ReadLine() ?? "").Trim();

    string enteredDateAndTime = enteredDate + " " + enteredTime;

    bool hasValidDateAndTime = DateTime.TryParseExact(
        enteredDateAndTime,
        "yyyy-MM-dd HH:mm",
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out DateTime parsedRegistrationTime);

    if (!hasValidDateAndTime)
    {
        Console.WriteLine("Invalid date or time.");
        continue;
    }

    if (originTimeZone.IsInvalidTime(parsedRegistrationTime))
    {
        Console.WriteLine("This time does not exist. Enter another time.");
        continue;
    }

    if (originTimeZone.IsAmbiguousTime(parsedRegistrationTime))
    {
        Console.WriteLine("This time happens twice. Enter another time.");
        continue;
    }

    registrationLocalTime = parsedRegistrationTime;
    break;
}

TimeSpan openingTime;
TimeSpan cutoffTime;

if (origin == "Berlin")
{
    openingTime = new TimeSpan(8, 0, 0);
    cutoffTime = new TimeSpan(15, 0, 0);
}
else if (origin == "Cairo")
{
    openingTime = new TimeSpan(9, 0, 0);
    cutoffTime = new TimeSpan(14, 0, 0);
}
else
{
    openingTime = new TimeSpan(8, 0, 0);
    cutoffTime = new TimeSpan(16, 0, 0);
}

DateTime dispatchLocalTime;

if (IsWorkingDay(origin, registrationLocalTime.DayOfWeek)
    && registrationLocalTime.TimeOfDay < openingTime)
{
    dispatchLocalTime = registrationLocalTime.Date + openingTime;
}
else if (IsWorkingDay(origin, registrationLocalTime.DayOfWeek)
         && registrationLocalTime.TimeOfDay <= cutoffTime)
{
    dispatchLocalTime = registrationLocalTime;
}
else
{
    DateTime nextDispatchDate =
        GetNextWorkingDate(origin, registrationLocalTime.Date);

    dispatchLocalTime = nextDispatchDate + openingTime;
}

DateTime dispatchUtc =
    TimeZoneInfo.ConvertTimeToUtc(dispatchLocalTime, originTimeZone);

string destinationTimeZoneId;

if (destination == "Berlin")
{
    destinationTimeZoneId = "Europe/Berlin";
}
else if (destination == "Cairo")
{
    destinationTimeZoneId = "Africa/Cairo";
}
else
{
    destinationTimeZoneId = "Asia/Dubai";
}

TimeZoneInfo destinationTimeZone =
    TimeZoneInfo.FindSystemTimeZoneById(destinationTimeZoneId);

DateTime destinationDispatchLocalTime =
    TimeZoneInfo.ConvertTimeFromUtc(dispatchUtc, destinationTimeZone);

int deliveryWorkingDays;

if (category == "Express")
{
    deliveryWorkingDays = 1;
}
else if (category == "Standard")
{
    deliveryWorkingDays = 3;
}
else
{
    deliveryWorkingDays = 5;
}

TimeSpan destinationClosingTime;

if (destination == "Berlin")
{
    destinationClosingTime = new TimeSpan(17, 0, 0);
}
else if (destination == "Cairo")
{
    destinationClosingTime = new TimeSpan(16, 0, 0);
}
else
{
    destinationClosingTime = new TimeSpan(18, 0, 0);
}

DateTime deadlineDate = destinationDispatchLocalTime.Date;
int countedWorkingDays = 0;

while (countedWorkingDays < deliveryWorkingDays)
{
    deadlineDate = deadlineDate.AddDays(1);

    if (IsWorkingDay(destination, deadlineDate.DayOfWeek))
    {
        countedWorkingDays++;
    }
}

DateTime deadlineLocalTime = deadlineDate + destinationClosingTime;

DateTime deadlineUtc =
    TimeZoneInfo.ConvertTimeToUtc(deadlineLocalTime, destinationTimeZone);

string deliveryAnswer;

while (true)
{
    Console.Write("Delivered? (Y/N): ");
    deliveryAnswer = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

    if (deliveryAnswer == "Y" || deliveryAnswer == "N")
    {
        break;
    }

    Console.WriteLine("Invalid input. Enter Y or N.");
}

bool isDelivered = deliveryAnswer == "Y";
DateTime deliveryLocalTime = DateTime.MinValue;
DateTime deliveryUtc = DateTime.MinValue;
TimeSpan tripTime = TimeSpan.Zero;

DateTime currentTimeUtc =
    new DateTime(2026, 12, 24, 15, 0, 0, DateTimeKind.Utc);

if (isDelivered)
{
    while (true)
    {
        Console.Write("Actual delivery (yyyy-MM-dd HH:mm): ");
        string enteredDeliveryTime = (Console.ReadLine() ?? "").Trim();

        bool hasValidDeliveryTime = DateTime.TryParseExact(
            enteredDeliveryTime,
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime parsedDeliveryLocalTime);

        if (!hasValidDeliveryTime
            || destinationTimeZone.IsInvalidTime(parsedDeliveryLocalTime)
            || destinationTimeZone.IsAmbiguousTime(parsedDeliveryLocalTime))
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        DateTime parsedDeliveryUtc =
            TimeZoneInfo.ConvertTimeToUtc(
                parsedDeliveryLocalTime,
                destinationTimeZone);

        if (parsedDeliveryUtc < dispatchUtc
            || parsedDeliveryUtc > currentTimeUtc)
        {
            Console.WriteLine("Delivery time is not possible.");
            continue;
        }

        deliveryLocalTime = parsedDeliveryLocalTime;
        deliveryUtc = parsedDeliveryUtc;
        tripTime = deliveryUtc - dispatchUtc;
        break;
    }
}

string shipmentStatus;

if (isDelivered)
{
    if (deliveryUtc <= deadlineUtc)
    {
        shipmentStatus = "Delivered on Time";
    }
    else
    {
        shipmentStatus = "Delivered Late";
    }
}
else if (currentTimeUtc < dispatchUtc)
{
    shipmentStatus = "Scheduled";
}
else if (currentTimeUtc <= deadlineUtc)
{
    shipmentStatus = "In Transit";
}
else
{
    shipmentStatus = "Overdue";
}

bool IsWorkingDay(string center, DayOfWeek day)
{
    if (center == "Berlin")
    {
        return day != DayOfWeek.Saturday
               && day != DayOfWeek.Sunday;
    }

    if (center == "Cairo")
    {
        return day != DayOfWeek.Friday
               && day != DayOfWeek.Saturday;
    }

    return day != DayOfWeek.Sunday;
}

DateTime GetNextWorkingDate(string center, DateTime date)
{
    DateTime nextDate = date.AddDays(1);

    while (!IsWorkingDay(center, nextDate.DayOfWeek))
    {
        nextDate = nextDate.AddDays(1);
    }

    return nextDate;
}