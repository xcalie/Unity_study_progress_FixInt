using System;
using Unity.Collections;
using UnityEngine;

namespace FixMath
{
    /// <summary>
    /// 定点数结构体
    /// </summary>
    public struct FixInt : IEquatable<FixInt>, IComparable<FixInt>
    {
        #region 存储&获取

        #region

        /// <summary>
        /// 实际存储的值
        /// </summary>
        private readonly long value;

        /// <summary>
        /// 存储原始值 有放大倍率 只能用于逻辑层使用
        /// </summary>
        public long Value
        {
            get
            {
                return value;
            }
        }

        /// <summary>
        /// 存储int值 有放大倍率 只能用于逻辑层使用
        /// </summary>
        public int IntValue
        {
            get
            {
                return (int)value;
            }
        }

        #endregion

        #region 真实值

        /// <summary>
        /// 真实float值 无放大倍率 只能用于渲染层使用
        /// </summary>
        public float RawFloat
        {
            get
            {
                return (float)Math.Round(value / 1024.0f * 100) / 100;
            }
        }

        /// <summary>
        /// 真实double值 无放大倍率 只能用于渲染层使用
        /// </summary>
        public double RawDouble
        {
            get
            {
                return Math.Round(value / 1024.0d * 100) / 100;
            }
        }

        /// <summary>
        /// 真实int值 无放大倍率 只能用于渲染层使用
        /// </summary>
        public int RawInt
        {
            get
            {
                return (int)(value >> SHIFT);
            }
        }

        #endregion

        #endregion

        #region 属性

        /// <summary>
        /// 左右移的位数
        /// </summary>
        public const int SHIFT = 10;
        /// <summary>
        /// 放大的倍数
        /// </summary>
        public const int MUTIPLE = 1024;

        /// <summary>
        /// 0
        /// </summary>
        public static readonly FixInt Zero = new FixInt(0);
        /// <summary>
        /// 1
        /// </summary>
        public static readonly FixInt One = new FixInt(1);

        /// <summary>
        /// 最大值
        /// </summary>
        public const Int64 MaxValue = 9223372036854775807;
        /// <summary>
        /// 最小值
        /// </summary>
        public const Int64 MinValue = -9223372036854775808;
        /// <summary>
        /// 负无穷大
        /// </summary>
        public const Single NegativeInfinity = -1F / 0F;
        /// <summary>
        /// 正无穷大
        /// </summary>
        public const Single PositiveInfinity = 1F / 0F;
        /// <summary>
        /// 不是一个数字
        /// </summary>
        public const Single NaN = 0F / 0F;

        #endregion

        #region 构造函数

        public FixInt(float value)
        {
            // 通过乘法放大避免浮点数精度问题
            this.value = (long)Math.Round(value * MUTIPLE);
        }

        public FixInt(double value)
        {
            // 通过乘法放大避免浮点数精度问题
            this.value = (long)Math.Round(value * MUTIPLE);
        }

        public FixInt(int value)
        {
            this.value = value << SHIFT;
        }

        /// <summary>
        /// 当定点数参与运算时，必须使用这个构造函数
        /// </summary>
        /// <param name="value"></param>
        public FixInt(long value)
        {
            this.value = value;
        }

        #endregion

        #region 显示转换 explicit operator

        public static explicit operator float(FixInt value)
        {
            return value.RawFloat;
        }

        public static explicit operator double(FixInt value)
        {
            return value.RawDouble;
        }

        public static explicit operator int(FixInt value)
        {
            return value.RawInt;
        }

        public static explicit operator long(FixInt value)
        {
            return value.Value;
        }

        #endregion

        #region 隐式转换 implicit operator

        /// <summary>
        /// FixInt隐式转换为float
        /// </summary>
        /// <param name="value"></param>
        public static implicit operator FixInt(float value)
        {
            return new FixInt(value);
        }

        /// <summary>
        /// FixInt隐式转换为double
        /// </summary>
        /// <param name="value"></param>
        public static implicit operator FixInt(double value)
        {
            return new FixInt(value);
        }

        /// <summary>
        /// FixInt隐式转换为int
        /// </summary>
        /// <param name="value"></param>
        public static implicit operator FixInt(int value)
        {
            return new FixInt(value);
        }

