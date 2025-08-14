using Balsam.MoneyManagement;

namespace Balsam.Examples
{
    /// <summary>
    /// A custom fixed fractional money manager that can optionally enforce a max open positions constraint.
    /// </summary>
    public class MaxPositionsMoneyManager : MoneyManager
    {
        /// <summary>
        /// Gets/sets the basis points to risk per trade.
        /// </summary>
        public double BpsToRisk { get; set; } = 20;

        /// <summary>
        /// Gets/sets the maximum number of open positions allowed. Zero to disable.
        /// </summary>
        public int MaxPositions { get; set; } = 0;

        /// <summary>
        /// Size positions at entry
        /// </summary>
        /// <param name="trade"></param>
        protected override void OnEntry(Trade trade)
        {
            if (MaxPositions > 0 && OpenPositions.Count >= MaxPositions)
            {
                //if the maximum number of open positions is reached, do not take new entries
                trade.Cancel("Max positions constraint");
            }
            else
            {
                //size the position using a simple fixed fractional calculation with ATR as the risk measure
                trade.Quantity = (Equity * BpsToRisk * 0.0001) / (trade.Atr * trade.Instrument.PointValue * trade.FXRate);
            }

            //By default, any entry without a quantity assigned will be rejected so the above could have been simplified to:
            //if (MaxPositions > 0 && OpenPositions.Count < MaxPositions)
            //{
            //    trade.Quantity = (Equity * BpsToRisk * 0.0001) / (trade.Atr * trade.Instrument.PointValue * trade.FXRate);
            //}
        }
    }
}
