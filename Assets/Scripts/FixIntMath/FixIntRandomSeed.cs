using Mono.Cecil;
using System;

namespace FixMath
{
    public class FixIntRandomSeed
    {
        /// <summary>
        /// 随机种子
        /// </summary>
        public int SeedId
        {
            get;
            private set;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        private Random mReandomGenerator;

        public FixIntRandomSeed(int seedId)
        {
            SeedId = seedId;
            mReandomGenerator = new Random(seedId);
        }

        /// <summary>
        /// 在最小值和最大值之间返回一个随机数，包含最小值但不包含最大值。
        /// </summary>
        /// <param name="min">最小值</param>
        /// <param name="max">最大值</param>
        /// <returns></returns>
        public int Range(int min, int max)
        {
            return mReandomGenerator.Next(min, max);
        }

        /// <summary>
        /// 在最小值和最大值之间返回一个随机数，包含最小值但不包含最大值。
        /// </summary>
        /// <param name="min">最小值</param>
        /// <param name="max">最大值</param>
        /// <returns></returns>
        public int Range(FixInt min, FixInt max)
        {
            return mReandomGenerator.Next(min.IntValue, max.IntValue) / FixInt.MUTIPLE;
        }
    }

}
