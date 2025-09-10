using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Internal;

namespace FixMath
{
    public struct FixIntVector3 : IEquatable<FixIntVector3>, IFormattable
    {
        /// <summary>
        ///   <para>X component of the vector.</para>
        /// </summary>
        public FixInt x;
        /// <summary>
        ///   <para>Y component of the vector.</para>
        /// </summary>
        public FixInt y;
        /// <summary>
        ///   <para>Z component of the vector.</para>
        /// </summary>
        public FixInt z;
        private static readonly FixIntVector3 zeroVector = new FixIntVector3(0.0f, 0.0f, 0.0f);
        private static readonly FixIntVector3 oneVector = new FixIntVector3(1f, 1f, 1f);
        private static readonly FixIntVector3 upVector = new FixIntVector3(0.0f, 1f, 0.0f);
        private static readonly FixIntVector3 downVector = new FixIntVector3(0.0f, -1f, 0.0f);
        private static readonly FixIntVector3 leftVector = new FixIntVector3(-1f, 0.0f, 0.0f);
        private static readonly FixIntVector3 rightVector = new FixIntVector3(1f, 0.0f, 0.0f);
        private static readonly FixIntVector3 forwardVector = new FixIntVector3(0.0f, 0.0f, 1f);
        private static readonly FixIntVector3 backVector = new FixIntVector3(0.0f, 0.0f, -1f);
        private static readonly FixIntVector3 positiveInfinityVector = new FixIntVector3(FixInt.PositiveInfinity, FixInt.PositiveInfinity, FixInt.PositiveInfinity);
        private static readonly FixIntVector3 negativeInfinityVector = new FixIntVector3(FixInt.NegativeInfinity, FixInt.NegativeInfinity, FixInt.NegativeInfinity);

        /// <summary>
        ///   <para>Spherically interpolates between two vectors.</para>
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="t"></param>
        public static FixIntVector3 Slerp(FixIntVector3 a, FixIntVector3 b, FixInt t)
        {
            FixIntVector3 ret;
            FixIntVector3.Slerp_Injected(ref a, ref b, t, out ret);
            return ret;
        }

        /// <summary>
        ///   <para>Spherically interpolates between two vectors.</para>
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="t"></param>
        public static FixIntVector3 SlerpUnclamped(FixIntVector3 a, FixIntVector3 b, FixInt t)
        {
            FixIntVector3 ret;
            FixIntVector3.SlerpUnclamped_Injected(ref a, ref b, t, out ret);
            return ret;
        }

        [MethodImpl(MethodImplOptions.InternalCall)]
        private static extern void OrthoNormalize2(ref FixIntVector3 a, ref FixIntVector3 b);

        public static void OrthoNormalize(ref FixIntVector3 normal, ref FixIntVector3 tangent)
        {
            FixIntVector3.OrthoNormalize2(ref normal, ref tangent);
        }

        [MethodImpl(MethodImplOptions.InternalCall)]
        private static extern void OrthoNormalize3(ref FixIntVector3 a, ref FixIntVector3 b, ref FixIntVector3 c);

        public static void OrthoNormalize(
          ref FixIntVector3 normal,
          ref FixIntVector3 tangent,
          ref FixIntVector3 binormal)
        {
            FixIntVector3.OrthoNormalize3(ref normal, ref tangent, ref binormal);
        }

        /// <summary>
        ///   <para>Rotates a vector current towards target.</para>
        /// </summary>
        /// <param name="current">The vector being managed.</param>
        /// <param name="target">The vector.</param>
        /// <param name="maxRadiansDelta">The maximum angle in radians allowed for this rotation.</param>
        /// <param name="maxMagnitudeDelta">The maximum allowed change in vector magnitude for this rotation.</param>
        /// <returns>
        ///   <para>The location that RotateTowards generates.</para>
        /// </returns>
        public static FixIntVector3 RotateTowards(
          FixIntVector3 current,
          FixIntVector3 target,
          FixInt maxRadiansDelta,
          FixInt maxMagnitudeDelta)
        {
            FixIntVector3 ret;
            FixIntVector3.RotateTowards_Injected(ref current, ref target, maxRadiansDelta, maxMagnitudeDelta, out ret);
            return ret;
        }

