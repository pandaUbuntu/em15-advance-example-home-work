using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19.Common
{
    public enum ChangingValueModifier
    {
        INCREASE = 1,
        DECREASE = -1
    }

    public class ChangingValue
    {
        private int minValue = 0;
        private int maxValue = 0;

        private int currentValue = 0;

        public ChangingValue(int min, int max) {
            this.minValue = min;
            this.maxValue = this.currentValue = max;
        }

        public ChangingValue(int max)
        {
            this.minValue = 0;
            this.maxValue = this.currentValue = max;
        }

        public void Init(int max)
        {
            this.maxValue = this.currentValue = max;
        }

        private int ChangeValue(int value, ChangingValueModifier modifier)
        {
            value = value * (int)modifier;

            if (this.currentValue + value > this.maxValue)
                this.currentValue = this.maxValue;
            else
                this.currentValue += value;

            return this.currentValue;
        }

        public int IncreaseValue(int value) {
            return this.ChangeValue(value, ChangingValueModifier.INCREASE);
        }

        public int DecreaseValue(int value) { 
            return this.ChangeValue(value, ChangingValueModifier.DECREASE);
        }

        public int GetMinValue() => minValue;
        public int GetMaxValue() => maxValue;
        public int GetCurrentValue() => currentValue;
    }
}
