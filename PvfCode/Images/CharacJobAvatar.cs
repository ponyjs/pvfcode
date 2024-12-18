using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PvfCode.Images
{
    /// <summary>
    /// 职业图标 未转职
    /// </summary>
    public class CharacJobAvatar
    {
        private BitmapSource _Swordman;

        /// <summary>
        /// 鬼剑士
        /// </summary>
        public BitmapSource Swordman
        {
            get
            {
                if (_Swordman == null)
                {
                    _Swordman = GetBitmapSource(0);
                    _Swordman.Freeze();
                }
                return _Swordman;
            }
        }

        private BitmapSource _SwordmanGray;

        public BitmapSource SwordmanGray
        {
            get
            {
                if (_SwordmanGray == null)
                {
                    _SwordmanGray = ToGray(Swordman);
                    _SwordmanGray.Freeze();
                }
                return _SwordmanGray;
            }
        }

        private BitmapSource _Fighter;

        /// <summary>
        /// 格斗家
        /// </summary>
        public BitmapSource Fighter
        {
            get
            {
                if (_Fighter == null)
                {
                    _Fighter = GetBitmapSource(1);
                    _Fighter.Freeze();
                }
                return _Fighter;
            }
        }

        private BitmapSource _FighterGray;

        /// <summary>
        /// 格斗家
        /// </summary>
        public BitmapSource FighterGray
        {
            get
            {
                if (_FighterGray == null)
                {
                    _FighterGray = ToGray(Fighter);
                    _FighterGray.Freeze();
                }
                return _FighterGray;
            }
        }

        private BitmapSource _Gunner;

        /// <summary>
        /// 神枪手
        /// </summary>
        public BitmapSource Gunner
        {
            get
            {
                if (_Gunner == null)
                {
                    _Gunner = GetBitmapSource(2);
                    _Gunner.Freeze();
                }
                return _Gunner;
            }
        }

        private BitmapSource _GunnerGray;

        /// <summary>
        /// 神枪手
        /// </summary>
        public BitmapSource GunnerGray
        {
            get
            {
                if (_GunnerGray == null)
                {
                    _GunnerGray = ToGray(Gunner);
                    _GunnerGray.Freeze();
                }
                return _GunnerGray;
            }
        }

        private BitmapSource _Mage;

        /// <summary>
        /// 魔法师
        /// </summary>
        public BitmapSource Mage
        {
            get
            {
                if (_Mage == null)
                {
                    _Mage = GetBitmapSource(3);
                    _Mage.Freeze();
                }
                return _Mage;
            }
        }

        private BitmapSource _MageGray;

        /// <summary>
        /// 魔法师
        /// </summary>
        public BitmapSource MageGray
        {
            get
            {
                if (_MageGray == null)
                {
                    _MageGray = ToGray(Mage);
                    _MageGray.Freeze();
                }
                return _MageGray;
            }
        }

        private BitmapSource _Priest;

        /// <summary>
        /// 圣职者
        /// </summary>
        public BitmapSource Priest
        {
            get
            {
                if (_Priest == null)
                {
                    _Priest = GetBitmapSource(4);
                    _Priest.Freeze();
                }
                return _Priest;
            }
        }

        private BitmapSource _PriestGray;

        /// <summary>
        /// 圣职者
        /// </summary>
        public BitmapSource PriestGray
        {
            get
            {
                if (_PriestGray == null)
                {
                    _PriestGray = ToGray(Priest);
                    _PriestGray.Freeze();
                }
                return _PriestGray;
            }
        }

        private BitmapSource _AtGunner;

        /// <summary>
        /// 女神枪手
        /// </summary>
        public BitmapSource AtGunner
        {
            get
            {
                if (_AtGunner == null)
                {
                    _AtGunner = GetBitmapSource(5);
                    _AtGunner.Freeze();
                }
                return _AtGunner;
            }
        }

        private BitmapSource _AtGunnerGray;

        /// <summary>
        /// 女神枪手
        /// </summary>
        public BitmapSource AtGunnerGray
        {
            get
            {
                if (_AtGunnerGray == null)
                {
                    _AtGunnerGray = ToGray(AtGunner);
                    _AtGunnerGray.Freeze();
                }
                return _AtGunnerGray;
            }
        }

        private BitmapSource _Thief;

        /// <summary>
        /// 暗夜使者
        /// </summary>
        public BitmapSource Thief
        {
            get
            {
                if (_Thief == null)
                {
                    _Thief = GetBitmapSource(6);
                    _Thief.Freeze();
                }
                return _Thief;
            }
        }

        private BitmapSource _ThiefGray;

        /// <summary>
        /// 暗夜使者
        /// </summary>
        public BitmapSource ThiefGray
        {
            get
            {
                if (_ThiefGray == null)
                {
                    _ThiefGray = ToGray(Thief);
                    _ThiefGray.Freeze();
                }
                return _ThiefGray;
            }
        }

        private BitmapSource _AtFighter;

        /// <summary>
        /// 男格斗家
        /// </summary>
        public BitmapSource AtFighter
        {
            get
            {
                if (_AtFighter == null)
                {
                    _AtFighter = GetBitmapSource(7);
                    _AtFighter.Freeze();
                }
                return _AtFighter;
            }
        }

        private BitmapSource _AtFighterGray;

        /// <summary>
        /// 男格斗家
        /// </summary>
        public BitmapSource AtFighterGray
        {
            get
            {
                if (_AtFighterGray == null)
                {
                    _AtFighterGray = ToGray(AtFighter);
                    _AtFighterGray.Freeze();
                }
                return _AtFighterGray;
            }
        }

        private BitmapSource _AtMage;

        /// <summary>
        /// 男魔法师
        /// </summary>
        public BitmapSource AtMage
        {
            get
            {
                if (_AtMage == null)
                {
                    _AtMage = GetBitmapSource(8);
                    _AtMage.Freeze();
                }
                return _AtMage;
            }
        }

        private BitmapSource _AtMageGray;

        /// <summary>
        /// 男魔法师
        /// </summary>
        public BitmapSource AtMageGray
        {
            get
            {
                if (_AtMageGray == null)
                {
                    _AtMageGray = ToGray(AtMage);
                    _AtMageGray.Freeze();
                }
                return _AtMageGray;
            }
        }

        private BitmapSource _DemonicSwordman;

        /// <summary>
        /// 暗黑武士
        /// </summary>
        public BitmapSource DemonicSwordman
        {
            get
            {
                if (_DemonicSwordman == null)
                {
                    _DemonicSwordman = GetBitmapSource(9);
                    _DemonicSwordman.Freeze();
                }
                return _DemonicSwordman;
            }
        }

        private BitmapSource _DemonicSwordmanGray;

        /// <summary>
        /// 暗黑武士
        /// </summary>
        public BitmapSource DemonicSwordmanGray
        {
            get
            {
                if (_DemonicSwordmanGray == null)
                {
                    _DemonicSwordmanGray = ToGray(DemonicSwordman);
                    _DemonicSwordmanGray.Freeze();
                }
                return _DemonicSwordmanGray;
            }
        }

        private BitmapSource _CreatorMage;

        /// <summary>
        /// 缔造者
        /// </summary>
        public BitmapSource CreatorMage
        {
            get
            {
                if (_CreatorMage == null)
                {
                    _CreatorMage = GetBitmapSource(10);
                    _CreatorMage.Freeze();
                }
                return _CreatorMage;
            }
        }

        private BitmapSource _CreatorMageGray;

        /// <summary>
        /// 缔造者
        /// </summary>
        public BitmapSource CreatorMageGray
        {
            get
            {
                if (_CreatorMageGray == null)
                {
                    _CreatorMageGray = ToGray(CreatorMage);
                    _CreatorMageGray.Freeze();
                }
                return _CreatorMageGray;
            }
        }

        private BitmapSource _AtSwordman;

        /// <summary>
        /// 女鬼剑
        /// </summary>
        public BitmapSource AtSwordman
        {
            get
            {
                if (_AtSwordman == null)
                {
                    _AtSwordman = GetBitmapSource(11);
                    _AtSwordman.Freeze();
                }
                return _AtSwordman;
            }
        }

        private BitmapSource _AtSwordmanGray;

        /// <summary>
        /// 女鬼剑
        /// </summary>
        public BitmapSource AtSwordmanGray
        {
            get
            {
                if (_AtSwordmanGray == null)
                {
                    _AtSwordmanGray = ToGray(AtSwordman);
                    _AtSwordmanGray.Freeze();
                }
                return _AtSwordmanGray;
            }
        }

        private BitmapSource _Knight;

        /// <summary>
        /// 守护者
        /// </summary>
        public BitmapSource Knight
        {
            get
            {
                if (_Knight == null)
                {
                    _Knight = GetBitmapSource(12);
                    _Knight.Freeze();
                }
                return _Knight;
            }
        }

        private BitmapSource _KnightGray;

        /// <summary>
        /// 守护者
        /// </summary>
        public BitmapSource KnightGray
        {
            get
            {
                if (_KnightGray == null)
                {
                    _KnightGray = ToGray(Knight);
                    _KnightGray.Freeze();
                }
                return _KnightGray;
            }
        }

        private BitmapSource _DemonicLancer;

        /// <summary>
        /// 魔枪士
        /// </summary>
        public BitmapSource DemonicLancer
        {
            get
            {
                if (_DemonicLancer == null)
                {
                    _DemonicLancer = GetBitmapSource(13);
                    _DemonicLancer.Freeze();
                }
                return _DemonicLancer;
            }
        }

        private BitmapSource _DemonicLancerGray;

        /// <summary>
        /// 魔枪士
        /// </summary>
        public BitmapSource DemonicLancerGray
        {
            get
            {
                if (_DemonicLancerGray == null)
                {
                    _DemonicLancerGray = ToGray(DemonicLancer);
                    _DemonicLancerGray.Freeze();
                }
                return _DemonicLancerGray;
            }
        }

        private BitmapSource _AtPriest;

        /// <summary>
        /// 女圣职者
        /// </summary>
        public BitmapSource AtPriest
        {
            get
            {
                if (_AtPriest == null)
                {
                    _AtPriest = GetBitmapSource(14);
                    _AtPriest.Freeze();
                }
                return _AtPriest;
            }
        }

        private BitmapSource _AtPriestGray;

        /// <summary>
        /// 女圣职者
        /// </summary>
        public BitmapSource AtPriestGray
        {
            get
            {
                if (_AtPriestGray == null)
                {
                    _AtPriestGray = ToGray(AtPriest);
                    _AtPriestGray.Freeze();
                }
                return _AtPriestGray;
            }
        }

        private BitmapSource _GunBlader;

        /// <summary>
        /// 枪剑士
        /// </summary>
        public BitmapSource GunBlader
        {
            get
            {
                if (_GunBlader == null)
                {
                    _GunBlader = GetBitmapSource(15);
                    _GunBlader.Freeze();
                }
                return _GunBlader;
            }
        }

        private BitmapSource _GunBladerGray;

        /// <summary>
        /// 枪剑士
        /// </summary>
        public BitmapSource GunBladerGray
        {
            get
            {
                if (_GunBladerGray == null)
                {
                    _GunBladerGray = ToGray(GunBlader);
                    _GunBladerGray.Freeze();
                }
                return _GunBladerGray;
            }
        }

        private BitmapSource GetBitmapSource(int job)
        {
            Uri uri = new Uri($"pack://application:,,,/pvfUtility;component/Images/Pngs/DnfCharacDefaultIcon/{job}.png", UriKind.RelativeOrAbsolute);
            return new BitmapImage(uri);
        }

        private BitmapSource ToGray(BitmapSource source)
        {
            var grayBitmapSource = new FormatConvertedBitmap();
            grayBitmapSource.BeginInit();
            grayBitmapSource.Source = source;
            grayBitmapSource.DestinationFormat = PixelFormats.Gray32Float;
            grayBitmapSource.EndInit();
            return grayBitmapSource;
        }
    }
}