namespace TradingCoins.Shared.Settings
{
    public class ServerSettings
    {
        private ControlSettings? _control;

        private GeneralSettings? _general;

        private TradingSettings? _trading;

        private GridTradingSettings? _gridTrading;

        private AutoSellSettings? _autoSell;

        private AutoBuySettings? _autoBuy;

        private TelegramSettings? _telegramSettings;

        private LimitSettings? _limitSettings;

        private ThresholdSettings? _thresholdSettings;

        private ToolsSettings? _tools;

        private FavoritesSettings? _favoritesSettings;

        public ControlSettings Control
        {
            get
            {
                if (_control == null)
                    _control = new ControlSettings();
                return _control;
            }
            set
            {
                _control = value ?? new ControlSettings();
            }
        }

        public GeneralSettings General
        {
            get
            {
                if (_general == null)
                    _general = new GeneralSettings();
                return _general;
            }
            set
            {
                _general = value ?? new GeneralSettings();
            }
        }

        public TradingSettings Trading
        {
            get
            {
                if (_trading == null)
                    _trading = new TradingSettings();
                return _trading;
            }
            set
            {
                _trading = value ?? new TradingSettings();
            }
        }

        public GridTradingSettings GridTrading
        {
            get
            {
                if (_gridTrading == null)
                    _gridTrading = new GridTradingSettings();
                return _gridTrading;
            }
            set
            {
                _gridTrading = value ?? new GridTradingSettings();
            }
        }

        public AutoSellSettings AutoSell
        {
            get
            {
                if (_autoSell == null)
                    _autoSell = new AutoSellSettings();
                return _autoSell;
            }
            set
            {
                _autoSell = value ?? new AutoSellSettings();
            }
        }

        public AutoBuySettings AutoBuy
        {
            get
            {
                if (_autoBuy == null)
                    _autoBuy = new AutoBuySettings();
                return _autoBuy;
            }
            set
            {
                _autoBuy = value ?? new AutoBuySettings();
            }
        }

        public TelegramSettings Telegram
        {
            get
            {
                if (_telegramSettings == null)
                    _telegramSettings = new TelegramSettings();
                return _telegramSettings;
            }
            set
            {
                _telegramSettings = value ?? new TelegramSettings();
            }
        }

        public LimitSettings Limit
        {
            get
            {
                if (_limitSettings == null)
                    _limitSettings = new LimitSettings();
                return _limitSettings;
            }
            set
            {
                _limitSettings = value ?? new LimitSettings();
            }
        }

        public ThresholdSettings Threshold
        {
            get
            {
                if (_thresholdSettings == null)
                    _thresholdSettings = new ThresholdSettings();
                return _thresholdSettings;
            }
            set
            {
                _thresholdSettings = value ?? new ThresholdSettings();
            }
        }

        public ToolsSettings Tools
        {
            get
            {
                if (_tools == null)
                    _tools = new ToolsSettings();
                return _tools;
            }
            set
            {
                _tools = value ?? new ToolsSettings();
            }
        }

        public FavoritesSettings Favorites
        {
            get
            {
                if (_favoritesSettings == null)
                    _favoritesSettings = new FavoritesSettings();
                return _favoritesSettings;
            }
            set
            {
                _favoritesSettings = value ?? new FavoritesSettings();
            }
        }

        public ServerSettings GetCopy()
        {
            var inst = new ServerSettings();

            inst.Control = Control.GetCopy();
            inst.General = General.GetCopy();
            inst.Trading = Trading.GetCopy();
            inst.GridTrading = GridTrading.GetCopy();
            inst.AutoSell = AutoSell.GetCopy();
            inst.AutoBuy = AutoBuy.GetCopy();
            inst.Telegram = Telegram.GetCopy();
            inst.Limit = Limit.GetCopy();
            inst.Threshold = Threshold.GetCopy();
            inst.Tools = Tools.GetCopy();
            inst.Favorites = Favorites.GetCopy();

            return inst;
        }
    }
}