using System.Globalization;
using System;
using UnityEngine;
using UnityEngine.Internal;

namespace FixMath
{
    public struct FixIntVector2 : IEquatable<FixIntVector2>, IFormattable
    {
        /// <summary>
        ///   <para>X component of the vector.</para>
        /// </summary>
        public FixInt x;
        /// <summary>
        ///   <para>Y component of the vector.</para>
        /// </summary>
        public FixInt y;
        private static readonly FixIntVector2 zeroVector = new FixIntVector2(0.0f, 0.0f);
        private static readonly FixIntVector2 oneVector = new FixIntVector2(1f, 1f);
        private static readonly FixIntVector2 upVector = new FixIntVector2(0.0f, 1f);
        private static readonly FixIntVector2 downVector = new FixIntVector2(0.0f, -1f);
        private static readonly FixIntVector2 leftVector = new FixIntVector2(-1f, 0.0f);
        private static readonly FixIntVector2 rightVector = new FixIntVector2(1f, 0.0f);
        private static readonly FixIntVector2 positiveInfinityVector = new FixIntVector2(FixInt.PositiveInfinity, FixInt.PositiveInfinity);
        private static readonly FixIntVector2 negativeInfinityVector = new FixIntVector2(FixInt.NegativeInfinity, FixInt.NegativeInfinity);

        public FixInt this[int index]
        {
            
            get
            {
                switch (index)
                {
                    case 0:
                        return this.x;
                    case 1:
                        return this.y;
                    default:
                        throw new IndexOutOfRangeException("Invalid FixIntVector2 index!");
                }
            }
            
            set
            {
                switch (index)
                {
                    case 0:
                        this.x = value;
                        break;
                    case 1:
                        this.y = value;
                        break;
                    default:
                        throw new IndexOutOfRangeException("Invalid FixIntVector2 index!");
                }
            }
        }

        /// <summary>
        ///   <para>Constructs a new vector with given x, y components.</para>
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public FixIntVector2(FixInt x, FixInt y)
        {
            this.x = x;
            this.y = y;
        }

        /// <summary>
        ///   <para>Set x and y components of an existing FixIntVector2.</para>
        /// </summary>
        /// <param name="newX"></param>
        /// <param name="newY"></param>
        public void Set(FixInt newX, FixInt newY)
        {
            this.x = newX;
            this.y = newY;
        }

        /// <summary>
        ///   <para>Linearly interpolates between vectors a and b by t.</para>
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="t"></param>
        public static FixIntVector2 Lerp(FixIntVector2 a, FixIntVector2 b, FixInt t)
        {
            t = FixIntMath.Clamp01(t);
            return new FixIntVector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
        }

        /// <summary>
        ///   <para>Linearly interpolates between vectors a and b by t.</para>
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="t"></param>
        public static FixIntVector2 LerpUnclamped(FixIntVector2 a, FixIntVector2 b, FixInt t)
        {
            return new FixIntVector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
        }

        /// <summary>
        ///   <para>Moves a point current towards target.</para>
        /// </summary>
        /// <param name="current"></param>
        /// <param name="target"></param>
        /// <param name="maxDistanceDelta"></param>
        public static FixIntVector2 MoveTowards(FixIntVector2 current, FixIntVector2 target, FixInt maxDistanceDelta)
        {
            FixInt num1 = target.x - current.x;
            FixInt num2 = target.y - current.y;
            FixInt d = (FixInt)((FixInt)num1 * (FixInt)num1 + (FixInt)num2 * (FixInt)num2);
            if ((FixInt)d == 0.0 || (FixInt)maxDistanceDelta >= 0.0 && (FixInt)d <= (FixInt)maxDistanceDelta * (FixInt)maxDistanceDelta)
                return target;
            FixInt num3 = (FixInt)FixIntMath.Sqrt((FixInt)d);
            return new FixIntVector2(current.x + num1 / num3 * maxDistanceDelta, current.y + num2 / num3 * maxDistanceDelta);
        }

        /// <summary>
        ///   <para>Multiplies two vectors component-wise.</para>
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        public static FixIntVector2 Scale(FixIntVector2 a, FixIntVector2 b) => new FixIntVector2(a.x * b.x, a.y * b.y);

