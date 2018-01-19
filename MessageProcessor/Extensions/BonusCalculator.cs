using Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Common;

namespace Verisoft.CardixNET.AuthorizationServer.Monet.MessageProcessorIntranet.Service.Extensions
{
    public class BonusCalculator
    {
        public BonusModel CalculateBonus(decimal transactionAmount, int cardProductBonusActive, decimal cardProductBonusRate, int cardProductBonusRateType,
            decimal? cardProductMerchantContribution, int merchantCollectBonusActive, decimal merchantBonusRate, int merchantBonusRateType,
            decimal? cardProductPermissionMerchantContribution)
        {
            if (transactionAmount == 0)
                return new BonusModel();

            var bonusModel = new BonusModel();

            if (cardProductBonusActive == (int)CARDTYPEBONUS.ACTIVE)
            {
                if (cardProductBonusRateType == (int)BONUSRATETYPE.PERCENT && cardProductBonusRate > 0)
                    bonusModel.CardProductBonus = (transactionAmount * cardProductBonusRate) / 100;

                if (cardProductBonusRateType == (int)BONUSRATETYPE.FLAT && cardProductBonusRate > 0)
                    bonusModel.CardProductBonus = cardProductBonusRate;

                if (cardProductMerchantContribution.HasValue)
                    bonusModel.CardProductMerchantContribution = (bonusModel.CardProductBonus * cardProductMerchantContribution.GetValueOrDefault()) / 100;
            }

            if (cardProductBonusActive == (int)CARDTYPEBONUS.ACTIVE && merchantCollectBonusActive == (int)COLLECTBONUSACTIVE.ACTIVE)
            {
                if (merchantBonusRateType == (int)BONUSRATETYPE.PERCENT && merchantBonusRate > 0)
                    bonusModel.MerchantBonus = (transactionAmount * merchantBonusRate) / 100;

                if (merchantBonusRateType == (int)BONUSRATETYPE.FLAT && merchantBonusRate > 0)
                    bonusModel.MerchantBonus = merchantBonusRate;

                if (cardProductPermissionMerchantContribution.HasValue)
                    bonusModel.CardProductPermissionMerchantContribution = (bonusModel.MerchantBonus * cardProductPermissionMerchantContribution.GetValueOrDefault()) / 100;
            }

            return bonusModel;
        }
    }

    public class BonusModel
    {
        public decimal CardProductBonus { get; set; }

        public decimal MerchantBonus { get; set; }

        public decimal AwardBonus
        {
            get { return CardProductBonus + MerchantBonus; }
        }

        public decimal CardProductMerchantContribution { get; set; }

        public decimal CardProductPermissionMerchantContribution { get; set; }

        public decimal TotalMerchantContribution
        {
            get { return CardProductMerchantContribution + CardProductPermissionMerchantContribution; }
        }
    }
}