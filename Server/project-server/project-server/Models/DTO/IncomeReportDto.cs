namespace project_server.Models.DTO
{
    public class IncomeReportDto
    {
        public double TotalIncome { get; set; }        // סך כל הכסף שנכנס
        public int TotalTicketsSold { get; set; }     // כמה כרטיסים נמכרו בסך הכל
    }
}