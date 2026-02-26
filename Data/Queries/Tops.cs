using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;

namespace RetroDevsAPI.Data.Queries
{
    public class Tops
    {
        public static async Task lastRegisters()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString()))
                {
                    await connection.OpenAsync();
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM users ORDER BY id DESC LIMIT 40";

                    DbDataReader reader = await command.ExecuteReaderAsync();
                    Data.Lists.topLastAccounts = new List<Classes.TopUser>();

                    while (reader.Read())
                    {
                        Data.Lists.topLastAccounts.Add(new Classes.TopUser()
                        {
                            id = reader.GetInt32(reader.GetOrdinal("id")),
                            username = reader.GetString(reader.GetOrdinal("username")),
                            motto = reader.GetString(reader.GetOrdinal("motto")),
                            figure = reader.GetString(reader.GetOrdinal("look")),
                            quantity = Utils.Date.RelativeDate(
                                Utils.Date.GetDatetimeByTimestamp(
                                    reader.GetInt32(reader.GetOrdinal("account_created"))
                                )
                            )
                        });
                    }
                }

                Utils.Print.SuccessPrint("topLastRegisters", "Top registered users loaded");
            }
            catch (Exception ex)
            {
                Utils.Print.ErrorPrint("topLastRegisters", ex.ToString());
            }
        }

        public static async Task credits()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString()))
                {
                    await connection.OpenAsync();
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM users ORDER BY credits DESC LIMIT 10";

                    DbDataReader reader = await command.ExecuteReaderAsync();
                    Data.Lists.topCredits = new List<Classes.TopUser>();

                    while (reader.Read())
                    {
                        Data.Lists.topCredits.Add(new Classes.TopUser()
                        {
                            id = reader.GetInt32(reader.GetOrdinal("id")),
                            username = reader.GetString(reader.GetOrdinal("username")),
                            motto = reader.GetString(reader.GetOrdinal("motto")),
                            figure = reader.GetString(reader.GetOrdinal("look")),
                            quantity = reader.GetInt32(reader.GetOrdinal("credits"))
                        });
                    }
                }

                Utils.Print.SuccessPrint("topCredits", "Top credits loaded");
            }
            catch (Exception ex)
            {
                Utils.Print.ErrorPrint("topCredits", ex.ToString());
            }
        }

        public static async Task duckets()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString()))
                {
                    await connection.OpenAsync();
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM users ORDER BY pixels DESC LIMIT 10";

                    DbDataReader reader = await command.ExecuteReaderAsync();
                    Data.Lists.topDuckets = new List<Classes.TopUser>();

                    while (reader.Read())
                    {
                        Data.Lists.topDuckets.Add(new Classes.TopUser()
                        {
                            id = reader.GetInt32(reader.GetOrdinal("id")),
                            username = reader.GetString(reader.GetOrdinal("username")),
                            motto = reader.GetString(reader.GetOrdinal("motto")),
                            figure = reader.GetString(reader.GetOrdinal("look")),
                            quantity = reader.GetInt32(reader.GetOrdinal("pixels"))
                        });
                    }
                }

                Utils.Print.SuccessPrint("topDuckets", "Top duckets/pixels loaded");
            }
            catch (Exception ex)
            {
                Utils.Print.ErrorPrint("topDuckets", ex.ToString());
            }
        }

        public static async Task diamonds()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString()))
                {
                    await connection.OpenAsync();
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM users ORDER BY points DESC LIMIT 10";

                    DbDataReader reader = await command.ExecuteReaderAsync();
                    Data.Lists.topDiamonds = new List<Classes.TopUser>();

                    while (reader.Read())
                    {
                        Data.Lists.topDiamonds.Add(new Classes.TopUser()
                        {
                            id = reader.GetInt32(reader.GetOrdinal("id")),
                            username = reader.GetString(reader.GetOrdinal("username")),
                            motto = reader.GetString(reader.GetOrdinal("motto")),
                            figure = reader.GetString(reader.GetOrdinal("look")),
                            quantity = reader.GetInt32(reader.GetOrdinal("points"))
                        });
                    }
                }

                Utils.Print.SuccessPrint("topDiamonds", "Top diamonds/points loaded");
            }
            catch (Exception ex)
            {
                Utils.Print.ErrorPrint("topDiamonds", ex.ToString());
            }
        }

        public static async Task photos()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString()))
                {
                    await connection.OpenAsync();
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM camera_web ORDER BY id DESC LIMIT 10";

                    DbDataReader reader = await command.ExecuteReaderAsync();
                    Data.Lists.photos = new List<Classes.Photo>();

                    while (reader.Read())
                    {
                        Data.Lists.photos.Add(new Classes.Photo()
                        {
                            id = reader.GetInt32(reader.GetOrdinal("id")),
                            user = await Misc.getFriendlyAccountById(reader.GetInt32(reader.GetOrdinal("user_id"))),
                            date = Utils.Date.RelativeDate(
                                Utils.Date.GetDatetimeByTimestamp(
                                    reader.GetInt32(reader.GetOrdinal("timestamp"))
                                )
                            ),
                            photo = reader.GetString(reader.GetOrdinal("url"))
                        });
                    }
                }

                Utils.Print.SuccessPrint("topPhotos", "Photos loaded");
            }
            catch (Exception ex)
            {
                Utils.Print.ErrorPrint("topPhotos", ex.ToString());
            }
        }
    }
}