        /// <summary>
        ///   <para>Multiplies every component of this vector by the same component of scale.</para>
        /// </summary>
        /// <param name="scale"></param>
        public void Scale(FixIntVector2 scale)
        {
            this.x *= scale.x;
            this.y *= scale.y;
        }

        /// <summary>
        ///   <para>Makes this vector have a magnitude of 1.</para>
        /// </summary>
        public void Normalize()
        {
            FixInt magnitude = this.magnitude;
            if ((FixInt)magnitude > 9.9999997473787516E-06)
                this = this / magnitude;
            else
                this = FixIntVector2.zero;
        }

        /// <summary>
        ///   <para>Returns a normalized vector based on the current vector. The normalized vector has a magnitude of 1 and is in the same direction as the current vector. Returns a zero vector If the current vector is too small to be normalized.</para>
        /// </summary>
        public FixIntVector2 normalized
        {
            
            get
            {
                FixIntVector2 normalized = new FixIntVector2(this.x, this.y);
                normalized.Normalize();
                return normalized;
            }
        }

        /// <summary>
        ///   <para>Returns a formatted string for this vector.</para>
        /// </summary>
        /// <param name="format">A numeric format string.</param>
        /// <param name="formatProvider">An object that specifies culture-specific formatting.</param>
        public override string ToString() => this.ToString((string)null, (IFormatProvider)null);

        /// <summary>
        ///   <para>Returns a formatted string for this vector.</para>
        /// </summary>
        /// <param name="format">A numeric format string.</param>
        /// <param name="formatProvider">An object that specifies culture-specific formatting.</param>
        public string ToString(string format) => this.ToString(format, (IFormatProvider)null);

        /// <summary>
        ///   <para>Returns a formatted string for this vector.</para>
        /// </summary>
        /// <param name="format">A numeric format string.</param>
        /// <param name="formatProvider">An object that specifies culture-specific formatting.</param>
        public string ToString(string format, IFormatProvider formatProvider)
        {
            if (string.IsNullOrEmpty(format))
                format = "F2";
            if (formatProvider == null)
                formatProvider = (IFormatProvider)CultureInfo.InvariantCulture.NumberFormat;
            return string.Format(formatProvider, "({0}, {1})", (object)this.x.ToString(), (object)this.y.ToString());
        }

        /// <summary>
        /// FixIntVector2 Convert UnityEngine.Vector2
        /// </summary>
        /// <returns></returns>
        public Vector2 ToVector2()
        {
            return new Vector2(x.RawFloat, y.RawFloat);
        }

        
        public override int GetHashCode() => this.x.GetHashCode() ^ this.y.GetHashCode() << 2;

        /// <summary>
        ///   <para>Returns true if the given vector is exactly equal to this vector.</para>
        /// </summary>
        /// <param name="other"></param>
        public override bool Equals(object other) => other is FixIntVector2 other1 && this.Equals(other1);

        
        public bool Equals(FixIntVector2 other)
        {
            return (FixInt)this.x == (FixInt)other.x && (FixInt)this.y == (FixInt)other.y;
        }

        /// <summary>
        ///   <para>Reflects a vector off the surface defined by a normal.</para>
        /// </summary>
        /// <param name="inDirection">The direction vector towards the surface.</param>
        /// <param name="inNormal">The normal vector that defines the surface.</param>
        public static FixIntVector2 Reflect(FixIntVector2 inDirection, FixIntVector2 inNormal)
        {
            FixInt num = -2f * FixIntVector2.Dot(inNormal, inDirection);
            return new FixIntVector2(num * inNormal.x + inDirection.x, num * inNormal.y + inDirection.y);
        }

        /// <summary>
        ///   <para>Returns the 2D vector perpendicular to this 2D vector. The result is always rotated 90-degrees in a counter-clockwise direction for a 2D coordinate system where the positive Y axis goes up.</para>
        /// </summary>
        /// <param name="inDirection">The input direction.</param>
        /// <returns>
        ///   <para>The perpendicular direction.</para>
        /// </returns>
        public static FixIntVector2 Perpendicular(FixIntVector2 inDirection)
        {
            return new FixIntVector2(-inDirection.y, inDirection.x);
        }

