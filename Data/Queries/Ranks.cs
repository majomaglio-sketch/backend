using MySql.Data.MySqlClient;
using System;
using System.Data.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RetroDevsAPI.Data.Queries
{
    public class Ranks
    {
        public static async Task getAll()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString()))
                {
                    await connection.OpenAsync().ConfigureAwait(false);
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM permissions WHERE id > 1";

                    DbDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

                    Data.Lists.ranks = new List<Classes.Rank>();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            int permissionId = reader.GetInt32(reader.GetOrdinal("id"));

                            Data.Lists.ranks.Add(new Classes.Rank()
                            {
                                id = permissionId,
                                name = reader.GetString(reader.GetOrdinal("rank_name")),
                                staffs = await getStaffs(permissionId)
                            });
                        }

                        Data.Lists.ranks.Reverse();
                    }
                }

                Utils.Print.SuccessPrint("getAllRanks", "Ranks loaded");
            }
            catch (Exception ex)
            {
                Utils.Print.ErrorPrint("getAllRanks", ex.ToString());
            }
        }

        public static async Task<List<Classes.FriendlyStaffAccount>> getStaffs(int permissionId)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString()))
                {
                    await connection.OpenAsync().ConfigureAwait(false);
                    MySqlCommand command = connection.CreateCommand();

                    command.CommandText = "SELECT * FROM users WHERE `rank` = @permission AND hidden_staff = 0";
                    command.Parameters.AddWithValue("@permission", permissionId);

                    DbDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

                    List<Classes.FriendlyStaffAccount> staffs = new List<Classes.FriendlyStaffAccount>();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            staffs.Add(new Classes.FriendlyStaffAccount()
                            {
                                id = reader.GetInt32(reader.GetOrdinal("id")),
                                figure = reader.GetString(reader.GetOrdinal("look")),
                                username = reader.GetString(reader.GetOrdinal("username")),
                                motto = reader.GetString(reader.GetOrdinal("motto")),
                                lastOnline = Utils.Date.RelativeDate(
                                    Utils.Date.GetDatetimeByTimestamp(
                                        reader.GetInt32(reader.GetOrdinal("last_online"))
                                    )
                                ),
                                staffTask = "" // Campo non presente in Arcturus
                            });
                        }
                    }

                    return staffs;
                }
            }
            catch (Exception ex)
            {
                Utils.Print.ErrorPrint("getStaffs", ex.ToString());
                return new List<Classes.FriendlyStaffAccount>();
            }
        }
    }
}
