using MySql.Data.MySqlClient;
using System;
using System.Data.Common;
using System.Threading.Tasks;

namespace RetroDevsAPI.Data.Queries{
    public class Misc{
        public static async Task<Classes.FriendlyAccount> getFriendlyAccountById(int id){
            try{
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                    await connection.OpenAsync().ConfigureAwait(false);
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM users WHERE id = @id";
                    command.Parameters.AddWithValue("@id", id);

                    DbDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
                    if(reader.HasRows){
                        while(reader.Read()){
                            return new Classes.FriendlyAccount(){
                                id = id,
                                figure = reader.GetString(reader.GetOrdinal("look")),
                                username = reader.GetString(reader.GetOrdinal("username")),
                                motto = reader.GetString(reader.GetOrdinal("motto")),
                                credits = reader.GetInt32(reader.GetOrdinal("credits")),
                                diamonds = reader.GetInt32(reader.GetOrdinal("points")),
                                duckets = reader.GetInt32(reader.GetOrdinal("pixels"))
                            };
                        }
                        return null;
                    } else return null;
                }
            } catch(Exception ex) { Utils.Print.ErrorPrint("getFriendlyAccountById", ex.ToString()); return null; }
        }
    }
}