        /// <summary>
        ///   <para>Dot Product of two vectors.</para>
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        public static FixInt Dot(FixIntVector2 lhs, FixIntVector2 rhs)
        {
            return (FixInt)((FixInt)lhs.x * (FixInt)rhs.x + (FixInt)lhs.y * (FixInt)rhs.y);
        }

        /// <summary>
        ///   <para>Returns the length of this vector (Read Only).</para>
        /// </summary>
        public FixInt magnitude
        {
            
            get
            {
                return (FixInt)FixIntMath.Sqrt((FixInt)this.x * (FixInt)this.x + (FixInt)this.y * (FixInt)this.y);
            }
        }

        /// <summary>
        ///   <para>Returns the squared length of this vector (Read Only).</para>
        /// </summary>
        public FixInt sqrMagnitude
        {
            
            get
            {
                return (FixInt)((FixInt)this.x * (FixInt)this.x + (FixInt)this.y * (FixInt)this.y);
            }
        }

        /// <summary>
        ///   <para>Gets the unsigned angle in degrees between from and to.</para>
        /// </summary>
        /// <param name="from">The vector from which the angular difference is measured.</param>
        /// <param name="to">The vector to which the angular difference is measured.</param>
        /// <returns>
        ///   <para>The unsigned angle in degrees between the two vectors.</para>
        /// </returns>
        public static FixInt Angle(FixIntVector2 from, FixIntVector2 to)
        {
            FixInt num = (FixInt)FixIntMath.Sqrt((FixInt)from.sqrMagnitude * (FixInt)to.sqrMagnitude);
            return (FixInt)num < 1.0000000036274937E-15 ? 0.0f : (FixInt)FixIntMath.Acos((FixInt)FixIntMath.Clamp(FixIntVector2.Dot(from, to) / num, -1f, 1f)) * 57.29578f;
        }

        /// <summary>
        ///   <para>Gets the signed angle in degrees between from and to.</para>
        /// </summary>
        /// <param name="from">The vector from which the angular difference is measured.</param>
        /// <param name="to">The vector to which the angular difference is measured.</param>
        /// <returns>
        ///   <para>The signed angle in degrees between the two vectors.</para>
        /// </returns>
        public static FixInt SignedAngle(FixIntVector2 from, FixIntVector2 to)
        {
            return FixIntVector2.Angle(from, to) * FixIntMath.Sign((FixInt)((FixInt)from.x * (FixInt)to.y - (FixInt)from.y * (FixInt)to.x));
        }

        /// <summary>
        ///   <para>Returns the distance between a and b.</para>
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        public static FixInt Distance(FixIntVector2 a, FixIntVector2 b)
        {
            FixInt num1 = a.x - b.x;
            FixInt num2 = a.y - b.y;
            return FixIntMath.Sqrt((FixInt)num1 * (FixInt)num1 + (FixInt)num2 * (FixInt)num2);
        }

        /// <summary>
        ///   <para>Returns a copy of vector with its magnitude clamped to maxLength.</para>
        /// </summary>
        /// <param name="vector"></param>
        /// <param name="maxLength"></param>
        public static FixIntVector2 ClampMagnitude(FixIntVector2 vector, FixInt maxLength)
        {
            FixInt sqrMagnitude = vector.sqrMagnitude;
            if ((FixInt)sqrMagnitude <= (FixInt)maxLength * (FixInt)maxLength)
                return vector;
            FixInt num1 = (FixInt)FixIntMath.Sqrt((FixInt)sqrMagnitude);
            FixInt num2 = vector.x / num1;
            FixInt num3 = vector.y / num1;
            return new FixIntVector2(num2 * maxLength, num3 * maxLength);
        }

        
        public static FixInt SqrMagnitude(FixIntVector2 a)
        {
            return (FixInt)((FixInt)a.x * (FixInt)a.x + (FixInt)a.y * (FixInt)a.y);
        }

        
        public FixInt SqrMagnitude()
        {
            return (FixInt)((FixInt)this.x * (FixInt)this.x + (FixInt)this.y * (FixInt)this.y);
        }

        /// <summary>
        ///   <para>Returns a vector that is made from the smallest components of two vectors.</para>
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        public static FixIntVector2 Min(FixIntVector2 lhs, FixIntVector2 rhs)
        {
            return new FixIntVector2(FixIntMath.Min(lhs.x, rhs.x), FixIntMath.Min(lhs.y, rhs.y));
        }

