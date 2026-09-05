using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement_DAL.Dashboard_DAL
{
    public static class DashboardData
    {
        public static DataSet GetDashboardData()
        {
            DataSet dataSet = new DataSet();

            string query =
                @"

                -- =========================
                -- Dashboard Summary
                -- =========================

                SELECT
                    (SELECT COUNT(*) FROM Properties) AS TotalProperties,

                    (
                        SELECT COUNT(*)
                        FROM RentalContracts
                        WHERE ContractStatusID = 1
                    ) AS ActiveRentalContracts,

                    (
                        SELECT COUNT(*)
                        FROM Clients
                        WHERE IsActive = 1
                    ) AS ActiveClients,

                    (
                        SELECT COUNT(*)
                        FROM RentalInstallments ri

                        LEFT JOIN
                        (
                            SELECT
                                InstallmentID,
                                SUM(Amount) AS TotalPaid
                            FROM Payments
                            GROUP BY InstallmentID
                        ) p
                            ON ri.InstallmentID = p.InstallmentID

                        WHERE ri.DueDate >= CAST(GETDATE() AS date)
                          AND ri.DueDate <= DATEADD(DAY, 7, CAST(GETDATE() AS date))
                          AND COALESCE(p.TotalPaid, 0) < ri.Amount
                    ) AS UpcomingInstallments;


                -- =========================
                -- Recent Rental Contracts
                -- =========================

                SELECT TOP 5
                    rc.RentalContractID AS [Contract ID],

                    LTRIM(RTRIM(
                        CONCAT(
                            c.FirstName,
                            ' ',
                            ISNULL(c.MiddleName + ' ', ''),
                            c.LastName
                        )
                    )) AS [Client],

                    CASE
                        WHEN rc.PropertyID IS NOT NULL
                            THEN CONCAT('Property #', rc.PropertyID)

                        WHEN rc.ResidentialPropertyID IS NOT NULL
                            THEN CONCAT('Residential #', rc.ResidentialPropertyID)

                        WHEN rc.CommercialPropertyID IS NOT NULL
                            THEN CONCAT('Commercial #', rc.CommercialPropertyID)

                        ELSE 'Unknown'
                    END AS [Property],

                    rc.StartDate AS [Start Date],
                    rc.EndDate AS [End Date],
                    cs.StatusNameEn AS [Status]

                FROM RentalContracts rc

                INNER JOIN Clients c
                    ON rc.ClientID = c.ClientID

                INNER JOIN ContractStatuses cs
                    ON rc.ContractStatusID = cs.ContractStatusID

                ORDER BY rc.CreatedAt DESC;


                -- =========================
                -- Due / Upcoming Installments
                -- =========================

                SELECT TOP 5

                    LTRIM(RTRIM(
                        CONCAT(
                            c.FirstName,
                            ' ',
                            ISNULL(c.MiddleName + ' ', ''),
                            c.LastName
                        )
                    )) AS [Client],

                    ri.Amount AS [Amount],
                    CONVERT(varchar(10), ri.DueDate, 101) AS [Due Date]

                FROM RentalInstallments ri

                INNER JOIN RentalContracts rc
                    ON ri.RentalContractID = rc.RentalContractID

                INNER JOIN Clients c
                    ON rc.ClientID = c.ClientID

                LEFT JOIN
                (
                    SELECT
                        InstallmentID,
                        SUM(Amount) AS TotalPaid
                    FROM Payments
                    GROUP BY InstallmentID
                ) p
                    ON ri.InstallmentID = p.InstallmentID

                WHERE ri.DueDate >= CAST(GETDATE() AS date)
                  AND ri.DueDate <= DATEADD(DAY, 7, CAST(GETDATE() AS date))
                  AND COALESCE(p.TotalPaid, 0) < ri.Amount

                ORDER BY ri.DueDate ASC;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                try
                {
                    connection.Open();

                    adapter.Fill(dataSet);

                    if (dataSet.Tables.Count > 0)
                        dataSet.Tables[0].TableName = "Summary";

                    if (dataSet.Tables.Count > 1)
                        dataSet.Tables[1].TableName = "RecentRentalContracts";

                    if (dataSet.Tables.Count > 2)
                        dataSet.Tables[2].TableName = "UpcomingInstallments";
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                }
            }

            return dataSet;
        }
    }
}
