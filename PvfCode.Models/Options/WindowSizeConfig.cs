using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PvfCode.Models.Options
{
    public class WindowSizeConfigOptions
    {
        private Dictionary<string, WindowSizeConfig> _Windows;

        public Dictionary<string, WindowSizeConfig> Windows
        {
            get
            {
                if (_Windows == null)
                {
                    _Windows = new();
                }
                return _Windows;
            }
            set { _Windows = value; }
        }

        public void Save(string title, double height, double width, System.Windows.WindowState windowState)
        {
            if (this.Windows.ContainsKey(title))
            {
                var config = Windows[title];
                config.Height = height;
                config.Widht = width;
                config.WindowState = windowState;
            }
            else
            {
                var config = new WindowSizeConfig();
                config.Height = height;
                config.Widht = width;
                config.WindowState = windowState;
                this.Windows.Add(title, config);
            }
        }

        public void InitWindow(Window window)
        {
            if (window == null || string.IsNullOrEmpty(window.Title))
            {
                return;
            }
            if (this.Windows.TryGetValue(window.Title, out var config))
            {
                window.Width = config.Widht;
                window.Height = config.Height;
                if (config.WindowState == WindowState.Maximized)
                {
                    window.WindowState = config.WindowState;
                }
            }
        }
    }

    public class WindowSizeConfig
    {
        public double Height { get; set; }
        public double Widht { get; set; }

        public System.Windows.WindowState WindowState { get; set; }
    }
}