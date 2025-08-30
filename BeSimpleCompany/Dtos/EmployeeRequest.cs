namespace BeSimpleCompany.Dtos
{
    public class EmployeeRequest
    {
        public string EmployeeName { get; set; }
        public string NIK { get; set; }
        public int BranchId { get; set; }
        public int PositionId { get; set; }
        public DateTime ContractStartDate { get; set; }
        public DateTime ContractEndDate { get; set; }
    }
}