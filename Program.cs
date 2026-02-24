using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WebSocketSharp.NetCore.Server;

namespace RetroDevsAPI{
    public class Program{
        public static async Task Main(string[] args){
            Utils.Print.InfoPrint("init", "RetrosDevAPI started | Developed by Compass");
            await Data.Queries.Tops.lastRegisters();
            await Data.Queries.Tops.credits();
            await Data.Queries.Tops.duckets();
            await Data.Queries.Tops.diamonds();
            await Data.Queries.Tops.photos();
            await Data.Queries.Article.getAll();
            await Data.Queries.Tweets.getAll();
            await Data.Queries.Ranks.getAll();

            startReloadTops();
            StartWebsocketServer();

            
            CreateHostBuilder(args).Build().Run();

            Console.ReadLine();
        }

        public static void StartWebsocketServer(){
            Thread t = new Thread(() => {
                Utils.Print.InfoPrint("WebsocketInit", "Starting websocket server...");
                
                // WebSocket SENZA SSL (ws://) per test locale
                WebSocketServer wssv = new WebSocketServer(2053);
                wssv.AuthenticationSchemes = WebSocketSharp.NetCore.Net.AuthenticationSchemes.Anonymous;

                wssv.AddWebSocketService<Network.Services.Website.Website>("/website");
                wssv.Start();
                Utils.Print.SuccessPrint("WebsocketInit", "Websocket server started successfully! Port: " + 2053);
            });
            t.Start();
        }

        public static void startReloadTops(){
            Thread t = new Thread(async () => {
                while(true){
                    await Task.Delay(300000);
                    Utils.Print.InfoPrint("reloadTops",  "Reloading tops info...");

                    await Data.Queries.Tops.lastRegisters();
                    await Data.Queries.Tops.credits();
                    await Data.Queries.Tops.duckets();
                    await Data.Queries.Tops.diamonds();
                    await Data.Queries.Tops.photos();
                    await Data.Queries.Article.getAll();
                    await Data.Queries.Ranks.getAll();
                }
            });
            t.Start();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args).ConfigureWebHostDefaults(webBuilder => {
                webBuilder.UseStartup<Startup>();
                webBuilder.UseUrls("http://0.0.0.0:6500");
            }
        );
    }
}