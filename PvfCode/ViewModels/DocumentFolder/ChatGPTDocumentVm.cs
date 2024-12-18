using DevExpress.Mvvm.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Whetstone.ChatGPT;
using Whetstone.ChatGPT.Models;

namespace PvfCode.ViewModels.DocumentFolder
{
    public class ChatGPTDocumentVm : DocumentBase
    {
        private string apikey = "";
        private IChatGPTClient client;

        public string Keyword
        {
            get { return GetProperty(() => Keyword); }
            set { SetProperty(() => Keyword, value); }
        }

        public ChatGPTDocumentVm(string documentPath = "chatGPT") : base(documentPath)
        {
            client = new ChatGPTClient(apikey);
            this.DocumentType = Enums.PvfFileDocumentType.chatGPT;
            this.Icon = Res.Instance.ChatGPTICON;
        }

        [Command]
        public async void OnSend()
        {
            //var gptRequest = new ChatGPTCompletionRequest
            //{
            //    Model = ChatGPT35Models.Davinci003,
            //    Prompt = "How is the weather?"
            //};
            var gptRequest = new ChatGPTChatCompletionRequest
            {
                Model = ChatGPT35Models.Turbo,
                Messages = new List<ChatGPTChatCompletionMessage>()
        {
            new ChatGPTChatCompletionMessage()
            {
                Role = MessageRole.Assistant,
                Content =Keyword
            },
        },
                Temperature = 0.9f,
                MaxTokens = 100
            };

            var response = await client.CreateChatCompletionAsync(gptRequest);

            AppCore.Logger.Success(response.GetCompletionText());
        }

        public override void Dispose()
        {
            //throw new NotImplementedException();
        }
    }
}