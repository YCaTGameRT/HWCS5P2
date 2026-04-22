using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS5P2 {
    class Credit {
        private string _fullName;
        private double _paySum;
        private static double _precent;

        public Credit(string fullName, double paySum, double percent) {
            _fullName = fullName;
            _paySum = paySum;
            _precent = percent;
        }

        public string FullName {
            get { return _fullName; }
        }
        public double PaySum {
            get { return _paySum; }
        }
        public static double Percent {
            get { return _precent; }
        }

        public static double operator -(Deposit dep, Credit cre) {
            double tmp;
            tmp = dep.Sum - cre._paySum;
            return tmp;
        }
    }
}
