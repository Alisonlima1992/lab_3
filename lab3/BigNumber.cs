using System;
using System.Text;

namespace EnemyEditor
{
    public class BigNumber : IComparable<BigNumber>
    {
        private const int Base = 1000;
        private const int BlockDigits = 3;
        private const int DoublePrecision = 1000;

        private readonly int[] number;

        public BigNumber() : this(0) { }

        public BigNumber(long value)
        {
            if (value < 0)
                throw new ArgumentException("BigNumber не может быть отрицательным.");

            if (value == 0)
            {
                number = new[] { 0 };
                return;
            }

            var blocks = new System.Collections.Generic.List<int>();
            while (value > 0)
            {
                blocks.Add((int)(value % Base));
                value /= Base;
            }
            number = blocks.ToArray();
        }

        public BigNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Строка с числом пустая.");

            value = value.Trim();
            foreach (char c in value)
            {
                if (!char.IsDigit(c))
                    throw new ArgumentException($"Строка \"{value}\" не является целым неотрицательным числом.");
            }

            value = value.TrimStart('0');
            if (value.Length == 0)
            {
                number = new[] { 0 };
                return;
            }

            int blocksCount = (value.Length + BlockDigits - 1) / BlockDigits;
            number = new int[blocksCount];
            int end = value.Length;
            for (int i = 0; i < blocksCount; i++)
            {
                int start = Math.Max(0, end - BlockDigits);
                number[i] = int.Parse(value.Substring(start, end - start));
                end = start;
            }
        }

        private BigNumber(int[] blocks)
        {
            int last = blocks.Length - 1;
            while (last > 0 && blocks[last] == 0)
                last--;

            number = new int[last + 1];
            Array.Copy(blocks, number, last + 1);
        }

        public bool IsZero => number.Length == 1 && number[0] == 0;

        public BigNumber Add(BigNumber other)
        {
            int max = Math.Max(number.Length, other.number.Length);
            int[] result = new int[max + 1];
            int carry = 0;

            for (int i = 0; i < max; i++)
            {
                int sum = BlockAt(i) + other.BlockAt(i) + carry;
                result[i] = sum % Base;
                carry = sum / Base;
            }
            result[max] = carry;

            return new BigNumber(result);
        }

        public BigNumber Subtract(BigNumber other)
        {
            if (CompareTo(other) < 0)
                throw new InvalidOperationException("Результат вычитания отрицателен.");

            int[] result = new int[number.Length];
            int borrow = 0;

            for (int i = 0; i < number.Length; i++)
            {
                int diff = number[i] - borrow - other.BlockAt(i);
                if (diff < 0)
                {
                    diff += Base;
                    borrow = 1;
                }
                else
                {
                    borrow = 0;
                }
                result[i] = diff;
            }

            return new BigNumber(result);
        }

        public BigNumber Multiply(BigNumber other)
        {
            int[] result = new int[number.Length + other.number.Length];

            for (int i = 0; i < number.Length; i++)
            {
                int carry = 0;
                for (int j = 0; j < other.number.Length; j++)
                {
                    int cur = result[i + j] + number[i] * other.number[j] + carry;
                    result[i + j] = cur % Base;
                    carry = cur / Base;
                }
                result[i + other.number.Length] += carry;
            }

            return new BigNumber(result);
        }

        public BigNumber Multiply(double factor)
        {
            if (factor < 0 || double.IsNaN(factor) || double.IsInfinity(factor))
                throw new ArgumentException("Коэффициент должен быть неотрицательным числом.");

            var scaled = new BigNumber((long)Math.Round(factor * DoublePrecision));
            return Multiply(scaled).Divide(new BigNumber(DoublePrecision));
        }

        public BigNumber Divide(BigNumber other)
        {
            if (other.IsZero)
                throw new DivideByZeroException("Деление на ноль.");

            if (CompareTo(other) < 0)
                return new BigNumber();

            int[] result = new int[number.Length];
            BigNumber remainder = new BigNumber();

            for (int i = number.Length - 1; i >= 0; i--)
            {
                remainder = remainder.ShiftAndAdd(number[i]);

                int low = 0, high = Base - 1;
                while (low < high)
                {
                    int mid = (low + high + 1) / 2;
                    if (other.MultiplyBySmall(mid).CompareTo(remainder) <= 0)
                        low = mid;
                    else
                        high = mid - 1;
                }

                result[i] = low;
                remainder = remainder.Subtract(other.MultiplyBySmall(low));
            }

            return new BigNumber(result);
        }

        public int CompareTo(BigNumber? other)
        {
            if (other is null)
                return 1;

            if (number.Length != other.number.Length)
                return number.Length.CompareTo(other.number.Length);

            for (int i = number.Length - 1; i >= 0; i--)
            {
                if (number[i] != other.number[i])
                    return number[i].CompareTo(other.number[i]);
            }
            return 0;
        }

        public static BigNumber operator +(BigNumber a, BigNumber b) => a.Add(b);
        public static BigNumber operator -(BigNumber a, BigNumber b) => a.Subtract(b);
        public static BigNumber operator *(BigNumber a, BigNumber b) => a.Multiply(b);
        public static BigNumber operator *(BigNumber a, double k) => a.Multiply(k);
        public static BigNumber operator /(BigNumber a, BigNumber b) => a.Divide(b);

        public static bool operator <(BigNumber a, BigNumber b) => a.CompareTo(b) < 0;
        public static bool operator >(BigNumber a, BigNumber b) => a.CompareTo(b) > 0;
        public static bool operator <=(BigNumber a, BigNumber b) => a.CompareTo(b) <= 0;
        public static bool operator >=(BigNumber a, BigNumber b) => a.CompareTo(b) >= 0;

        public static bool operator ==(BigNumber? a, BigNumber? b)
        {
            if (a is null) return b is null;
            return a.Equals(b);
        }

        public static bool operator !=(BigNumber? a, BigNumber? b) => !(a == b);

        public override bool Equals(object? obj) => obj is BigNumber other && CompareTo(other) == 0;

        public override int GetHashCode() => ToString().GetHashCode();

        public double ToDouble()
        {
            double value = 0;
            for (int i = number.Length - 1; i >= 0; i--)
                value = value * Base + number[i];
            return value;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append(number[number.Length - 1]);
            for (int i = number.Length - 2; i >= 0; i--)
                sb.Append(number[i].ToString("D3"));
            return sb.ToString();
        }


        private int BlockAt(int i) => i < number.Length ? number[i] : 0;

        private BigNumber ShiftAndAdd(int block)
        {
            int[] blocks = new int[number.Length + 1];
            blocks[0] = block;
            Array.Copy(number, 0, blocks, 1, number.Length);
            return new BigNumber(blocks);
        }

        private BigNumber MultiplyBySmall(int k)
        {
            int[] result = new int[number.Length + 1];
            int carry = 0;
            for (int i = 0; i < number.Length; i++)
            {
                int cur = number[i] * k + carry;
                result[i] = cur % Base;
                carry = cur / Base;
            }
            result[number.Length] = carry;
            return new BigNumber(result);
        }
    }
}
