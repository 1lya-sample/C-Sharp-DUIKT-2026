using System.Text;

class Program
{
    const int MinGroups = 3;
    const int MaxGroups = 5;
    const int MinStudents = 10;
    const int MaxStudents = 30;
    const int MinGrade = 1;
    const int MaxGrade = 100;

    static readonly Random random = new Random();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        int[][] groups = CreateGroups();

        for (int i = 0; i < groups.Length; i++)
        {
            PrintGroup(i + 1, groups[i]);
        }

        PrintStatistics("Потік", GetAllGrades(groups));
    }

    static int[][] CreateGroups()
    {
        int groupCount = random.Next(MinGroups, MaxGroups + 1);
        int[][] groups = new int[groupCount][];

        for (int i = 0; i < groupCount; i++)
        {
            groups[i] = CreateGroup();
        }

        return groups;
    }

    static int[] CreateGroup()
    {
        int studentCount = random.Next(MinStudents, MaxStudents + 1);
        int[] grades = new int[studentCount];

        for (int i = 0; i < studentCount; i++)
        {
            grades[i] = random.Next(MinGrade, MaxGrade + 1);
        }

        return grades;
    }

    static int[] GetAllGrades(int[][] groups)
    {
        List<int> allGrades = new List<int>();

        foreach (int[] group in groups)
        {
            allGrades.AddRange(group);
        }

        return allGrades.ToArray();
    }

    static double GetAverage(int[] grades)
    {
        int sum = 0;

        foreach (int grade in grades)
        {
            sum += grade;
        }

        return (double)sum / grades.Length;
    }

    static int GetMin(int[] grades)
    {
        int min = grades[0];

        foreach (int grade in grades)
        {
            if (grade < min)
            {
                min = grade;
            }
        }

        return min;
    }

    static int GetMax(int[] grades)
    {
        int max = grades[0];

        foreach (int grade in grades)
        {
            if (grade > max)
            {
                max = grade;
            }
        }

        return max;
    }

    static void PrintGroup(int number, int[] grades)
    {
        Console.WriteLine($"Група {number}, кількість студентів {grades.Length}, оцінки: {string.Join(" ", grades)}");
        PrintStatistics($"Група {number}", grades);
    }

    static void PrintStatistics(string title, int[] grades)
    {
        Console.WriteLine($"{title}: середній бал {GetAverage(grades):F2}, мінімальна оцінка {GetMin(grades)}, максимальна оцінка {GetMax(grades)}");
        Console.WriteLine();
    }
}
