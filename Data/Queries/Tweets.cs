using MySql.Data.MySqlClient;
using System;
using System.Data.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RetroDevsAPI.Data.Queries{
    public class Tweets{
        public static async Task getAll(){
            try{
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                    await connection.OpenAsync().ConfigureAwait(false);
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM cms_tweets";

                    DbDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
                    if (reader.HasRows)
                    {
                        Data.Lists.tweets = new List<Classes.Tweet>();
                        while (reader.Read())
                        {
                            Data.Lists.tweets.Add(new Classes.Tweet(){
                                id = reader.GetInt32(reader.GetOrdinal("id")),
                                user = await Misc.getFriendlyAccountById(reader.GetInt32(reader.GetOrdinal("user_id"))),
                                tweet = reader.GetString(reader.GetOrdinal("tweet")),
                                date = reader.GetInt32(reader.GetOrdinal("date"))
                            });
                        }
                    }
                }

                Utils.Print.SuccessPrint("getAllTweets", "Tweets loaded");
            }
            catch(Exception ex) { Utils.Print.ErrorPrint("getAllTweets", ex.ToString()); }
        }

        public static async Task<int> createTweet(int userId, string tweet){
            try{
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                    await connection.OpenAsync().ConfigureAwait(false);
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "INSERT INTO cms_tweets (user_id, tweet, date) VALUES (@userId, @tweet, @date)";
                    command.Parameters.AddWithValue("@userId", userId);
                    command.Parameters.AddWithValue("@tweet", tweet);
                    command.Parameters.AddWithValue("@date", Utils.Date.GetTimestampFromNow());

                    await command.ExecuteReaderAsync().ConfigureAwait(false);
                    return (int)command.LastInsertedId;
                }
            }
            catch(Exception ex) { Utils.Print.ErrorPrint("createTweet", ex.ToString()); return 0;}
        }

        public static async Task deleteTweet(int id){
            try{
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                    await connection.OpenAsync().ConfigureAwait(false);
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "DELETE FROM cms_tweets WHERE id = @id";
                    command.Parameters.AddWithValue("@id", id);

                    await command.ExecuteReaderAsync().ConfigureAwait(false);
                }
            }
            catch(Exception ex) { Utils.Print.ErrorPrint("deleteTweet", ex.ToString());}
        }
    }
}