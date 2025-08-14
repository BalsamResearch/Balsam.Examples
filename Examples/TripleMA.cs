using System.Drawing;

namespace Balsam.Examples
{
    /// <summary>
    /// A simple intermediate-term trend-following model using three different moving averages.
    /// </summary>
    public class TripleMA : Strategy
    {
        /// <summary>
        /// Gets/sets the length of the short moving average.
        /// </summary>
        [Optimize(5, 30, 5)]
        public int ShortLength { get; set; } = 5;
        
        /// <summary>
        /// Gets/sets the length of the intermediate moving average.
        /// </summary>
        [Optimize(40, 80, 10)]
        public int LongLength { get; set; } = 50;

        /// <summary>
        /// Gets/sets the length of the long moving average.
        /// </summary>
        [Optimize(100, 350, 50)]
        public int TrendLength { get; set; } = 250;

        /// <summary>
        /// Gets/sets the stop coefficient in ATR terms. A value of NaN disables the stop.
        /// </summary>
        public double StopCoefficent { get; set; } = 3;

        protected override void OnStrategyStart()
        {
            Col1 = Sma(Close, ShortLength);
            Col2 = Sma(Close, LongLength);
            Col3 = Sma(Close, TrendLength);
            Col4 = Atr(ShortLength);

            Plot(Col1, 0, Color.LightCoral);
            Plot(Col2, 0, Color.LightGreen);
            Plot(Col3, 0, Color.Red);
            Plot(PlotInstruction.PlotStops);
        }

        protected override void OnBarClose()
        {
            if (Close.Last > Col3.Last && CrossAbove(Col1, Col2).Last)
            {
                Buy();
            }

            if (Close.Last < Col3.Last && CrossBelow(Col1, Col2).Last)
            {
                SellShort();
            }

            if (MarketPosition == PositionSide.Long && Col1.Last < Col2.Last ||
                MarketPosition == PositionSide.Short && Col1.Last > Col2.Last)
            {
                ExitAtMarket("SMAExit");
            }

            if (MarketPosition == PositionSide.Long && Close.Last < Col3.Last ||
                MarketPosition == PositionSide.Short && Close.Last > Col3.Last)
            {
                ExitAtMarket("TrendExit");
            }

            ExitOnStop();
        }

        protected override void OnPositionOpening(Position position)
        {
            SetStop(position, Col4.Last * StopCoefficent);
        }
    }
}
