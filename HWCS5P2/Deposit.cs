using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS5P2 {
    class Deposit {
        private string _fullName;
        private double _sum;
        private static double _precent;

        public Deposit(string fullName, double sum, double percent) {
            _fullName = fullName;
            _sum = sum;
            _precent = percent;
        }

        public string FullName {
            get { return _fullName; }
        }
        public double Sum {
            get { return _sum; }
        }
        public double Percent {
            get { return _precent; }
        }

        public static Deposit operator ++(Deposit dep) {
            Deposit depTMP = dep;
            depTMP._sum = dep._sum * (_precent / 100 + 1);
            return depTMP;
        }
    }
}