        /// <summary>
        /// FixInt隐式转换为long
        /// </summary>
        /// <param name="value">放大之后的值</param>
        public static implicit operator FixInt(long value)
        {
            return new FixInt(value);
        }

        #endregion

        #region 重载运算符

        #region +

        public static FixInt operator +(FixInt f1, FixInt f2)
        {
            return new FixInt(f1.value + f2.value);
        }

        public static FixInt operator +(FixInt f1, int f2)
        {
            return f1 + (FixInt)f2;
        }
        public static FixInt operator +(int f1, FixInt f2)
        {
            return (FixInt)f1 + f2;
        }

        public static FixInt operator +(FixInt f1, long f2)
        {
            return f1 + (FixInt)f2;
        }
        public static FixInt operator +(long f1, FixInt f2)
        {
            return (FixInt)f1 + f2;
        }

        public static FixInt operator +(FixInt f1, float f2)
        {
            return f1 + (FixInt)f2;
        }
        public static FixInt operator +(float f1, FixInt f2)
        {
            return (FixInt)f1 + f2;
        }

        public static FixInt operator +(FixInt f1, double f2)
        {
            return f1 + (FixInt)f2;
        }
        public static FixInt operator +(double f1, FixInt f2)
        {
            return (FixInt)f1 + f2;
        }


        #endregion

        #region -

        public static FixInt operator -(FixInt f1, FixInt f2)
        {
            return new FixInt(f1.value - f2.value);
        }

        public static FixInt operator -(FixInt f1, int f2)
        {
            return f1 - (FixInt)f2;
        }
        public static FixInt operator -(int f1, FixInt f2)
        {
            return (FixInt)f1 - f2;
        }

        public static FixInt operator -(FixInt f1, long f2)
        {
            return f1 - (FixInt)f2;
        }
        public static FixInt operator -(long f1, FixInt f2)
        {
            return (FixInt)f1 - f2;
        }

        public static FixInt operator -(FixInt f1, float f2)
        {
            return f1 - (FixInt)f2;
        }
        public static FixInt operator -(float f1, FixInt f2)
        {
            return (FixInt)f1 - f2;
        }

        public static FixInt operator -(FixInt f1, double f2)
        {
            return f1 - (FixInt)f2;
        }
        public static FixInt operator -(double f1, FixInt f2)
        {
            return (FixInt)f1 - f2;
        }

        #endregion

        #region /

        public static FixInt operator /(FixInt f1, FixInt f2)
        {
            FixInt a = f1.value << SHIFT;
            return a.value / f2.value;
        }

        public static FixInt operator /(FixInt f1, int f2)
        {
            return f1 / (FixInt)f2;
        }
        public static FixInt operator /(int f1, FixInt f2)
        {
            return (FixInt)f1 / f2;
        }

        public static FixInt operator /(FixInt f1, long f2)
        {
            return f1 / (FixInt)f2;
        }
        public static FixInt operator /(long f1, FixInt f2)
        {
            return (FixInt)f1 / f2;
        }

        public static FixInt operator /(FixInt f1, float f2)
        {
            return f1 / (FixInt)f2;
        }
        public static FixInt operator /(float f1, FixInt f2)
        {
            return (FixInt)f1 / f2;
        }

        public static FixInt operator /(FixInt f1, double f2)
        {
            return f1 / (FixInt)f2;
        }
        public static FixInt operator /(double f1, FixInt f2)
        {
            return (FixInt)f1 / f2;
        }

        #endregion

        #region *

        public static FixInt operator *(FixInt f1, FixInt f2)
        {
            return new FixInt((f1.value * f2.value) / MUTIPLE);
        }

        public static FixInt operator *(FixInt f1, int f2)
        {
            return f1 * (FixInt)f2;
        }
        public static FixInt operator *(int f1, FixInt f2)
        {
            return (FixInt)f1 * f2;
        }

        public static FixInt operator *(FixInt f1, long f2)
        {
            return f1 * (FixInt)f2;
        }
        public static FixInt operator *(long f1, FixInt f2)
        {
            return (FixInt)f1 * f2;
        }

