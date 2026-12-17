using System;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;


// You'll see me initialize most of my incrementing values at 1, this is just to make it more easily fit with standard US date format
// without the need for any extra math to adjust :b
Main();

static void Main()
{
    bool is_continue = true; // True so long as the user wishes to continue
    bool is_date_highlighted = false;

    int month;
    int[] days_in_month = { 999, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
    int[] days_in_month_leap = { 999, 31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
    int[] selected_date = { 999, 999, 999 };
    int date;
    int year;
    int starting_day;

    while (is_continue) // User input loop, set false to end
    {
        string input;

        Console.Clear();
        Console.Write("Display month or select date? "); // Capture whether the user wants a month or a highlighted date, they get a whole month either way
        input = Console.ReadLine();
        if (string.Equals(input, "M", StringComparison.InvariantCultureIgnoreCase) ||
            string.Equals(input, "month", StringComparison.InvariantCultureIgnoreCase))
        {
            selected_date = MenuDisplayMonth();
            is_date_highlighted = false;
        }
        else if (string.Equals(input, "D", StringComparison.InvariantCultureIgnoreCase) ||
            string.Equals(input, "date", StringComparison.InvariantCultureIgnoreCase))
        {
            selected_date = MenuSelectDate();
            is_date_highlighted = true;
        }
        else
        {
            RejectResponse(input);
            continue;
        }
        month = selected_date[0];
        date = selected_date[1];
        year = selected_date[2];
        starting_day = GetDayOfWeek(month, date, year);

        if (CheckIfLeapYear(year)) // Checks for leap year
        {
            if (is_date_highlighted) DrawCalendar(month, days_in_month_leap[month], year, GetDayOfWeek(month, 1, year), date);
            else DrawCalendar(month, days_in_month_leap[month], year, GetDayOfWeek(month, 1, year), 0);
        }
        else
        {
            if (is_date_highlighted) DrawCalendar(month, days_in_month[month], year, GetDayOfWeek(month, 1, year), date);
            else DrawCalendar(month, days_in_month[month], year, GetDayOfWeek(month, 1, year), 0);
        }

        while (true) // Evil loop to avoid using another boolean :b
        {
            Console.Write("Make another selection? (Y/N) ");
            input = Console.ReadLine();
            if (string.Equals(input, "N", StringComparison.InvariantCultureIgnoreCase) ||
                string.Equals(input, "no", StringComparison.InvariantCultureIgnoreCase))
            {
                is_continue = false;
                break;
            }
            else if (string.Equals(input, "Y", StringComparison.InvariantCultureIgnoreCase) ||
                string.Equals(input, "yes", StringComparison.InvariantCultureIgnoreCase)) break;
            else
            {
                RejectResponse(input);
                continue;
            }
        }
    }
    Environment.Exit(0);
}


static int[] MenuDisplayMonth()
{
    bool is_valid = false;
    
    int month;
    int year;
    int[] selected_date = { 999, 999, 999 };

    string input;

    while (!is_valid)
    {
        Console.Write("Enter a month and year to display (MM/YYYY): ");
        input = Console.ReadLine();
        input = RemoveIllegalChars(input);

        if (Int32.TryParse(input, out int num)) // Checks if the input only contains integers
        {
            if (num >= 10000) // Checks if the input contains a month and a year
            {
                string temp_string = num.ToString();
                string month_string = (temp_string.Length == 5) ? temp_string.Substring(0, 1) : temp_string.Substring(0, 2);
                string year_string = (temp_string.Length == 5) ? temp_string.Substring(1, 4) : temp_string.Substring(2, 4);

                month = Int32.Parse(month_string);
                year = Int32.Parse(year_string);
                selected_date[0] = month;
                selected_date[1] = 1;
                selected_date[2] = year;

                is_valid = CheckDateIsValid(month, 1, year);
                Console.Clear();
                if (!is_valid) RejectResponse(input);
            } else RejectResponse(input);
        } else RejectResponse(input);
    }
    return selected_date;
}


static int[] MenuSelectDate()
{
    bool is_valid = false;

    int month;
    int date;
    int year;
    int[] selected_date = { 999, 999, 999 };

    string input;

    while (!is_valid)
    {
        Console.Write("Enter a date to select (MM/DD/YYYY): ");
        input = Console.ReadLine();
        input = RemoveIllegalChars(input);

        if (Int32.TryParse(input, out int num)) // Checks if the input only contains integers
        {
            if (num >= 100000) // Checks if the input contains a month, date, and year
            {
                string temp_string = num.ToString();
                string month_string;
                string date_string;
                string year_string;
                switch (temp_string.Length)
                {
                    case 6:
                        month_string = temp_string.Substring(0, 1);
                        date_string = temp_string.Substring(1, 1);
                        year_string = temp_string.Substring(2, 4);
                        break;
                    case 7:
                        month_string = temp_string.Substring(0, 1);
                        date_string = temp_string.Substring(1, 2);
                        year_string = temp_string.Substring(3, 4);
                        break;
                    default:
                        month_string = temp_string.Substring(0, 2);
                        date_string = temp_string.Substring(2, 2);
                        year_string = temp_string.Substring(4, 4);
                        break;
                }

                month = Int32.Parse(month_string);
                date = Int32.Parse(date_string);
                year = Int32.Parse(year_string);
                selected_date[0] = month;
                selected_date[1] = date;
                selected_date[2] = year;

                is_valid = CheckDateIsValid(month, date, year);
                Console.Clear();
                if (!is_valid) RejectResponse(input);
            } else RejectResponse(input);
        } else RejectResponse(input);
    }
    return selected_date;
}


static void DrawCalendar(int month, int days_in_month, int year, int starting_day, int selected_date)
{
    int date = 1; // Initialize at 1 to avoid extra math when drawing the date
    int week = 0; // Initialize at 0 so it can increment every Sunday


    DrawMonth(month, year);
    DrawLines();
    DrawDays();
    while (date <= days_in_month)
    {
        DrawLines();
        week++;
        for (int n = 1; n <= 7; n++) // n = day of the week
        {
            bool is_offset = false;
            if (week == 1 && n < starting_day) is_offset = true; // Offsets the starting date to begin on the first calendar date of the month
            DrawDates((date), n, days_in_month, selected_date, is_offset);
            if (!is_offset) date++;
        }
    }
    DrawLines(); // Draws the bottom line
    Console.WriteLine("");
}


static void DrawMonth(int month, int year)
{
    string[] months = { "NULL", "January", "February", "March", "April",
                        "May", "June", "July", "August", "September",
                        "October", "November", "December" };
    int draw_length = 36;
    int year_length = 5;
    int buffer_length = (draw_length - (months[month].Length + year_length)) / 2;

    for (int i = 0; i < draw_length; i++) // Draws the top line
    {
        string output = (i == 0 || i == draw_length - 1) ? "+" : "-";
        Console.Write(output);
    }
    Console.WriteLine(""); // Next line after drawing

    for (int i = 0; i <= draw_length; i++) // Draws the month
    {
        if (i == 0 || i == draw_length)
        {
            Console.Write("|");
        } else if (i > 0 && i < draw_length)
        {
            if (i < buffer_length || i >= buffer_length + months[month].Length + year_length)
            {
                Console.Write(" ");
            } else
            {
                Console.Write(months[month] + " " + year.ToString());
                i += months[month].Length + year_length;
            }
        }
    }
    Console.WriteLine(""); // Next line after drawing
}


static void DrawDays()
{
    string[] days = { "NULL", "Sunday", "Monday", "Tuesday", "Wednesday",
                        "Thursday", "Friday", "Saturday" };

    for (int i = 1; i <= 7; i++)
    {
        string day = days[i];
        day = Abbreviate(day);

        switch (i)
        {
            case 1:
                Console.Write("|" + day + " ");
                break;
            case 7:
                Console.WriteLine(" " + day + " |");
                break;
            default:
                Console.Write(" " + day + " ");
                break;
        }
    }
}


static void DrawLines()
{
    for (int i = 1; i <= 7; i++)
    {
        string output = (i < 7) ? "+----" : "+----+\n";
        Console.Write(output);
    }
}


static void DrawDates(int date, int day, int days_in_month, int date_selected, bool is_offset)
{
    if (date <= days_in_month && !is_offset)
    {
        string output = (date < 10) ? "| " : "|";
        Console.Write(output);
        if (date == date_selected) Console.BackgroundColor = ConsoleColor.DarkGreen; // If a date is selected, make it green...
        Console.Write(date + GetDateSuffix(date));
        if (Console.BackgroundColor != ConsoleColor.Black) Console.BackgroundColor = ConsoleColor.Black; // ...then change it back
    } else // Draws empty spaces
    {
        Console.Write("|    ");
    }

    if (day % 7 == 0) Console.WriteLine("|"); // Closes the lines after Saturday
}


static string Abbreviate(string string_long)
{
    string string_short = string_long.Substring(0, 3);
    return string_short;
}


static string GetDateSuffix(int date)
{
    if (date >= 20) date %= 10;

    switch (date)
    {
        case 1:
            return "st";
        case 2:
            return "nd";
        case 3:
            return "rd";
        default:
            return "th";
    }
}


static int GetDayOfWeek(int month, int date, int year)
{
    int[] month_codes = { 0, 3, 2, 5, 0, 3, 5, 1, 4, 6, 2, 4 };
    
    year -= (month <= 2) ? 1 : 0;
    int day = (year + (year / 4) - (year / 100) + (year / 400) + month_codes[month - 1] + date) % 7;
    return day + 1; // Add 1 to fit my numerical convention
}


static string RemoveIllegalChars(string input)
{
    string[] illegal_chars = { " ", "/", "-", "_" };
    foreach (string chars in illegal_chars) input = input.Replace(chars, string.Empty); // Removes illegal chars from string
    return input;
}


static bool CheckIfLeapYear(int year)
{
    if ((year % 4 == 0 && year % 100 != 0) || (year % 4 == 0 && year % 100 == 0 && year % 400 == 0))
        return true;
    else
        return false;
}


static bool CheckDateIsValid(int month, int date, int year)
{
    int[] days_in_month = { 999, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
    int[] days_in_month_leap = { 999, 31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
    
    if (month < 0 || month > 12) return false;
    if (CheckIfLeapYear(year))
        if (date < 0 || date > days_in_month_leap[month]) return false;
    else
        if (date < 0 || date > days_in_month[month]) return false;

    return true;
}


static void RejectResponse(string input)
{
    if (string.Equals(input, "exit", StringComparison.InvariantCultureIgnoreCase)) Environment.Exit(0);
    else
    {
        Console.BackgroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("Invalid response . . .\n");
        Console.BackgroundColor = ConsoleColor.Black;
    }
}
