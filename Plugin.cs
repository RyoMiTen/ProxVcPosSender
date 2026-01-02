using System;
using Terraria;
using TerrariaApi.Server;
using TShockAPI;

namespace TShockPluginTemplate
{
    [ApiVersion(2, 1)]
    public class Plugin : TerrariaPlugin
    {
        public override string Name => "TShock Plugin Template";
        public override string Author => "your-name";
        public override Version Version => new Version(0, 1, 0);
        public override string Description => "Base template for TShock plugins";

        public Plugin(Main game) : base(game)
        {
        }

        public override void Initialize()
        {
            // ここでHook登録
            ServerApi.Hooks.GameUpdate.Register(this, OnGameUpdate);

            TShock.Log.ConsoleInfo("[Template] Plugin loaded");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // Hook解除（重要）
                ServerApi.Hooks.GameUpdate.Deregister(this, OnGameUpdate);
            }
            base.Dispose(disposing);
        }

        private void OnGameUpdate(EventArgs args)
        {
            // 毎フレーム呼ばれる
            // → ここで間引き処理をする
        }
    }
}
