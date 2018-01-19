using System;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Domain.Dtos
{
    public class MerchantLocation : IDisposable
    {
        /// <summary>
        /// Positions 0-23 Address
        /// </summary>
        public string MERCHANT_ADDRESS { get; set; }

        /// <summary>
        /// Positions 23-36 City
        /// </summary>
        public string MERCHANT_CITY { get; set; }

        /// <summary>
        /// Positions 36-38 State (alpha representation)
        /// </summary>
        public string MERCHANT_STATE { get; set; }

        /// <summary>
        /// Positions 38-40 Country (must use 2-character alpha representation).
        /// </summary>
        public string MERCHANT_COUNTRY { get; set; }

        public override string ToString()
        {
            return string.Format("{0}{1}{2}{3}",
                MERCHANT_ADDRESS.PadLeft(23, ' '),
                MERCHANT_CITY.PadLeft(13, ' '),
                MERCHANT_STATE.PadLeft(2, ' '),
                MERCHANT_COUNTRY.PadLeft(2, ' ')
                );
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}