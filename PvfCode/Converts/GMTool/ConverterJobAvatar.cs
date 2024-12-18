using DevExpress.Xpf.Editors.Helpers;
using GMTool.Dot;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace PvfCode.Converts.GMTool
{
    public class ConverterJobAvatar : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            ImageSource source = null;
            if (value is CharacInfoDto dto)
            {
                switch (dto.job)
                {
                    case 0:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.Swordman : Res.Instance.CharacJobAvatar.SwordmanGray;
                        break;

                    case 1:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.Fighter : Res.Instance.CharacJobAvatar.FighterGray;
                        break;

                    case 2:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.Gunner : Res.Instance.CharacJobAvatar.GunnerGray;
                        break;

                    case 3:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.Mage : Res.Instance.CharacJobAvatar.MageGray;
                        break;

                    case 4:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.Priest : Res.Instance.CharacJobAvatar.PriestGray;
                        break;

                    case 5:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.AtGunner : Res.Instance.CharacJobAvatar.AtGunnerGray;
                        break;

                    case 6:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.Thief : Res.Instance.CharacJobAvatar.ThiefGray;
                        break;

                    case 7:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.AtFighter : Res.Instance.CharacJobAvatar.AtFighterGray;
                        break;

                    case 8:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.AtMage : Res.Instance.CharacJobAvatar.AtMageGray;
                        break;

                    case 9:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.DemonicSwordman : Res.Instance.CharacJobAvatar.DemonicSwordmanGray;
                        break;

                    case 10:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.CreatorMage : Res.Instance.CharacJobAvatar.CreatorMageGray;
                        break;

                    case 11:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.AtSwordman : Res.Instance.CharacJobAvatar.AtSwordmanGray;
                        break;

                    case 12:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.Knight : Res.Instance.CharacJobAvatar.KnightGray;
                        break;

                    case 13:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.DemonicLancer : Res.Instance.CharacJobAvatar.DemonicLancerGray;
                        break;

                    case 14:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.AtPriest : Res.Instance.CharacJobAvatar.AtPriestGray;
                        break;

                    case 15:
                        source = dto.CharacOnLine ? Res.Instance.CharacJobAvatar.GunBlader : Res.Instance.CharacJobAvatar.GunBladerGray;
                        break;
                }
            }
            return source;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}