﻿using gestiondereclamation.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;

namespace gestiondereclamation.Controllers
{
    public class VoteController
    {
        public string ConnectionString { get; } = @"Server=(localdb)\MSSQLLocalDB;Database=reclamations;Trusted_Connection=True;";

        private string ResolveVotesTableName()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME IN ('vote','Votes')", connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        bool hasLower = false, hasUpper = false;
                        while (reader.Read())
                        {
                            var name = reader.GetString(0);
                            if (string.Equals(name, "vote", StringComparison.OrdinalIgnoreCase)) hasLower = true;
                            if (string.Equals(name, "Votes", StringComparison.OrdinalIgnoreCase)) hasUpper = true;
                        }
                        if (hasLower) return "vote";
                        if (hasUpper) return "Votes";
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ResolveVotesTableName error: {ex.Message}");
            }
            return "Votes";
        }

        private bool ColumnExists(string tableName, string columnName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME = @t AND COLUMN_NAME = @c", connection))
                {
                    command.Parameters.AddWithValue("@t", tableName);
                    command.Parameters.AddWithValue("@c", columnName);
                    connection.Open();
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ColumnExists error: {ex.Message}");
                return false;
            }
        }

        // Method to get all votes from the database
        public List<Vote> GetAllVotes()
        {
            var votes = new List<Vote>();
            try
            {
                var table = ResolveVotesTableName();
                bool hasCandidate = ColumnExists(table, "Candidate");
                string sql = hasCandidate
                    ? $"SELECT Id, Candidate, Proposition, [Yes], [No] FROM dbo.[{table}] ORDER BY Id DESC"
                    : $"SELECT Id, NULL as Candidate, Proposition, [Yes], [No] FROM dbo.[{table}] ORDER BY Id DESC";

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            votes.Add(new Vote
                            {
                                Id = reader.GetInt32(0),
                                Candidate = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                                Proposition = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                                Yes = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                                No = reader.IsDBNull(4) ? 0 : reader.GetInt32(4)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"GetAllVotes error: {ex.Message}");
            }
            return votes;
        }

        // Method to add a new vote to the database
        public bool AddVote(Vote vote)
        {
            try
            {
                Debug.WriteLine($"Adding vote: Candidate={vote.Candidate}, Proposition={vote.Proposition}, Yes={vote.Yes}, No={vote.No}");

                var table = ResolveVotesTableName();
                bool hasCandidate = ColumnExists(table, "Candidate");

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    string query = hasCandidate
                        ? $"INSERT INTO dbo.[{table}] (Candidate, Proposition, [Yes], [No]) VALUES (@candidate, @proposition, @yes, @no); SELECT SCOPE_IDENTITY();"
                        : $"INSERT INTO dbo.[{table}] (Proposition, [Yes], [No]) VALUES (@proposition, @yes, @no); SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (hasCandidate)
                        {
                            command.Parameters.AddWithValue("@candidate", string.IsNullOrWhiteSpace(vote.Candidate) ? (object)DBNull.Value : vote.Candidate);
                        }
                        var prop = (vote.Proposition ?? string.Empty).Trim();
                        command.Parameters.AddWithValue("@proposition", prop);
                        command.Parameters.AddWithValue("@yes", vote.Yes);
                        command.Parameters.AddWithValue("@no", vote.No);

                        connection.Open();
                        var result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int newId = Convert.ToInt32(result);
                            Debug.WriteLine($"Vote added successfully with ID: {newId}");
                            return true;
                        }
                        else
                        {
                            Debug.WriteLine("Failed to add vote - no ID returned");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error adding vote: {ex.Message}");
                return false;
            }
        }

        // Method to get the total number of vote records
        public int GetTotalVotesCount()
        {
            try
            {
                var table = ResolveVotesTableName();
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand($"SELECT COUNT(*) FROM dbo.[{table}]", connection))
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"GetTotalVotesCount error: {ex.Message}");
                return 0;
            }
        }

        // Method to get the total number of votes cast (sum of Yes and No)
        public int GetTotalVotesCast()
        {
            try
            {
                var table = ResolveVotesTableName();
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand($"SELECT ISNULL(SUM([Yes] + [No]), 0) FROM dbo.[{table}]", connection))
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"GetTotalVotesCast error: {ex.Message}");
                return 0;
            }
        }

        // Method to get votes by candidate
        public List<Vote> GetVotesByCandidate(string candidate)
        {
            List<Vote> votes = new List<Vote>();

            try
            {
                var table = ResolveVotesTableName();
                bool hasCandidate = ColumnExists(table, "Candidate");
                if (!hasCandidate)
                {
                    return votes;
                }

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    string query = $"SELECT Id, Candidate, Proposition, [Yes], [No] FROM dbo.[{table}] WHERE Candidate = @candidate ORDER BY Id DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@candidate", candidate);
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                votes.Add(new Vote
                                {
                                    Id = reader.GetInt32(0),
                                    Candidate = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                                    Proposition = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                                    Yes = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                                    No = reader.IsDBNull(4) ? 0 : reader.GetInt32(4)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting votes by candidate: {ex.Message}");
            }

            return votes;
        }

        // Method to get vote counts by candidate
        public Dictionary<string, int> GetVoteCountsByCandidate()
        {
            Dictionary<string, int> voteCounts = new Dictionary<string, int>();

            try
            {
                var table = ResolveVotesTableName();
                bool hasCandidate = ColumnExists(table, "Candidate");
                if (!hasCandidate)
                {
                    return voteCounts;
                }

                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    string query = $"SELECT Candidate, SUM([Yes]) as TotalVotes FROM dbo.[{table}] GROUP BY Candidate";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string candidate = reader.IsDBNull(0) ? "Unknown" : reader.GetString(0);
                                int count = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                                voteCounts[candidate] = count;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting vote counts: {ex.Message}");
            }

            return voteCounts;
        }

        // Method to get the total Yes votes
        public int GetTotalYesVotes()
        {
            try
            {
                var table = ResolveVotesTableName();
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand($"SELECT ISNULL(SUM([Yes]), 0) FROM dbo.[{table}]", connection))
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"GetTotalYesVotes error: {ex.Message}");
                return 0;
            }
        }

        // Method to get the total No votes
        public int GetTotalNoVotes()
        {
            try
            {
                var table = ResolveVotesTableName();
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand($"SELECT ISNULL(SUM([No]), 0) FROM dbo.[{table}]", connection))
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"GetTotalNoVotes error: {ex.Message}");
                return 0;
            }
        }

        public bool UpdateVoteCounts(int id, int yesDelta, int noDelta)
        {
            try
            {
                var table = ResolveVotesTableName();
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand($"UPDATE dbo.[{table}] SET [Yes] = [Yes] + @y, [No] = [No] + @n WHERE Id = @id; SELECT @@ROWCOUNT;", connection))
                {
                    command.Parameters.AddWithValue("@y", yesDelta);
                    command.Parameters.AddWithValue("@n", noDelta);
                    command.Parameters.AddWithValue("@id", id);
                    connection.Open();
                    var result = command.ExecuteScalar();
                    int rows = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    return rows > 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"UpdateVoteCounts error: {ex.Message}");
                return false;
            }
        }

        private void EnsureVoteResponsesTable()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME='VoteResponses'", connection))
                {
                    connection.Open();
                    int exists = Convert.ToInt32(check.ExecuteScalar());
                    if (exists == 0)
                    {
                        string createSql = @"CREATE TABLE dbo.VoteResponses (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            VoteId INT NOT NULL,
                            UserId INT NOT NULL,
                            Response NVARCHAR(3) NOT NULL,
                            CreatedAt DATETIME NOT NULL DEFAULT(GETDATE())
                        );
                        CREATE UNIQUE INDEX UX_VoteResponses_Vote_User ON dbo.VoteResponses(VoteId, UserId);";
                        using (SqlCommand create = new SqlCommand(createSql, connection))
                        {
                            create.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"EnsureVoteResponsesTable error: {ex.Message}");
            }
        }

        public bool UpdateVoteCountsForUser(int voteId, int userId, bool isYes)
        {
            try
            {
                EnsureVoteResponsesTable();
                var table = ResolveVotesTableName();
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM dbo.VoteResponses WHERE VoteId=@v AND UserId=@u", connection))
                    {
                        check.Parameters.AddWithValue("@v", voteId);
                        check.Parameters.AddWithValue("@u", userId);
                        int already = Convert.ToInt32(check.ExecuteScalar());
                        if (already > 0)
                        {
                            return false;
                        }
                    }

                    using (SqlTransaction tx = connection.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand upd = new SqlCommand($"UPDATE dbo.[{table}] SET [Yes] = [Yes] + @y, [No] = [No] + @n WHERE Id = @id; SELECT @@ROWCOUNT;", connection, tx))
                            {
                                upd.Parameters.AddWithValue("@y", isYes ? 1 : 0);
                                upd.Parameters.AddWithValue("@n", isYes ? 0 : 1);
                                upd.Parameters.AddWithValue("@id", voteId);
                                var result = upd.ExecuteScalar();
                                int rows = result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                                if (rows <= 0)
                                {
                                    tx.Rollback();
                                    return false;
                                }
                            }

                            using (SqlCommand ins = new SqlCommand("INSERT INTO dbo.VoteResponses (VoteId, UserId, Response, CreatedAt) VALUES (@v, @u, @r, GETDATE())", connection, tx))
                            {
                                ins.Parameters.AddWithValue("@v", voteId);
                                ins.Parameters.AddWithValue("@u", userId);
                                ins.Parameters.AddWithValue("@r", isYes ? "Yes" : "No");
                                ins.ExecuteNonQuery();
                            }

                            tx.Commit();
                            return true;
                        }
                        catch (Exception exTx)
                        {
                            try { tx.Rollback(); } catch { }
                            Debug.WriteLine($"UpdateVoteCountsForUser transaction error: {exTx.Message}");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"UpdateVoteCountsForUser error: {ex.Message}");
                return false;
            }
        }

        // Method to check if the vote table exists
        public bool VoteTableExists()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'vote'", connection))
                {
                    connection.Open();
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"VoteTableExists error: {ex.Message}");
                return false;
            }
        }

        // Method to check if the Candidate column exists
        public bool CandidateColumnExists()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'vote' AND COLUMN_NAME = 'Candidate'", connection))
                {
                    connection.Open();
                    int result = Convert.ToInt32(command.ExecuteScalar());
                    return result > 0;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"CandidateColumnExists error: {ex.Message}");
                return false;
            }
        }
    }
}
