using System.Drawing;

namespace Balsam.Examples
{
    /// <summary>
    /// A simple trend following strategy based on Keltner Bands.
    /// </summary>
    public class KeltnerBandBreakout : Strategy
    {
        /// <summary>
        /// Gets/sets the length of the Keltner Band.
        /// </summary>
        [Optimize(20, 120, 10)]
        public int Length { get; set; } = 50;

        /// <summary>
        /// Gets/sets the distance of the upper/lower bands in ATR terms.
        /// </summary>
        [Optimize(2, 6, 0.5)]
        public double Factor { get; set; } = 4;

        /// <summary>
        /// Gets/sets the number of bars to hold the trade. A value of zero disables the Horizon exit.
        /// </summary>
        [Optimize(0, 100, 10)]
        public int Horizon { get; set; } = 50;

        protected override void OnStrategyStart()
        {
            Col1 = KeltnerChannel(Length, 0);
            Col2 = KeltnerChannel(Length, Factor);
            Col3 = KeltnerChannel(Length, -Factor);

            Plot(Col1, 0, Color.Red);
            Plot(Col2, 0, Color.Blue);
            Plot(Col3, 0, Color.Blue);
        }

        protected override void OnBarClose()
        {
            if (CrossAbove(Close, Col2).Last)
            {
                BuyClose();
            }
            else if (Close.Last < Col1.Last)
            {
                SellClose();
            }

            if (CrossBelow(Close, Col3).Last)
            {
                SellShortClose();
            }
            else if (Close.Last > Col1.Last)
            {
                CoverClose();
            }

            ExitOnHorizon(Horizon);
        }
    }
}