        /// <summary>
        ///   <para>Returns a vector that is made from the largest components of two vectors.</para>
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        public static FixIntVector2 Max(FixIntVector2 lhs, FixIntVector2 rhs)
        {
            return new FixIntVector2(FixIntMath.Max(lhs.x, rhs.x), FixIntMath.Max(lhs.y, rhs.y));
        }

        /// <summary>
        /// 随时间推移将一个向量逐渐变化到另一个向量，向量通过某个类似弹簧-阻尼的函数（它从不超过目标值）变化
        /// </summary>
        /// <param name="current">当前位置</param>
        /// <param name="target">目标位置</param>
        /// <param name="currentVelocity">当前速度，该值在每次调用时修改</param>
        /// <param name="smoothTime">达到目标所需的近似时间，值越小，移动也快</param>
        /// <param name="maxSpeed">最大速度</param>
        /// <param name="fixDeltaTime">自上次函数以来调用的时间</param>
        /// <returns></returns>
        [ExcludeFromDocs]
        public static FixIntVector2 SmoothDamp(
          FixIntVector2 current,
          FixIntVector2 target,
          ref FixIntVector2 currentVelocity,
          FixInt smoothTime,
          FixInt maxSpeed,
          FixInt fixDeltaTime)
        {
            return FixIntVector2.SmoothDampFv2(current, target, ref currentVelocity, smoothTime, maxSpeed, fixDeltaTime);
        }

        /// <summary>
        /// 随时间推移将一个向量逐渐变化到另一个向量，向量通过某个类似弹簧-阻尼的函数（它从不超过目标值）变化
        /// </summary>
        /// <param name="current">当前位置</param>
        /// <param name="target">目标位置</param>
        /// <param name="currentVelocity">当前速度，该值在每次调用时修改</param>
        /// <param name="smoothTime">达到目标所需的近似时间，值越小，移动也快</param>
        /// <param name="fixDeltaTime">自上次函数以来调用的时间</param>
        /// <returns></returns>
        [ExcludeFromDocs]
        public static FixIntVector2 SmoothDamp(
          FixIntVector2 current,
          FixIntVector2 target,
          ref FixIntVector2 currentVelocity,
          FixInt smoothTime,
          FixInt fixDeltaTime)
        {
            FixInt maxSpeed = FixInt.PositiveInfinity;
            return FixIntVector2.SmoothDampFv2(current, target, ref currentVelocity, smoothTime, maxSpeed, fixDeltaTime);
        }

