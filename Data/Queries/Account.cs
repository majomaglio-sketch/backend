using MySql.Data.MySqlClient;
using System;
using System.Data.Common;
using System.Threading.Tasks;
using CryptSharp;

namespace RetroDevsAPI.Data.Queries{
    public class Account{
        public static async Task<Data.Classes.Account> loginAccount(string username, string password){
            try{
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                    await connection.OpenAsync().ConfigureAwait(false);
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM users WHERE username = @username";
                    command.Parameters.AddWithValue("@username", username);

                    DbDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
                    if (reader.HasRows)
                    {
                        while (reader.Read()){
                            string passDb = reader.GetString(reader.GetOrdinal("password"));
                            if(Crypter.CheckPassword(password, passDb)){
                                return new Classes.Account(){
                                    id = reader.GetInt32(reader.GetOrdinal("id")),
                                    email = reader.GetString(reader.GetOrdinal("mail")),
                                    password = passDb,
                                    figure = reader.GetString(reader.GetOrdinal("look")),
                                    username = username,
                                    motto = reader.GetString(reader.GetOrdinal("motto")),
                                    credits = reader.GetInt32(reader.GetOrdinal("credits")),
                                    diamonds = reader.GetInt32(reader.GetOrdinal("points")),
                                    duckets = reader.GetInt32(reader.GetOrdinal("pixels")),
                                    rank = reader.GetInt32(reader.GetOrdinal("rank")),
                                    registerDate = reader.GetInt32(reader.GetOrdinal("account_created")),
                                    lastOnline = reader.GetInt32(reader.GetOrdinal("last_online")),
                                    sso_nitro = reader.GetString(reader.GetOrdinal("auth_ticket"))
                                };
                            }
                            else return null;
                        }

                        return null;
                    }
                    else return null;
                }
            }
            catch(Exception ex) { Utils.Print.ErrorPrint("loginAccount", ex.ToString()); return null; }
        }

