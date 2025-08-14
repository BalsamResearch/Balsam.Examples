using System.Drawing;

namespace Balsam.Examples
{
    /// <summary>
    /// A classic channel breakout strategy with an optional long-term trend filter.
    /// </summary>
    public class ChannelBreakout : Strategy
    {
        /// <summary>
        /// Gets/sets the length of the entry channel.
        /// </summary>
        [Optimize(20, 100, 10)]
        public int EntryLength { get; set; } = 20;

        /// <summary>
        /// Gets/sets the length of the exit channel.
        /// </summary>
        [Constraint("EntryLength>=ExitLength")]
        [Optimize(5, 50, 5)]
        public int ExitLength { get; set; } = 10;

        /// <summary>
        /// Gets/sets the length of the EMA used as a trend filter. A value of zero disables.
        /// </summary>
        [Optimize(0, 100, 150, 200, 250, 300)]
        public int TrendLength { get; set; } = 250;

        protected override void OnStrategyStart()
        {
            Col1 = Highest(High, EntryLength);
            Col2 = Lowest(Low, ExitLength);
            Col3 = Lowest(Low, EntryLength);
            Col4 = Highest(High, ExitLength);

            if (TrendLength > 0)
            {
                Col5 = Ema(Close, TrendLength);
                Plot(Col5, 0, Color.LightSteelBlue);
            }

            Plot(Col1.Lag(), 0, Color.BlueViolet);
            Plot(Col2.Lag(), 0, Color.HotPink, lineStyle: "Dash");
            Plot(Col3.Lag(), 0, Color.BlueViolet);
            Plot(Col4.Lag(), 0, Color.HotPink, lineStyle: "Dash");
        }

        protected override void OnBarClose()
        {
            if (MarketPosition != PositionSide.Long && High.Previous < Col1.Previous && (TrendLength == 0 || Close.Last > Col5.Last))
            {
                BuyStop(Col1.Last + Tick);
            }
            else if (MarketPosition != PositionSide.Short && Low.Previous > Col3.Previous && (TrendLength == 0 || Close.Last < Col5.Last))
            {
                SellShortStop(Col3.Last - Tick);
            }

            SellStop(Col2.Last - Tick);
            CoverStop(Col4.Last + Tick);
        }
    }
}