        /// <summary>
        ///   <para>Linearly interpolates between two points.</para>
        /// </summary>
        /// <param name="a">Start value, returned when t = 0.</param>
        /// <param name="b">End value, returned when t = 1.</param>
        /// <param name="t">Value used to interpolate between a and b.</param>
        /// <returns>
        ///   <para>Interpolated value, equals to a + (b - a) * t.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 Lerp(FixIntVector3 a, FixIntVector3 b, FixInt t)
        {
            t = FixIntMath.Clamp01(t);
            return new FixIntVector3(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
        }

        /// <summary>
        ///   <para>Linearly interpolates between two vectors.</para>
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="t"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 LerpUnclamped(FixIntVector3 a, FixIntVector3 b, FixInt t)
        {
            return new FixIntVector3(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
        }

        /// <summary>
        ///   <para>Calculate a position between the points specified by current and target, moving no farther than the distance specified by maxDistanceDelta.</para>
        /// </summary>
        /// <param name="current">The position to move from.</param>
        /// <param name="target">The position to move towards.</param>
        /// <param name="maxDistanceDelta">Distance to move current per call.</param>
        /// <returns>
        ///   <para>The new position.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 MoveTowards(FixIntVector3 current, FixIntVector3 target, FixInt maxDistanceDelta)
        {
            FixInt num1 = target.x - current.x;
            FixInt num2 = target.y - current.y;
            FixInt num3 = target.z - current.z;
            FixInt d = (FixInt)((FixInt)num1 * (FixInt)num1 + (FixInt)num2 * (FixInt)num2 + (FixInt)num3 * (FixInt)num3);
            if ((FixInt)d == 0.0 || (FixInt)maxDistanceDelta >= 0.0 && (FixInt)d <= (FixInt)maxDistanceDelta * (FixInt)maxDistanceDelta)
                return target;
            FixInt num4 = (FixInt)FixIntMath.Sqrt((FixInt)d);
            return new FixIntVector3(current.x + num1 / num4 * maxDistanceDelta, current.y + num2 / num4 * maxDistanceDelta, current.z + num3 / num4 * maxDistanceDelta);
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 SmoothDamp(
          FixIntVector3 current,
          FixIntVector3 target,
          ref FixIntVector3 currentVelocity,
          FixInt smoothTime,
          FixInt maxSpeed,
          FixInt fixDeltaTime)
        {
            return FixIntVector3.SmoothDampFv3(current, target, ref currentVelocity, smoothTime, maxSpeed, fixDeltaTime);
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 SmoothDamp(
          FixIntVector3 current,
          FixIntVector3 target,
          ref FixIntVector3 currentVelocity,
          FixInt smoothTime,
          FixInt fixDeltaTime)
        {
            FixInt maxSpeed = FixInt.PositiveInfinity;
            return FixIntVector3.SmoothDampFv3(current, target, ref currentVelocity, smoothTime, maxSpeed, fixDeltaTime);
        }

        public static FixIntVector3 SmoothDampFv3(
          FixIntVector3 current,
          FixIntVector3 target,
          ref FixIntVector3 currentVelocity,
          FixInt smoothTime,
          [DefaultValue("FixInt.PositiveInfinity")] FixInt maxSpeed,
          FixInt deltaTime)
        {
            smoothTime = FixIntMath.Max(0.0001f, smoothTime);
            FixInt num1 = 2f / smoothTime;
            FixInt num2 = num1 * deltaTime;
            FixInt num3 = (FixInt)(1.0 / (1.0 + (FixInt)num2 + 0.47999998927116394 * (FixInt)num2 * (FixInt)num2 + 0.23499999940395355 * (FixInt)num2 * (FixInt)num2 * (FixInt)num2));
            FixInt num4 = current.x - target.x;
            FixInt num5 = current.y - target.y;
            FixInt num6 = current.z - target.z;
            FixIntVector3 FixIntVector3 = target;
            FixInt num7 = maxSpeed * smoothTime;
            FixInt num8 = num7 * num7;
            FixInt d = (FixInt)((FixInt)num4 * (FixInt)num4 + (FixInt)num5 * (FixInt)num5 + (FixInt)num6 * (FixInt)num6);
            if ((FixInt)d > (FixInt)num8)
            {
                FixInt num9 = (FixInt)FixIntMath.Sqrt((FixInt)d);
                num4 = num4 / num9 * num7;
                num5 = num5 / num9 * num7;
                num6 = num6 / num9 * num7;
            }
            target.x = current.x - num4;
            target.y = current.y - num5;
            target.z = current.z - num6;
            FixInt num10 = (currentVelocity.x + num1 * num4) * deltaTime;
            FixInt num11 = (currentVelocity.y + num1 * num5) * deltaTime;
            FixInt num12 = (currentVelocity.z + num1 * num6) * deltaTime;
            currentVelocity.x = (currentVelocity.x - num1 * num10) * num3;
            currentVelocity.y = (currentVelocity.y - num1 * num11) * num3;
            currentVelocity.z = (currentVelocity.z - num1 * num12) * num3;
            FixInt x = target.x + (num4 + num10) * num3;
            FixInt y = target.y + (num5 + num11) * num3;
            FixInt z = target.z + (num6 + num12) * num3;
            FixInt num13 = FixIntVector3.x - current.x;
            FixInt num14 = FixIntVector3.y - current.y;
            FixInt num15 = FixIntVector3.z - current.z;
            FixInt num16 = x - FixIntVector3.x;
            FixInt num17 = y - FixIntVector3.y;
            FixInt num18 = z - FixIntVector3.z;
            if ((FixInt)num13 * (FixInt)num16 + (FixInt)num14 * (FixInt)num17 + (FixInt)num15 * (FixInt)num18 > 0.0)
            {
                x = FixIntVector3.x;
                y = FixIntVector3.y;
                z = FixIntVector3.z;
                currentVelocity.x = (x - FixIntVector3.x) / deltaTime;
                currentVelocity.y = (y - FixIntVector3.y) / deltaTime;
                currentVelocity.z = (z - FixIntVector3.z) / deltaTime;
            }
            return new FixIntVector3(x, y, z);
        }

        public FixInt this[int index]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                switch (index)
                {
                    case 0:
                        return this.x;
                    case 1:
                        return this.y;
                    case 2:
                        return this.z;
                    default:
                        throw new IndexOutOfRangeException("Invalid FixIntVector3 index!");
                }
            }
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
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
                    case 2:
                        this.z = value;
                        break;
                    default:
                        throw new IndexOutOfRangeException("Invalid FixIntVector3 index!");
                }
            }
        }