        public static FixInt operator *(FixInt f1, float f2)
        {
            return f1 * (FixInt)f2;
        }
        public static FixInt operator *(float f1, FixInt f2)
        {
            return (FixInt)f1 * f2;
        }

        public static FixInt operator *(FixInt f1, double f2)
        {
            return f1 * (FixInt)f2;
        }
        public static FixInt operator *(double f1, FixInt f2)
        {
            return (FixInt)f1 * f2;
        }

        #endregion

        #region ==

        public static bool operator ==(FixInt f1, FixInt f2)
        {
            return f1.value == f2.value;
        }

        public static bool operator ==(FixInt f1, int f2)
        {
            return f1 == (FixInt)f2;
        }
        public static bool operator ==(int f1, FixInt f2)
        {
            return (FixInt)f1 == f2;
        }

        public static bool operator ==(FixInt f1, long f2)
        {
            return f1 == (FixInt)f2;
        }
        public static bool operator ==(long f1, FixInt f2)
        {
            return (FixInt)f1 == f2;
        }

        public static bool operator ==(FixInt f1, float f2)
        {
            return f1 == (FixInt)f2;
        }
        public static bool operator ==(float f1, FixInt f2)
        {
            return (FixInt)f1 == f2;
        }

        public static bool operator ==(FixInt f1, double f2)
        {
            return f1 == (FixInt)f2;
        }
        public static bool operator ==(double f1, FixInt f2)
        {
            return (FixInt)f1 == f2;
        }

        #endregion

        #region !=

        public static bool operator !=(FixInt f1, FixInt f2)
        {
            return f1.value != f2.value;
        }

        public static bool operator !=(FixInt f1, int f2)
        {
            return f1 != (FixInt)f2;
        }
        public static bool operator !=(int f1, FixInt f2)
        {
            return (FixInt)f1 != f2;
        }

        public static bool operator !=(FixInt f1, long f2)
        {
            return f1 != (FixInt)f2;
        }
        public static bool operator !=(long f1, FixInt f2)
        {
            return (FixInt)f1 != f2;
        }

        public static bool operator !=(FixInt f1, float f2)
        {
            return f1 != (FixInt)f2;
        }
        public static bool operator !=(float f1, FixInt f2)
        {
            return (FixInt)f1 != f2;
        }

        public static bool operator !=(FixInt f1, double f2)
        {
            return f1 != (FixInt)f2;
        }
        public static bool operator !=(double f1, FixInt f2)
        {
            return (FixInt)f1 != f2;
        }

        #endregion

        #region >

        public static bool operator >(FixInt f1, FixInt f2)
        {
            return f1.value > f2.value;
        }

        public static bool operator >(FixInt f1, int f2)
        {
            return f1 > (FixInt)f2;
        }
        public static bool operator >(int f1, FixInt f2)
        {
            return (FixInt)f1 > f2;
        }

        public static bool operator >(FixInt f1, long f2)
        {
            return f1 > (FixInt)f2;
        }
        public static bool operator >(long f1, FixInt f2)
        {
            return (FixInt)f1 > f2;
        }

        public static bool operator >(FixInt f1, float f2)
        {
            return f1 > (FixInt)f2;
        }
        public static bool operator >(float f1, FixInt f2)
        {
            return (FixInt)f1 > f2;
        }

        public static bool operator >(FixInt f1, double f2)
        {
            return f1 > (FixInt)f2;
        }
        public static bool operator >(double f1, FixInt f2)
        {
            return (FixInt)f1 > f2;
        }

        #endregion

        #region <

        public static bool operator <(FixInt f1, FixInt f2)
        {
            return f1.value < f2.value;
        }

        public static bool operator <(FixInt f1, int f2)
        {
            return f1 < (FixInt)f2;
        }
        public static bool operator <(int f1, FixInt f2)
        {
            return (FixInt)f1 < f2;
        }

        public static bool operator <(FixInt f1, long f2)
        {
            return f1 < (FixInt)f2;
        }
        public static bool operator <(long f1, FixInt f2)
        {
            return (FixInt)f1 < f2;
        }

