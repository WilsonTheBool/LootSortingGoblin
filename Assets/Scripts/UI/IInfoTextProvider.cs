using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.UI
{
    public interface IInfoTextProvider
    {
        public void SetInfoText(InfoTextObject info, InfoTextObject subInfo);

        public void SetInfoTextWithIcon(InfoTextObject info, InfoTextObject subInfo);

        public virtual bool TryGetRundownString_Damage(out InfoTagString str)
        {
            str = null;
            return false; 
        }

        public virtual bool TryGetRundownString_Armor(out InfoTagString str)
        {
            str = null;
            return false;
        }
    }
}