        /// <summary>
        ///   <para>Creates a new vector with given x, y, z components.</para>
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="z"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public FixIntVector3(FixInt x, FixInt y, FixInt z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        /// <summary>
        ///   <para>Creates a new vector with given x, y components and sets z to zero.</para>
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public FixIntVector3(FixInt x, FixInt y)
        {
            this.x = x;
            this.y = y;
            this.z = 0.0f;
        }

        /// <summary>
        ///   <para>Set x, y and z components of an existing FixIntVector3.</para>
        /// </summary>
        /// <param name="newX"></param>
        /// <param name="newY"></param>
        /// <param name="newZ"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Set(FixInt newX, FixInt newY, FixInt newZ)
        {
            this.x = newX;
            this.y = newY;
            this.z = newZ;
        }

        /// <summary>
        ///   <para>Multiplies two vectors component-wise.</para>
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 Scale(FixIntVector3 a, FixIntVector3 b)
        {
            return new FixIntVector3(a.x * b.x, a.y * b.y, a.z * b.z);
        }

        /// <summary>
        ///   <para>Multiplies every component of this vector by the same component of scale.</para>
        /// </summary>
        /// <param name="scale"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Scale(FixIntVector3 scale)
        {
            this.x *= scale.x;
            this.y *= scale.y;
            this.z *= scale.z;
        }

        /// <summary>
        ///   <para>Cross Product of two vectors.</para>
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 Cross(FixIntVector3 lhs, FixIntVector3 rhs)
        {
            return new FixIntVector3((FixInt)((FixInt)lhs.y * (FixInt)rhs.z - (FixInt)lhs.z * (FixInt)rhs.y), (FixInt)((FixInt)lhs.z * (FixInt)rhs.x - (FixInt)lhs.x * (FixInt)rhs.z), (FixInt)((FixInt)lhs.x * (FixInt)rhs.y - (FixInt)lhs.y * (FixInt)rhs.x));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override int GetHashCode()
        {
            return this.x.GetHashCode() ^ this.y.GetHashCode() << 2 ^ this.z.GetHashCode() >> 2;
        }

        /// <summary>
        ///   <para>Returns true if the given vector is exactly equal to this vector.</para>
        /// </summary>
        /// <param name="other"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override bool Equals(object other) => other is FixIntVector3 other1 && this.Equals(other1);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(FixIntVector3 other)
        {
            return (FixInt)this.x == (FixInt)other.x && (FixInt)this.y == (FixInt)other.y && (FixInt)this.z == (FixInt)other.z;
        }

        /// <summary>
        ///   <para>Reflects a vector off the plane defined by a normal.</para>
        /// </summary>
        /// <param name="inDirection">The direction vector towards the plane.</param>
        /// <param name="inNormal">The normal vector that defines the plane.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 Reflect(FixIntVector3 inDirection, FixIntVector3 inNormal)
        {
            FixInt num = -2f * FixIntVector3.Dot(inNormal, inDirection);
            return new FixIntVector3(num * inNormal.x + inDirection.x, num * inNormal.y + inDirection.y, num * inNormal.z + inDirection.z);
        }

        /// <summary>
        ///   <para>Returns a normalized vector based on the given vector. The normalized vector has a magnitude of 1 and is in the same direction as the given vector. Returns a zero vector If the given vector is too small to be normalized.</para>
        /// </summary>
        /// <param name="value">The vector to be normalized.</param>
        /// <returns>
        ///   <para>A new vector with the same direction as the original vector but with a magnitude of 1.0.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 Normalize(FixIntVector3 value)
        {
            FixInt num = FixIntVector3.Magnitude(value);
            return (FixInt)num > 9.9999997473787516E-06 ? value / num : FixIntVector3.zero;
        }

        /// <summary>
        ///   <para>Makes this vector have a magnitude of 1.</para>
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Normalize()
        {
            FixInt num = FixIntVector3.Magnitude(this);
            if ((FixInt)num > 9.9999997473787516E-06)
                this = this / num;
            else
                this = FixIntVector3.zero;
        }

        /// <summary>
        ///   <para>Returns a normalized vector based on the current vector. The normalized vector has a magnitude of 1 and is in the same direction as the current vector. Returns a zero vector If the current vector is too small to be normalized.</para>
        /// </summary>
        public FixIntVector3 normalized
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => FixIntVector3.Normalize(this);
        }

        /// <summary>
        ///   <para>Dot Product of two vectors.</para>
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixInt Dot(FixIntVector3 lhs, FixIntVector3 rhs)
        {
            return (FixInt)((FixInt)lhs.x * (FixInt)rhs.x + (FixInt)lhs.y * (FixInt)rhs.y + (FixInt)lhs.z * (FixInt)rhs.z);
        }

        /// <summary>
        ///   <para>Projects a vector onto another vector.</para>
        /// </summary>
        /// <param name="vector"></param>
        /// <param name="onNormal"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 Project(FixIntVector3 vector, FixIntVector3 onNormal)
        {
            FixInt num1 = FixIntVector3.Dot(onNormal, onNormal);
            if ((FixInt)num1 < (FixInt)float.Epsilon)//TODO：此处未来可能需要调整
                return FixIntVector3.zero;
            FixInt num2 = FixIntVector3.Dot(vector, onNormal);
            return new FixIntVector3(onNormal.x * num2 / num1, onNormal.y * num2 / num1, onNormal.z * num2 / num1);
        }

        /// <summary>
        ///   <para>Projects a vector onto a plane.</para>
        /// </summary>
        /// <param name="vector">The vector to project on the plane.</param>
        /// <param name="planeNormal">The normal which defines the plane to project on.</param>
        /// <returns>
        ///   <para>The orthogonal projection of vector on the plane.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 ProjectOnPlane(FixIntVector3 vector, FixIntVector3 planeNormal)
        {
            FixInt num1 = FixIntVector3.Dot(planeNormal, planeNormal);
            if ((FixInt)num1 < (FixInt)float.Epsilon)//TODO：此处未来可能需要调整
                return vector;
            FixInt num2 = FixIntVector3.Dot(vector, planeNormal);
            return new FixIntVector3(vector.x - planeNormal.x * num2 / num1, vector.y - planeNormal.y * num2 / num1, vector.z - planeNormal.z * num2 / num1);
        }

        /// <summary>
        ///   <para>Calculates the angle between two vectors.</para>
        /// </summary>
        /// <param name="from">The vector from which the angular difference is measured.</param>
        /// <param name="to">The vector to which the angular difference is measured.</param>
        /// <returns>
        ///   <para>The angle in degrees between the two vectors.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixInt Angle(FixIntVector3 from, FixIntVector3 to)
        {
            FixInt num = (FixInt)FixIntMath.Sqrt((FixInt)from.sqrMagnitude * (FixInt)to.sqrMagnitude);
            return (FixInt)num < 1.0000000036274937E-15 ? 0.0f : (FixInt)FixIntMath.Acos((FixInt)FixIntMath.Clamp(FixIntVector3.Dot(from, to) / num, -1f, 1f)) * 57.29578f;
        }

        /// <summary>
        ///   <para>Calculates the signed angle between vectors from and to in relation to axis.</para>
        /// </summary>
        /// <param name="from">The vector from which the angular difference is measured.</param>
        /// <param name="to">The vector to which the angular difference is measured.</param>
        /// <param name="axis">A vector around which the other vectors are rotated.</param>
        /// <returns>
        ///   <para>Returns the signed angle between from and to in degrees.</para>
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixInt SignedAngle(FixIntVector3 from, FixIntVector3 to, FixIntVector3 axis)
        {
            FixInt num1 = FixIntVector3.Angle(from, to);
            FixInt num2 = (FixInt)((FixInt)from.y * (FixInt)to.z - (FixInt)from.z * (FixInt)to.y);
            FixInt num3 = (FixInt)((FixInt)from.z * (FixInt)to.x - (FixInt)from.x * (FixInt)to.z);
            FixInt num4 = (FixInt)((FixInt)from.x * (FixInt)to.y - (FixInt)from.y * (FixInt)to.x);
            FixInt num5 = FixIntMath.Sign((FixInt)((FixInt)axis.x * (FixInt)num2 + (FixInt)axis.y * (FixInt)num3 + (FixInt)axis.z * (FixInt)num4));
            return num1 * num5;
        }

        /// <summary>
        ///   <para>Returns the distance between a and b.</para>
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixInt Distance(FixIntVector3 a, FixIntVector3 b)
        {
            FixInt num1 = a.x - b.x;
            FixInt num2 = a.y - b.y;
            FixInt num3 = a.z - b.z;
            return (FixInt)FixIntMath.Sqrt((FixInt)num1 * (FixInt)num1 + (FixInt)num2 * (FixInt)num2 + (FixInt)num3 * (FixInt)num3);
        }

        /// <summary>
        ///   <para>Returns a copy of vector with its magnitude clamped to maxLength.</para>
        /// </summary>
        /// <param name="vector"></param>
        /// <param name="maxLength"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 ClampMagnitude(FixIntVector3 vector, FixInt maxLength)
        {
            FixInt sqrMagnitude = vector.sqrMagnitude;
            if ((FixInt)sqrMagnitude <= (FixInt)maxLength * (FixInt)maxLength)
                return vector;
            FixInt num1 = (FixInt)FixIntMath.Sqrt((FixInt)sqrMagnitude);
            FixInt num2 = vector.x / num1;
            FixInt num3 = vector.y / num1;
            FixInt num4 = vector.z / num1;
            return new FixIntVector3(num2 * maxLength, num3 * maxLength, num4 * maxLength);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixInt Magnitude(FixIntVector3 vector)
        {
            return (FixInt)FixIntMath.Sqrt((FixInt)vector.x * (FixInt)vector.x + (FixInt)vector.y * (FixInt)vector.y + (FixInt)vector.z * (FixInt)vector.z);
        }

        /// <summary>
        ///   <para>Returns the length of this vector (Read Only).</para>
        /// </summary>
        public FixInt magnitude
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                return (FixInt)FixIntMath.Sqrt((FixInt)this.x * (FixInt)this.x + (FixInt)this.y * (FixInt)this.y + (FixInt)this.z * (FixInt)this.z);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixInt SqrMagnitude(FixIntVector3 vector)
        {
            return (FixInt)((FixInt)vector.x * (FixInt)vector.x + (FixInt)vector.y * (FixInt)vector.y + (FixInt)vector.z * (FixInt)vector.z);
        }

        /// <summary>
        ///   <para>Returns the squared length of this vector (Read Only).</para>
        /// </summary>
        public FixInt sqrMagnitude
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                return (FixInt)((FixInt)this.x * (FixInt)this.x + (FixInt)this.y * (FixInt)this.y + (FixInt)this.z * (FixInt)this.z);
            }
        }