        public static FixIntVector2 SmoothDampFv2(
          FixIntVector2 current,
          FixIntVector2 target,
          ref FixIntVector2 currentVelocity,
          FixInt smoothTime,
          [DefaultValue("FixIntMath.Infinity")] FixInt maxSpeed,
          [DefaultValue("Time.deltaTime")] FixInt deltaTime)
        {
            smoothTime = FixIntMath.Max(0.0001f, smoothTime);
            FixInt num1 = 2f / smoothTime;
            FixInt num2 = num1 * deltaTime;
            FixInt num3 = (FixInt)(1.0 / (1.0 + (FixInt)num2 + 0.47999998927116394 * (FixInt)num2 * (FixInt)num2 + 0.23499999940395355 * (FixInt)num2 * (FixInt)num2 * (FixInt)num2));
            FixInt num4 = current.x - target.x;
            FixInt num5 = current.y - target.y;
            FixIntVector2 FixIntVector2 = target;
            FixInt num6 = maxSpeed * smoothTime;
            FixInt num7 = num6 * num6;
            FixInt d = (FixInt)((FixInt)num4 * (FixInt)num4 + (FixInt)num5 * (FixInt)num5);
            if ((FixInt)d > (FixInt)num7)
            {
                FixInt num8 = (FixInt)FixIntMath.Sqrt((FixInt)d);
                num4 = num4 / num8 * num6;
                num5 = num5 / num8 * num6;
            }
            target.x = current.x - num4;
            target.y = current.y - num5;
            FixInt num9 = (currentVelocity.x + num1 * num4) * deltaTime;
            FixInt num10 = (currentVelocity.y + num1 * num5) * deltaTime;
            currentVelocity.x = (currentVelocity.x - num1 * num9) * num3;
            currentVelocity.y = (currentVelocity.y - num1 * num10) * num3;
            FixInt x = target.x + (num4 + num9) * num3;
            FixInt y = target.y + (num5 + num10) * num3;
            FixInt num11 = FixIntVector2.x - current.x;
            FixInt num12 = FixIntVector2.y - current.y;
            FixInt num13 = x - FixIntVector2.x;
            FixInt num14 = y - FixIntVector2.y;
            if ((FixInt)num11 * (FixInt)num13 + (FixInt)num12 * (FixInt)num14 > 0.0)
            {
                x = FixIntVector2.x;
                y = FixIntVector2.y;
                currentVelocity.x = (x - FixIntVector2.x) / deltaTime;
                currentVelocity.y = (y - FixIntVector2.y) / deltaTime;
            }
            return new FixIntVector2(x, y);
        }

        
        public static FixIntVector2 operator +(FixIntVector2 a, FixIntVector2 b) => new FixIntVector2(a.x + b.x, a.y + b.y);

        
        public static FixIntVector2 operator -(FixIntVector2 a, FixIntVector2 b) => new FixIntVector2(a.x - b.x, a.y - b.y);

        
        public static FixIntVector2 operator *(FixIntVector2 a, FixIntVector2 b) => new FixIntVector2(a.x * b.x, a.y * b.y);

        
        public static FixIntVector2 operator /(FixIntVector2 a, FixIntVector2 b) => new FixIntVector2(a.x / b.x, a.y / b.y);

        
        public static FixIntVector2 operator -(FixIntVector2 a) => new FixIntVector2(-a.x, -a.y);

        
        public static FixIntVector2 operator *(FixIntVector2 a, FixInt d) => new FixIntVector2(a.x * d, a.y * d);

        
        public static FixIntVector2 operator *(FixInt d, FixIntVector2 a) => new FixIntVector2(a.x * d, a.y * d);

        
        public static FixIntVector2 operator /(FixIntVector2 a, FixInt d) => new FixIntVector2(a.x / d, a.y / d);

        
        public static bool operator ==(FixIntVector2 lhs, FixIntVector2 rhs)
        {
            FixInt num1 = lhs.x - rhs.x;
            FixInt num2 = lhs.y - rhs.y;
            return (FixInt)num1 * (FixInt)num1 + (FixInt)num2 * (FixInt)num2 < 9.9999994396249292E-11;
        }

        
        public static bool operator !=(FixIntVector2 lhs, FixIntVector2 rhs) => !(lhs == rhs);

        
        public static implicit operator FixIntVector2(FixIntVector3 v) => new FixIntVector2(v.x, v.y);

        
        public static implicit operator FixIntVector3(FixIntVector2 v) => new FixIntVector3(v.x, v.y, 0.0f);

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector2(0, 0).</para>
        /// </summary>
        public static FixIntVector2 zero
        {
            
            get => FixIntVector2.zeroVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector2(1, 1).</para>
        /// </summary>
        public static FixIntVector2 one
        {
            
            get => FixIntVector2.oneVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector2(0, 1).</para>
        /// </summary>
        public static FixIntVector2 up
        {
            
            get => FixIntVector2.upVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector2(0, -1).</para>
        /// </summary>
        public static FixIntVector2 down
        {
            
            get => FixIntVector2.downVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector2(-1, 0).</para>
        /// </summary>
        public static FixIntVector2 left
        {
            
            get => FixIntVector2.leftVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector2(1, 0).</para>
        /// </summary>
        public static FixIntVector2 right
        {
            
            get => FixIntVector2.rightVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector2(FixInt.PositiveInfinity, FixInt.PositiveInfinity).</para>
        /// </summary>
        public static FixIntVector2 positiveInfinity
        {
            
            get => FixIntVector2.positiveInfinityVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector2(FixInt.NegativeInfinity, FixInt.NegativeInfinity).</para>
        /// </summary>
        public static FixIntVector2 negativeInfinity
        {
            
            get => FixIntVector2.negativeInfinityVector;
        }
    }
}