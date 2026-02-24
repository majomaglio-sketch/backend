using MySql.Data.MySqlClient;
using System;
using System.Data.Common;
using System.Collections.Generic;
using System.Threading.Tasks;
using CryptSharp;

namespace RetroDevsAPI.Data.Queries{
    public class Article{
         public static async Task getAll(){
            try{
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                    await connection.OpenAsync().ConfigureAwait(false);
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM cms_news";

                    DbDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
                    if (reader.HasRows)
                    {
                        Data.Lists.articles = new List<Classes.Article>();
                        while (reader.Read())
                        {
                            Data.Lists.articles.Add(new Classes.Article(){
                                id = reader.GetInt32(reader.GetOrdinal("id")),
                                image = reader.GetString(reader.GetOrdinal("image")),
                                title = reader.GetString(reader.GetOrdinal("title")),
                                description = reader.GetString(reader.GetOrdinal("description")),
                                notice = reader.GetString(reader.GetOrdinal("notice")),
                                category = reader.GetString(reader.GetOrdinal("category")),
                                date = reader.GetInt32(reader.GetOrdinal("date")),
                                postedBy = await Misc.getFriendlyAccountById(reader.GetInt32(reader.GetOrdinal("posted_by"))),
                                comments = await getCommentsFromArticle(reader.GetInt32(reader.GetOrdinal("id")))
                            });
                        }

                        Data.Lists.articles.Reverse();
                    }
                }

                Utils.Print.SuccessPrint("topLastRegisters", "Top registered users loaded");
            }
            catch(Exception ex) { Utils.Print.ErrorPrint("getAllArticles", ex.ToString()); }
        }

         public static async Task<List<Classes.ArticleComment>> getCommentsFromArticle(int articleId){
            try{
                using (MySqlConnection connection = new MySqlConnection(Data.MySqlHandler.GetConnectionString())){
                    await connection.OpenAsync().ConfigureAwait(false);
                    MySqlCommand command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM cms_news_comments WHERE notice_id = @articleId";
                    command.Parameters.AddWithValue("@articleId", articleId);

                    DbDataReader reader = await command.ExecuteReaderAsync().ConfigureAwait(false);
                    if (reader.HasRows)
                    {
                        List<Classes.ArticleComment> comments = new List<Classes.ArticleComment>();
                        while (reader.Read())
                        {
                            comments.Add(new Classes.ArticleComment(){
                                id = reader.GetInt32(reader.GetOrdinal("id")),
                                user = await Misc.getFriendlyAccountById(reader.GetInt32(reader.GetOrdinal("user_id"))),
                                comment = reader.GetString(reader.GetOrdinal("comment")),
                                date = reader.GetDateTime(reader.GetOrdinal("date"))
                            });
                        }

                        return comments;
                    }
                    else return null;
                }
            }
            catch(Exception ex) { Utils.Print.ErrorPrint("getCommentsFromArticle", ex.ToString()); return null; }
        }
    }
}