        /// <summary>
        ///   <para>Returns a vector that is made from the smallest components of two vectors.</para>
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 Min(FixIntVector3 lhs, FixIntVector3 rhs)
        {
            return new FixIntVector3(FixIntMath.Min(lhs.x, rhs.x), FixIntMath.Min(lhs.y, rhs.y), FixIntMath.Min(lhs.z, rhs.z));
        }

        /// <summary>
        ///   <para>Returns a vector that is made from the largest components of two vectors.</para>
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 Max(FixIntVector3 lhs, FixIntVector3 rhs)
        {
            return new FixIntVector3(FixIntMath.Max(lhs.x, rhs.x), FixIntMath.Max(lhs.y, rhs.y), FixIntMath.Max(lhs.z, rhs.z));
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector3(0, 0, 0).</para>
        /// </summary>
        public static FixIntVector3 zero
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => FixIntVector3.zeroVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector3(1, 1, 1).</para>
        /// </summary>
        public static FixIntVector3 one
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => FixIntVector3.oneVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector3(0, 0, 1).</para>
        /// </summary>
        public static FixIntVector3 forward
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => FixIntVector3.forwardVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector3(0, 0, -1).</para>
        /// </summary>
        public static FixIntVector3 back
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => FixIntVector3.backVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector3(0, 1, 0).</para>
        /// </summary>
        public static FixIntVector3 up
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => FixIntVector3.upVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector3(0, -1, 0).</para>
        /// </summary>
        public static FixIntVector3 down
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => FixIntVector3.downVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector3(-1, 0, 0).</para>
        /// </summary>
        public static FixIntVector3 left
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => FixIntVector3.leftVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector3(1, 0, 0).</para>
        /// </summary>
        public static FixIntVector3 right
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => FixIntVector3.rightVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector3(FixInt.PositiveInfinity, FixInt.PositiveInfinity, FixInt.PositiveInfinity).</para>
        /// </summary>
        public static FixIntVector3 positiveInfinity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => FixIntVector3.positiveInfinityVector;
        }

