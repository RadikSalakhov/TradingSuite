using Microsoft.JSInterop;
using TradingCoins.Client.Abstraction;

namespace TradingCoins.Client.Services
{
    public class ClipboardService : IClipboardService
    {
        private readonly IJSRuntime _js;

        public ClipboardService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task<string> Read()
        {
            return await _js.InvokeAsync<string>("navigator.clipboard.readText");
        }

        public async Task Write(string value)
        {
            await _js.InvokeVoidAsync("navigator.clipboard.writeText", value);
        }
    }
}