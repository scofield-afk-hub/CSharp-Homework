using System;
using System.Text;
class Loan : IComparable<Loan>
{
    public string Title, Member;
    public DateTime LoanDate, DueDate;

    public Loan(string title, string member)
    {
        Title = title.Trim();
        Member = member.Trim();
        LoanDate = DateTime.Today;
        DueDate = LoanDate.AddDays(14);
    }

    public int CompareTo(Loan? other)
    {
        return DueDate.CompareTo(other!.DueDate);
    }
}
class Program
{
    static void Main()
    {
        Console.Write("Member: ");
        string member = Console.ReadLine()!.Trim();

        Console.Write("Title: ");
        string title = Console.ReadLine()!.Trim();

        Console.Write("Book code: ");
        string code = Console.ReadLine()!;

        if (!code.StartsWith("LIB-") || code.Split('-').Length != 3)
        {
            Console.WriteLine("Invalid code");
            return;
        }

        Loan loan = new Loan(title, member);

        Console.Write("Return date (dd.MM.yyyy): ");
        DateTime returnDate = DateTime.ParseExact(
            Console.ReadLine()!, "dd.MM.yyyy", null);

        int lateDays = Math.Max(0, (returnDate - loan.DueDate).Days);
        int fee = lateDays * 5;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Member: " + loan.Member);
        sb.AppendLine("Title: " + loan.Title);
        sb.AppendLine("Code: " + code);
        sb.AppendLine("Loan Date: " + loan.LoanDate.ToString("dd.MM.yyyy"));
        sb.AppendLine("Due Date: " + loan.DueDate.ToString("dd.MM.yyyy"));
        sb.AppendLine("Return Date: " + returnDate.ToString("dd.MM.yyyy"));
        sb.AppendLine("Late Days: " + lateDays);
        sb.AppendLine("Fee: " + fee + " TL");

        Console.WriteLine(sb);
    }
}