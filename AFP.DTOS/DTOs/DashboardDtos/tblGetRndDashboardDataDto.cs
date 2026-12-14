namespace AFP.DTOS.DTOs.DashboardDtos
{
    public class tblGetRndDashboardDataDto
    {
        public tblRndBookPlanDto? RndBookPlan { get; set; }
        public tblTotalIncluededBooksDto? TotalIncluededBooks { get; set; }
        public List<tblYearlyProjectDto>? YearlyProjects { get; set; }
        public tblDueTaskDto? DueTask { get; set; }
        public tblTaskDistributionDto? TaskDistribution { get; set; }
        public tblTaskDistributionDto? SubTaskDistribution { get; set; }

    }

    public class tblRndBookPlanDto
    {
        public long CompletedBooks { get; set; }
        public long InprogressBooks { get; set; }
    }
    public class tblTotalIncluededBooksDto
    {
        public long ApprovedBooks { get; set; }
        public long InprogressBooks { get; set; }
    }

    public class tblYearlyProjectDto
    {
        public long TotalProjects { get; set; }
        public string? FiscalYear { get; set; }
    }

    public class tblDueTaskDto
    {
        public tblStatusDto? MyBookStatus { get; set; }
        public tblStatusDto? TaskScheduler { get; set; }
        public tblStatusDto? SubTaskScheduler { get; set; }
        public tblStatusDto? PaymentRequest { get; set; }
        public tblStatusDto? BillGenerate { get; set; }
    }

    public class tblStatusDto
    {
        public long sl { get; set; }
        public string? Title { get; set; }
        public string? Url { get; set; }
        public List<tblStatusValueDto>? Status { get; set; }
    }

    public class tblStatusValueDto
    {
        public string? labels { get; set; }
        public long value { get; set; }
    }

    public class tblTaskDistributionDto
    {
        public List<string>? labels { get; set; }
        public List<int>? CountTask { get; set; }
    }
}