        /// <summary>
        ///   <para>Shorthand for writing FixIntVector3(FixInt.NegativeInfinity, FixInt.NegativeInfinity, FixInt.NegativeInfinity).</para>
        /// </summary>
        public static FixIntVector3 negativeInfinity
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => FixIntVector3.negativeInfinityVector;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 operator +(FixIntVector3 a, FixIntVector3 b)
        {
            return new FixIntVector3(a.x + b.x, a.y + b.y, a.z + b.z);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 operator -(FixIntVector3 a, FixIntVector3 b)
        {
            return new FixIntVector3(a.x - b.x, a.y - b.y, a.z - b.z);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 operator -(FixIntVector3 a) => new FixIntVector3(-a.x, -a.y, -a.z);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 operator *(FixIntVector3 a, FixInt d) => new FixIntVector3(a.x * d, a.y * d, a.z * d);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 operator *(FixInt d, FixIntVector3 a) => new FixIntVector3(a.x * d, a.y * d, a.z * d);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FixIntVector3 operator /(FixIntVector3 a, FixInt d) => new FixIntVector3(a.x / d, a.y / d, a.z / d);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator ==(FixIntVector3 lhs, FixIntVector3 rhs)
        {
            FixInt num1 = lhs.x - rhs.x;
            FixInt num2 = lhs.y - rhs.y;
            FixInt num3 = lhs.z - rhs.z;
            return (FixInt)num1 * (FixInt)num1 + (FixInt)num2 * (FixInt)num2 + (FixInt)num3 * (FixInt)num3 < 9.9999994396249292E-11;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool operator !=(FixIntVector3 lhs, FixIntVector3 rhs) => !(lhs == rhs);

        /// <summary>
        ///   <para>Returns a formatted string for this vector.</para>
        /// </summary>
        /// <param name="format">A numeric format string.</param>
        /// <param name="formatProvider">An object that specifies culture-specific formatting.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override string ToString() => this.ToString((string)null, (IFormatProvider)null);

        /// <summary>
        ///   <para>Returns a formatted string for this vector.</para>
        /// </summary>
        /// <param name="format">A numeric format string.</param>
        /// <param name="formatProvider">An object that specifies culture-specific formatting.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string ToString(string format) => this.ToString(format, (IFormatProvider)null);

        /// <summary>
        ///   <para>Returns a formatted string for this vector.</para>
        /// </summary>
        /// <param name="format">A numeric format string.</param>
        /// <param name="formatProvider">An object that specifies culture-specific formatting.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string ToString(string format, IFormatProvider formatProvider)
        {
            if (string.IsNullOrEmpty(format))
                format = "F2";
            if (formatProvider == null)
                formatProvider = (IFormatProvider)CultureInfo.InvariantCulture.NumberFormat;
            return string.Format(formatProvider, "({0}, {1}, {2})", (object)this.x.ToString(), (object)this.y.ToString(), (object)this.z.ToString());
        }

        /// <summary>
        /// FixIntVector3转换为UnityEngine.Vector3
        /// </summary>
        /// <returns></returns>
        public Vector3 ToVector3()
        {
            return new Vector3(x.RawFloat, y.RawFloat, z.RawFloat);
        }

        [Obsolete("Use FixIntVector3.forward instead.")]
        public static FixIntVector3 fwd => new FixIntVector3(0.0f, 0.0f, 1f);

        [Obsolete("Use FixIntVector3.Angle instead. AngleBetween uses radians instead of degrees and was deprecated for this reason")]
        public static FixInt AngleBetween(FixIntVector3 from, FixIntVector3 to)
        {
            return (FixInt)FixIntMath.Acos((FixInt)FixIntMath.Clamp(FixIntVector3.Dot(from.normalized, to.normalized), -1f, 1f));
        }

        [Obsolete("Use FixIntVector3.ProjectOnPlane instead.")]
        public static FixIntVector3 Exclude(FixIntVector3 excludeThis, FixIntVector3 fromThat)
        {
            return FixIntVector3.ProjectOnPlane(fromThat, excludeThis);
        }

        [MethodImpl(MethodImplOptions.InternalCall)]
        private static extern void Slerp_Injected(
          [In] ref FixIntVector3 a,
          [In] ref FixIntVector3 b,
          FixInt t,
          out FixIntVector3 ret);

        [MethodImpl(MethodImplOptions.InternalCall)]
        private static extern void SlerpUnclamped_Injected(
          [In] ref FixIntVector3 a,
          [In] ref FixIntVector3 b,
          FixInt t,
          out FixIntVector3 ret);

        [MethodImpl(MethodImplOptions.InternalCall)]
        private static extern void RotateTowards_Injected(
          [In] ref FixIntVector3 current,
          [In] ref FixIntVector3 target,
          FixInt maxRadiansDelta,
          FixInt maxMagnitudeDelta,
          out FixIntVector3 ret);
    }
}