        public static bool operator <(FixInt f1, float f2)
        {
            return f1 < (FixInt)f2;
        }
        public static bool operator <(float f1, FixInt f2)
        {
            return (FixInt)f1 < f2;
        }

        public static bool operator <(FixInt f1, double f2)
        {
            return f1 < (FixInt)f2;
        }
        public static bool operator <(double f1, FixInt f2)
        {
            return (FixInt)f1 < f2;
        }

        #endregion

        #region >=

        public static bool operator >=(FixInt f1, FixInt f2)
        {
            return f1.value >= f2.value;
        }

        public static bool operator >=(FixInt f1, int f2)
        {
            return f1 >= (FixInt)f2;
        }
        public static bool operator >=(int f1, FixInt f2)
        {
            return (FixInt)f1 >= f2;
        }

        public static bool operator >=(FixInt f1, long f2)
        {
            return f1 >= (FixInt)f2;
        }
        public static bool operator >=(long f1, FixInt f2)
        {
            return (FixInt)f1 >= f2;
        }

        public static bool operator >=(FixInt f1, float f2)
        {
            return f1 >= (FixInt)f2;
        }
        public static bool operator >=(float f1, FixInt f2)
        {
            return (FixInt)f1 >= f2;
        }

        public static bool operator >=(FixInt f1, double f2)
        {
            return f1 >= (FixInt)f2;
        }
        public static bool operator >=(double f1, FixInt f2)
        {
            return (FixInt)f1 >= f2;
        }

        #endregion

        #region <=

        public static bool operator <=(FixInt f1, FixInt f2)
        {
            return f1.value <= f2.value;
        }

        public static bool operator <=(FixInt f1, int f2)
        {
            return f1 <= (FixInt)f2;
        }
        public static bool operator <=(int f1, FixInt f2)
        {
            return (FixInt)f1 <= f2;
        }

        public static bool operator <=(FixInt f1, long f2)
        {
            return f1 <= (FixInt)f2;
        }
        public static bool operator <=(long f1, FixInt f2)
        {
            return (FixInt)f1 <= f2;
        }

        public static bool operator <=(FixInt f1, float f2)
        {
            return f1 <= (FixInt)f2;
        }
        public static bool operator <=(float f1, FixInt f2)
        {
            return (FixInt)f1 <= f2;
        }

        public static bool operator <=(FixInt f1, double f2)
        {
            return f1 <= (FixInt)f2;
        }
        public static bool operator <=(double f1, FixInt f2)
        {
            return (FixInt)f1 <= f2;
        }

        #endregion

        #region % - << >>

        public static FixInt operator %(FixInt f1, FixInt f2)
        {
            return new FixInt(f1.value % f2.value);
        }

        public static FixInt operator -(FixInt f1)
        {
            return new FixInt(-f1.value);
        }

        public static FixInt operator <<(FixInt f1, int count)
        {
            return new FixInt(f1.value << count);
        }

        public static FixInt operator >>(FixInt f1, int count)
        {
            return new FixInt(f1.value >> count);
        }

        #endregion

        #endregion

        #region ToString Equals GetHashCode CompareTo

        /// <summary>
        /// 转换为字符串
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return RawFloat.ToString();
        }

        /// <summary>
        /// 对比两个FixInt是否相等
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(FixInt other)
        {
            return value == other.value;
        }
        /// <summary>
        /// 对比Object是否相等
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (obj is FixInt)
            {
                return Equals((FixInt)obj);
            }
            return false;
        }

        /// <summary>
        /// 获取哈希值
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return value.GetHashCode();
        }

        /// <summary>
        /// 比较两个FixInt的大小
        /// </summary>
        /// <param name="other"></param>
        /// <returns>小于0 则小于目标值；等于0 则与目标值相等；大于0则大于目标值</returns>
        public int CompareTo(FixInt other)
        {
            return value.CompareTo(other.value);
        }

        /// <summary>
        /// 比较两个FixInt的大小
        /// </summary>
        /// <param name="other"></param>
        /// <returns>小于0 则小于目标值；等于0 则与目标值相等；大于0则大于目标值</returns>
        public int CompareTo(int other)
        {
            return value.CompareTo(((FixInt)other).value);
        }

        #endregion

    }
}
