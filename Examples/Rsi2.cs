using System.Drawing;

namespace Balsam.Examples
{
    /// <summary>
    /// A simple long-only Larry Connors style RSI(2) strategy.
    /// </summary>
    public class Rsi2 : Strategy
    {
        /// <summary>
        /// Gets/sets the length of the exit SMA and ATR length.
        /// </summary>
        public int Length { get; set; } = 10;

        /// <summary>
        /// Gets/sets the RSI threshold used for entry.
        /// </summary>
        public double Threshold { get; set; } = 10;

        /// <summary>
        /// Gets/sets an offset in ATR terms to enter on a limit order below the market. The default value of NaN enters MOC.
        /// </summary>
        public double EntryCoefficient { get; set; } = double.NaN;

        /// <summary>
        /// Gets/sets a stop coefficient, if any, in ATR terms. The default value of NaN disables the stop.
        /// </summary>
        public double StopCoefficient { get; set; } = double.NaN;

        /// <summary>
        /// Gets/sets a target coefficient, if any, in ATR terms. The default value of NaN disables the target.
        /// </summary>
        public double TargetCoefficient { get; set; } = double.NaN;

        protected override void OnStrategyStart()
        {
            Col1 = Sma(Close, 200);
            Col2 = Rsi(2);
            Col3 = Sma(Close, Length);
            Col4 = Atr(Length);

            Plot(Col1, 0, Color.Red);
            Plot(Col3, 0, Color.LightSkyBlue);
            Plot(Col2, 1, Color.Red, paneSize: 35f);
            Plot(Threshold, 1, Color.DarkGray, "Dot", 2);
            Plot(PlotInstruction.PlotStops);
        }

        protected override void OnBarClose()
        {
            if (MarketPosition == PositionSide.Flat && Close.Last > Col1.Last && CrossBelow(Col2, Threshold).Last)
            {
                if (double.IsNaN(EntryCoefficient))
                {
                    BuyClose();
                }
                else
                {
                    BuyLimit(Close.Last - Col4.Last * EntryCoefficient);
                }
            }

            if (Close.Last > Col3.Last)
            {
                SellClose("SmaExit");
            }

            ExitOnStop();
            ExitAtTarget();
        }

        protected override void OnPositionOpening(Position position)
        {
            SetStop(position, Col4.Last * StopCoefficient);
            SetTarget(position, Col4.Last * TargetCoefficient);
        }
    }
}
