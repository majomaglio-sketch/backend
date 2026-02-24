using WebSocketSharp.NetCore;
using WebSocketSharp.NetCore.Server;
using Newtonsoft.Json;
using CryptSharp;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace RetroDevsAPI.Network.Services.Website
{
    public class Website : WebSocketBehavior
    {
        public static bool maintenance = false;
        public static string maintenanceCode = "609100789";
        protected override void OnOpen()
        {
            Data.Classes.Client client = Data.Lists.clients.Find(x => x.webSocket != null && x.webSocket == Context.WebSocket);
            if (client != null) client.webSocket = Context.WebSocket;
            else Data.Lists.clients.Add(new Data.Classes.Client() { webSocket = Context.WebSocket });

            if (maintenance) sendPacket(new Packets.Outgoing.Data("connected", "maintenace"));
            else sendPacket(new Packets.Outgoing.Data("connected", "success"));
        }

        protected override void OnClose(CloseEventArgs e)
        {
            Data.Classes.Client client = Data.Lists.clients.Find(x => x.webSocket == Context.WebSocket);
            if (client != null) Data.Lists.clients.Remove(client);
        }

        protected async override void OnMessage(MessageEventArgs e)
        {
            try
            {
                dynamic packet = JsonConvert.DeserializeObject(e.Data);

                if (Data.Globals.debugMode && packet.type != "ping") Utils.Print.InfoPrint("WebsitePacket", e.Data);

                Data.Classes.Client client = Data.Lists.clients.Find(x => x.webSocket == Context.WebSocket);
                if (client != null)
                {
                    if (packet.type != null)
                    {
                        if (packet.type == "maintenanceCode")
                        {
                            if ((string)packet.code == maintenanceCode) sendPacket(new Packets.Outgoing.Data("maintenanceResponse", "ok"));
                            else sendPacket(new Packets.Outgoing.Data("maintenanceResponse", "error"));
                        }

                        if (packet.type == "ping") sendPacket(new Packets.Outgoing.Data("pingResponse", "pong"));

                        if (packet.type == "getLastRegisters") sendPacket(new Packets.Outgoing.Data("lastRegistersResponse", Data.Lists.topLastAccounts));

                        if (packet.type == "getArticles") sendPacket(new Packets.Outgoing.Data("articlesResponse", Data.Lists.articles));

                        if (packet.type == "getRanks") sendPacket(new Packets.Outgoing.Data("ranksResponse", Data.Lists.ranks));

                        if (packet.type == "getPhotos") sendPacket(new Packets.Outgoing.Data("photosResponse", Data.Lists.photos));

                        if (packet.type == "getVips") sendPacket(new Packets.Outgoing.Data("vipsResponse", Data.Lists.ranks.FindAll(x => x.id == 2)));

                        if (packet.type == "getArticle")
                        {
                            Data.Classes.Article article = Data.Lists.articles.Find(x => x.id == (int)packet.id);
                            if (article != null) sendPacket(new Packets.Outgoing.Data("articleResponse", article));
                            else sendPacket(new Packets.Outgoing.Data("articleResponse", "error"));
                        }

                        if (packet.type == "getTops")
                        {
                            dynamic tops = new System.Dynamic.ExpandoObject();
                            tops.lastRegisters = Data.Lists.topLastAccounts;
                            tops.credits = Data.Lists.topCredits;
                            tops.duckets = Data.Lists.topDuckets;
                            tops.diamonds = Data.Lists.topDiamonds;

                            sendPacket(new Packets.Outgoing.Data("topsResponse", tops));
                        }

                        if (packet.type == "auth")
                        {
                            Data.Classes.Account account = Data.Lists.accounts.Find(x => x.sso_cms == (string)packet.sso);
                            if (account != null)
                            {
                                client.account = account;
                                sendPacket(new Packets.Outgoing.Data("authResponse", account));
                            }
                            else sendPacket(new Packets.Outgoing.Data("authResponse", "error"));
                        }

                        if (packet.type == "login")
                        {
                            Data.Classes.Account account = Data.Lists.accounts.Find(x => x.username == (string)packet.username);
                            if (account == null)
                            {
                                account = await Data.Queries.Account.loginAccount((string)packet.username, (string)packet.password);
                                if (account == null) sendPacket(new Packets.Outgoing.Data("loginResponse", "invalid credentials"));
                                else
                                {
                                    int banUsername = await Data.Queries.Account.checkIfUsernameOrIpIsBanned(account.username);
                                    if (banUsername != 0)
                                    {
                                        dynamic banInfo = new System.Dynamic.ExpandoObject();
                                        banInfo.data = "banned";
                                        banInfo.expire = banUsername;

                                        sendPacket(new Packets.Outgoing.Data("loginResponse", banInfo));
                                    }

                                    int banIp = await Data.Queries.Account.checkIfUsernameOrIpIsBanned(Context.UserEndPoint.Address.ToString().Split(":")[0]);
                                    if (banIp != 0)
                                    {
                                        dynamic banInfo = new System.Dynamic.ExpandoObject();
                                        banInfo.data = "banned";
                                        banInfo.expire = banUsername;

                                        sendPacket(new Packets.Outgoing.Data("loginResponse", banInfo));
                                    }

                                    account.lastOnline = Utils.Date.GetTimestampFromNow();

                                    account.sso_cms = Utils.Random.GenerateRandomString();
                                    account.sso_nitro = Utils.Random.GenerateRandomString();

                                    
                                    await Data.Queries.Account.updateNitroSso(account);
                                    await Data.Queries.Account.updateLastLogin(account, Context.UserEndPoint.Address.ToString().Split(":")[0]);

                                    Data.Lists.accounts.Add(account);
                                    client.account = account;

                                    sendPacket(new Packets.Outgoing.Data("loginResponse", account));
                                }
                            }
                            else
                            {
                                if (Crypter.CheckPassword((string)packet.password, account.password))
                                {
                                    int banUsername = await Data.Queries.Account.checkIfUsernameOrIpIsBanned(account.username);
                                    if (banUsername != 0)
                                    {
                                        dynamic banInfo = new System.Dynamic.ExpandoObject();
                                        banInfo.data = "banned";
                                        banInfo.expire = banUsername;

                                        sendPacket(new Packets.Outgoing.Data("loginResponse", banInfo));
                                    }

                                    int banIp = await Data.Queries.Account.checkIfUsernameOrIpIsBanned(Context.UserEndPoint.Address.ToString().Split(":")[0]);
                                    if (banIp != 0)
                                    {
                                        dynamic banInfo = new System.Dynamic.ExpandoObject();
                                        banInfo.data = "banned";
                                        banInfo.expire = banIp;

                                        sendPacket(new Packets.Outgoing.Data("loginResponse", banInfo));
                                    }

                                    account.lastOnline = Utils.Date.GetTimestampFromNow();
                                    account.sso_cms = Utils.Random.GenerateRandomString();
                                    account.sso_nitro = Utils.Random.GenerateRandomString();

                                    
                                    await Data.Queries.Account.updateNitroSso(account);
                                    await Data.Queries.Account.updateLastLogin(account, Context.UserEndPoint.Address.ToString().Split(":")[0]);

                                    client.account = account;

                                    sendPacket(new Packets.Outgoing.Data("loginResponse", account));
                                }
                                else sendPacket(new Packets.Outgoing.Data("loginResponse", "invalid credentials"));
                            }
                        }

                        if (packet.type == "register")
                        {
                            if (new EmailAddressAttribute().IsValid((string)packet.email))
                            {
                                if (((string)packet.password).Length > 5 && ((string)packet.password).Length < 20)
                                {
                                    if (((string)packet.username).All(char.IsLetterOrDigit) && !((string)packet.username).Contains(" "))
                                    {
                                        if (!await Data.Queries.Account.checkIfUsernameExists((string)packet.username))
                                        {
                                            int banIp = await Data.Queries.Account.checkIfUsernameOrIpIsBanned(Context.UserEndPoint.Address.ToString().Split(":")[0]);
                                            if (banIp != 0)
                                            {
                                                dynamic banInfo = new System.Dynamic.ExpandoObject();
                                                banInfo.data = "banned";
                                                banInfo.expire = banIp;

                                                sendPacket(new Packets.Outgoing.Data("loginResponse", banInfo));
                                                return;
                                            }

                                            await Data.Queries.Account.createAccount((string)packet.username, (string)packet.email, (string)packet.password, (string)packet.figure);
                                            Data.Classes.Account account = await Data.Queries.Account.getAccount((string)packet.username);

                                            Data.Lists.accounts.Add(account);
                                            client.account = account;

                                            Data.Lists.topLastAccounts.Add(new Data.Classes.TopUser()
                                            {
                                                id = account.id,
                                                username = account.username,
                                                motto = account.motto,
                                                figure = account.figure,
                                                quantity = account.lastOnline
                                            });

                                            account.lastOnline = Utils.Date.GetTimestampFromNow();
                                            account.sso_cms = Utils.Random.GenerateRandomString();

                                            await Data.Queries.Account.updateLastLogin(account, Context.UserEndPoint.Address.ToString().Split(":")[0]);

                                            sendPacket(new Packets.Outgoing.Data("registerResponse", account));
                                        }
                                        else sendPacket(new Packets.Outgoing.Data("registerResponse", "username taken"));
                                    }
                                    else sendPacket(new Packets.Outgoing.Data("registerResponse", "invalid username"));
                                }
                                else sendPacket(new Packets.Outgoing.Data("registerResponse", "invalid password"));
                            }
                            else sendPacket(new Packets.Outgoing.Data("registerResponse", "invalid email"));
                        }

                        if (client.account != null)
                        {
                            if (packet.type == "updatePassword")
                            {
                                if (Crypter.CheckPassword((string)packet.actual_password, client.account.password))
                                {
                                    if (((string)packet.new_password).Length > 5 && ((string)packet.new_password).Length < 20)
                                    {
                                        client.account.password = CryptSharp.Crypter.Blowfish.Crypt((string)packet.new_password);

                                        Data.Classes.Account account = Data.Lists.accounts.Find(x => x.id == client.account.id);
                                        if (account != null) account.password = client.account.password;

                                        await Data.Queries.Account.updatePassword(client.account);
                                        sendPacket(new Packets.Outgoing.Data("updatePasswordResponse", "ok"));
                                    }
                                    else sendPacket(new Packets.Outgoing.Data("updatePasswordResponse", "invalid password"));
                                }
                                else sendPacket(new Packets.Outgoing.Data("updatePasswordResponse", "wrong actual password"));
                            }

                            if (packet.type == "updateEmail")
                            {
                                if (Crypter.CheckPassword((string)packet.actual_email, client.account.email))
                                {
                                    if (new EmailAddressAttribute().IsValid((string)packet.new_email))
                                    {
                                        client.account.email = (string)packet.actual_email;

                                        Data.Classes.Account account = Data.Lists.accounts.Find(x => x.id == client.account.id);
                                        if (account != null) account.email = client.account.email;

                                        await Data.Queries.Account.updateEmail(client.account);
                                        sendPacket(new Packets.Outgoing.Data("updateEmailResponse", "ok"));
                                    }
                                    else sendPacket(new Packets.Outgoing.Data("updateEmailResponse", "invalid email"));
                                }
                                else sendPacket(new Packets.Outgoing.Data("updateEmailResponse", "wrong actual email"));
                            }

                            if (packet.type == "getTweets")
                            {
                                sendPacket(new Packets.Outgoing.Data("tweetsResponse", Data.Lists.tweets));
                            }

                            if (packet.type == "deleteTweet")
                            {
                                Data.Classes.Tweet tweet = Data.Lists.tweets.Find(x => x.id == (int)packet.id);
                                if (tweet != null)
                                {
                                    await Data.Queries.Tweets.deleteTweet(tweet.id);
                                    Data.Lists.tweets.Remove(tweet);
                                    broadcastPacket(new Packets.Outgoing.Data("tweetsResponse", Data.Lists.tweets));
                                }
                                else sendPacket(new Packets.Outgoing.Data("deleteTweetResponse", "error"));
                            }

                            if (packet.type == "createTweet")
                            {
                                if (((string)packet.tweet).Length > 3 && ((string)packet.tweet).Length < 250)
                                {
                                    int tweetId = await Data.Queries.Tweets.createTweet(client.account.id, (string)packet.tweet);
                                    Data.Lists.tweets.Add(new Data.Classes.Tweet()
                                    {
                                        id = tweetId,
                                        user = Utils.General.getFriendlyAccountByAccount(client.account),
                                        tweet = (string)packet.tweet,
                                        date = Utils.Date.GetTimestampFromNow()
                                    });
                                    broadcastPacket(new Packets.Outgoing.Data("tweetsResponse", Data.Lists.tweets));
                                }
                                else sendPacket(new Packets.Outgoing.Data("createTweetResponse", "length"));
                            }
                        }
                    }
                }
                else sendPacket(new Packets.Outgoing.Data("unknown", "unknown client"));

            }
            catch (Exception ex) { Console.WriteLine(ex); }
        }

        protected override void OnError(WebSocketSharp.NetCore.ErrorEventArgs e)
        {
            Data.Classes.Client client = Data.Lists.clients.Find(x => x.webSocket == Context.WebSocket);
            if (client != null) Data.Lists.clients.Remove(client);
        }

        public void broadcastPacket(dynamic packet)
        {
            foreach (Data.Classes.Client client in Data.Lists.clients)
            {
                if (client.webSocket != null && client.webSocket.IsAlive)
                {
                    client.webSocket.Send(JsonConvert.SerializeObject(packet));
                }
            }
            try { Send(JsonConvert.SerializeObject(packet)); }
            catch { }
        }

        public void sendPacket(dynamic packet)
        {
            try { Send(JsonConvert.SerializeObject(packet)); }
            catch { }
        }

    }
}