         public static async Task<Data.Classes.Account> getAccount(string username){
            try{
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                    await connection.OpenAsync().ConfigureAwait(false);
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM users WHERE username = @username";
                    command.Parameters.AddWithValue("@username", username);

                    DbDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
                    if (reader.HasRows)
                    {
                        while (reader.Read()){
                            return new Classes.Account(){
                                id = reader.GetInt32(reader.GetOrdinal("id")),
                                email = reader.GetString(reader.GetOrdinal("mail")),
                                password = reader.GetString(reader.GetOrdinal("password")),
                                figure = reader.GetString(reader.GetOrdinal("look")),
                                username = username,
                                motto = reader.GetString(reader.GetOrdinal("motto")),
                                credits = reader.GetInt32(reader.GetOrdinal("credits")),
                                diamonds = reader.GetInt32(reader.GetOrdinal("points")),
                                duckets = reader.GetInt32(reader.GetOrdinal("pixels")),
                                rank = reader.GetInt32(reader.GetOrdinal("rank")),
                                registerDate = reader.GetInt32(reader.GetOrdinal("account_created")),
                                lastOnline = reader.GetInt32(reader.GetOrdinal("last_online")),
                                sso_nitro = reader.GetString(reader.GetOrdinal("auth_ticket"))
                            };
                        }

                        return null;
                    }
                    else return null;
                }
            }
            catch(Exception ex) { Utils.Print.ErrorPrint("getAccount", ex.ToString()); return null; }
        }

        public static async Task updateLastLogin(Data.Classes.Account account, string ip){
            using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                await connection.OpenAsync().ConfigureAwait(false);
                MySqlCommand command = connection.CreateCommand();

                command.CommandText = "UPDATE users SET last_online = @lastLogin, ip_current = @lastIp WHERE id = @id";
                command.Parameters.AddWithValue("@lastLogin", account.lastOnline);
                command.Parameters.AddWithValue("@lastIp", ip);
                command.Parameters.AddWithValue("@id", account.id);

                await command.ExecuteReaderAsync().ConfigureAwait(false);
            }
        }

        public static async Task updateNitroSso(Data.Classes.Account account){
            using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                await connection.OpenAsync().ConfigureAwait(false);
                MySqlCommand command = connection.CreateCommand();

                command.CommandText = "UPDATE users SET auth_ticket = @sso WHERE id = @id";
                command.Parameters.AddWithValue("@sso", account.sso_nitro);
                command.Parameters.AddWithValue("@id", account.id);

                await command.ExecuteReaderAsync().ConfigureAwait(false);
            }
        }

        public static async Task updatePassword(Data.Classes.Account account){
            using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                await connection.OpenAsync().ConfigureAwait(false);
                MySqlCommand command = connection.CreateCommand();

                command.CommandText = "UPDATE users SET password = @password WHERE id = @id";
                command.Parameters.AddWithValue("@password", account.password);
                command.Parameters.AddWithValue("@id", account.id);

                await command.ExecuteReaderAsync().ConfigureAwait(false);
            }
        }

        public static async Task updateEmail(Data.Classes.Account account){
            using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                await connection.OpenAsync().ConfigureAwait(false);
                MySqlCommand command = connection.CreateCommand();

                command.CommandText = "UPDATE users SET mail = @email WHERE id = @id";
                command.Parameters.AddWithValue("@email", account.email);
                command.Parameters.AddWithValue("@id", account.id);

                await command.ExecuteReaderAsync().ConfigureAwait(false);
            }
        }

        public static async Task<bool> checkIfUsernameExists(string username){
            try{
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                    await connection.OpenAsync().ConfigureAwait(false);
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT null FROM users WHERE username = @username";
                    command.Parameters.AddWithValue("@username", username);

                    DbDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
                    return reader.HasRows;
                }
            }
            catch(Exception ex) { Utils.Print.ErrorPrint("checkIfUsernameExists", ex.ToString()); return true; }
        }

        public static async Task<int> checkIfUsernameOrIpIsBanned(string username){
            try{
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                    await connection.OpenAsync().ConfigureAwait(false);
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM bans WHERE value = @username AND ban_expire > UNIX_TIMESTAMP(NOW())";
                    command.Parameters.AddWithValue("@username", username);

                    DbDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
                    if(reader.HasRows){
                        while (reader.Read()){
                            return reader.GetInt32(reader.GetOrdinal("ban_expire"));
                        }
                    }

                    return 0;
                }
            }
            catch(Exception ex) { Utils.Print.ErrorPrint("checkIfUsernameOrIpIsBanned", ex.ToString()); return 0; }
        }


        public static async Task<int> createAccount(string username, string email, string password, string figure){
            try{
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                    await connection.OpenAsync().ConfigureAwait(false);
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "INSERT INTO users (username, look, password, mail, motto, account_created, last_online, auth_ticket, gender, `rank`, credits, pixels, points) VALUES (@username, @figure, @password, @email, @motto, @regTimestamp, @lastOnline, @authTicket, @gender, @rank, @credits, @pixels, @points)";
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@figure", figure);
                    command.Parameters.AddWithValue("@password", CryptSharp.Crypter.Blowfish.Crypt(password));
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@motto", "Nuovo su Habbo!");
                    command.Parameters.AddWithValue("@lastOnline", Utils.Date.GetTimestampFromNow());
                    command.Parameters.AddWithValue("@regTimestamp", Utils.Date.GetTimestampFromNow());
                    command.Parameters.AddWithValue("@authTicket", Utils.Random.GenerateRandomString());
                    command.Parameters.AddWithValue("@gender", "M");
                    command.Parameters.AddWithValue("@rank", 1);
                    command.Parameters.AddWithValue("@credits", 50000);
                    command.Parameters.AddWithValue("@pixels", 0);
                    command.Parameters.AddWithValue("@points", 0);

                    await command.ExecuteReaderAsync().ConfigureAwait(false);
                    return (int)command.LastInsertedId;
                }
            }
            catch(Exception ex) { Utils.Print.ErrorPrint("createAccount", ex.ToString()); return 0;}
        }
    }
}
