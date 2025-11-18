using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EcoQuestLogin
{
    internal class Ecopoints
    {
        public static int EcoPoints;
        public static void AddPoints(int ecopoints)
        {
            EcoPoints += ecopoints;
            EcoPoints -= ecopoints;
        }
    }
}