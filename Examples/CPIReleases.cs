using System.Drawing;

namespace Balsam.Examples
{
    /// <summary>
    /// An event study for CPI release dates.
    /// </summary>
    public class CPIReleases : Strategy
    {
        private DateSeries _cpi;

        /// <summary>
        /// Gets/sets the stochastic threshold.
        /// </summary>
        public double Threshold { get; set; } = 10;

        /// <summary>
        /// Gets/sets the filename containing dates of interest.
        /// </summary>
        public string DateFile { get; set; } = @"SampleData\CPIReleaseDates.txt";

        protected override void OnStrategyStart()
        {
            //A DateSeries can load an arbitrary list of dates and keep them in sync with the backtest.
            //The CPI Release data was sourced from the St. Louis Fed using the backtester's FRED server
            //which can retrieve point-in-time data from St. Louis's ALFRED service. See https://alfred.stlouisfed.org/
            _cpi = DateSeries.Load(DateFile);
            //The raw stochastic indicator is a simple way to normalize the close in relation to the n-day high-low range.
            Col1 = Stochastic(10);

            Plot(Col1, 1, Color.Red, paneSize: 35f);
            Plot(Threshold, 1, Color.DarkGray, "Dot", 2);
        }

        protected override void OnBarClose()
        {
            //If today was a CPI release date and the 10 day stochastic is less than or equal to the Threshold, snap the event
            if (CurrentDate == _cpi.CurrentDate && Col1.Last <= Threshold)
            {
                SnapEvent();
            }
        }
    }
}
