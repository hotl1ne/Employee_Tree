namespace EmployeeService.Extenstions
{
    public static class EmployeeQueries
    {
        public const string SELECT_ALL_EMPLOYEES = "SELECT ID, Name, ManagerID, Enable FROM dbo.Employees";
        public const string UPDATE_EMPLOYEES_STATUS = "UPDATE dbo.Employees SET Enable = @enable WHERE ID = @id";
    }
}