using CloudBanking.BaseControl;
using CloudBanking.Common;
using CloudBanking.Entities;
using CloudBanking.Flow.Base;
using CloudBanking.Language;
using CloudBanking.Repositories;
using CloudBanking.ShellContainers;
using CloudBanking.ShellModels;
using CloudBanking.ShellUI;
using CloudBanking.UI;
using CloudBanking.Utilities;
using Plugin.CurrentActivity;
using System.Text;
using static Android.Icu.Text.CaseMap;
using static AndroidX.ExifInterface.Media.ExifInterface;
using static CloudBanking.Entities.RefundReasonDlgData;
using static CloudBanking.Utilities.UtilEnum;
using AccountType = CloudBanking.Entities.AccountType;
using DynamicOptionDialog = CloudBanking.BaseControl.DynamicOptionDialog;

namespace CloudBanking.UITestApp
{
    public partial class TestActivity : BaseActivity
    {
        private void ShowApprovalDialog(TrasactionCase transactionCase)
        {
#if true
            string lpszTitleString = StringIds.STRING_TRANSACTION;

            ApprovalDlgData DlgData = new ApprovalDlgData();

            //03 cases for print stage
            PrintStage printStage = PrintStage.PrintPrompt;
            //PrintStage printStage = PrintStage.Printing;
            //PrintStage printStage = PrintStage.PrintComplete;

            switch (transactionCase)
            {
                case TrasactionCase.GiftRechargeOne:
                    DlgData.PrintStage = printStage;
                    //DlgData.HeaderTitleStringId = StringIds.STRING_GIFT_CARD;
                    DlgData.lpszAboveMainString = StringIds.STRING_RECHARGE.GetString().ToUpperInvariant();
                    DlgData.IdBitmap = GlobalResource.MB_ICONAPPROVAL_BMP;
                    DlgData.lszMainString = Localize.GetString(StringIds.STRING_ACCEPTED);
                    DlgData.lPurchaseApproval = 11000;
                    DlgData.fApproved = true;
                    DlgData.lpszThirdResult = Localize.GetString(StringIds.STRING_PRINT_MERCHANT_COPY);
                    DlgData.FunctionType = FunctionType.GiftReload;
                    break;

                case TrasactionCase.GiftRechargeTwo:
                    DlgData.PrintStage = printStage;
                    //DlgData.HeaderTitleStringId = StringIds.STRING_RECHARGE_PAYMENT;
                    DlgData.lpszAboveMainString = StringIds.STRING_RECHARGE_PAYMENT.GetString().ToUpperInvariant();
                    DlgData.IdBitmap = GlobalResource.MB_ICONAPPROVAL_BMP;
                    DlgData.lszMainString = Localize.GetString(StringIds.STRING_ACCEPTED);
                    DlgData.lpszThirdResult = Localize.GetString(StringIds.STRING_PRINT_MERCHANT_COPY);
                    DlgData.lPurchaseApproval = 11000;
                    DlgData.fApproved = true;
                    DlgData.FunctionType = FunctionType.GiftReload;
                    //DlgData.FullBottomBtnStringId = StringIds.STRING_RECHARGE_GIFT_CARD;
                    break;

                case TrasactionCase.GiftActiveRecharge_accepted:
                    DlgData.PrintStage = printStage;
                    //DlgData.HeaderTitleStringId = StringIds.STRING_GIFT_CARD;
                    DlgData.lpszAboveMainString = StringIds.STRING_GIFT_CARD_ACTIVATE;
                    DlgData.IdBitmap = GlobalResource.MB_ICONAPPROVAL_BMP;
                    DlgData.lszMainString = Localize.GetString(StringIds.STRING_ACCEPTED);
                    DlgData.lpszThirdResult = Localize.GetString(StringIds.STRING_PRINT_MERCHANT_COPY);
                    DlgData.fApproved = true;
                    DlgData.fShowSingleAction = true;
                    DlgData.SingleActionStringId = StringIds.STRING_RECHARGE;
                    break;

                case TrasactionCase.GiftActiveRecharge_declined:
                    DlgData.PrintStage = printStage;
                    //DlgData.HeaderTitleStringId = StringIds.STRING_GIFT_CARD;
                    DlgData.lpszAboveMainString = StringIds.STRING_GIFT_CARD_ACTIVATE;
                    DlgData.IdBitmap = GlobalResource.MB_ICONDECLINED_BMP;
                    DlgData.lszMainString = Localize.GetString(StringIds.STRING_EMVSTD_DECLINED);
                    DlgData.lpszResult = Localize.GetString(StringIds.STRING_TRANSACTIONCANCELLED).ToUpperInvariant();
                    DlgData.lpszThirdResult = Localize.GetString(StringIds.STRING_PRINT_MERCHANT_COPY);
                    DlgData.fApproved = false;
                    break;

                case TrasactionCase.GiftActive_accepted:
                    DlgData.PrintStage = printStage;
                    //DlgData.HeaderTitleStringId = StringIds.STRING_GIFT_CARD;
                    DlgData.lpszAboveMainString = StringIds.STRING_GIFT_CARD_ACTIVATE;
                    DlgData.IdBitmap = GlobalResource.MB_ICONAPPROVAL_BMP;
                    DlgData.lszMainString = Localize.GetString(StringIds.STRING_ACCEPTED);
                    DlgData.lpszThirdResult = Localize.GetString(StringIds.STRING_PRINT_MERCHANT_COPY);
                    DlgData.fApproved = true;
                    DlgData.fShowSingleAction = false;
                    DlgData.SingleActionStringId = StringIds.STRING_RECHARGE;
                    break;

                case TrasactionCase.BalanceInquire:
                    DlgData.PrintStage = printStage;
                    //DlgData.HeaderTitleStringId = StringIds.STRING_BALANCE_ENQUIRY;
                    DlgData.lpszAboveMainString = StringIds.STRING_RECHARGE_PAYMENT.GetString().ToUpperInvariant();
                    DlgData.IdBitmap = GlobalResource.MB_ICONAPPROVAL_BMP;
                    DlgData.lszMainString = Localize.GetString(StringIds.STRING_ACCEPTED);
                    DlgData.lPurchaseApproval = 11000;
                    DlgData.lpszThirdResult = Localize.GetString(StringIds.STRING_PRINT_MERCHANT_COPY);
                    DlgData.fApproved = true;
                    DlgData.FunctionType = FunctionType.BalanceInquire;

                    DlgData.fShowBalanceDetails = true;
                    DlgData.BalancePrimaryTitleStringId = StringIds.STRING_LEDGER_BALANCE;
                    DlgData.BalancePrimaryTypeStringId = StringIds.STRING_DEBIT;
                    DlgData.BalancePrimaryValue = 13800;
                    DlgData.BalanceSecondaryTitleStringId = StringIds.STRING_CLEARED_FUNDS_BALANCE;
                    DlgData.BalanceSecondaryTypeStringId = StringIds.STRING_CREDIT;
                    DlgData.BalanceSecondaryValue = 11000;
                    break;

                case TrasactionCase.PreAuthCancel:
                    DlgData.PrintStage = printStage;
                    //DlgData.HeaderTitleStringId = StringIds.STRING_PRE_AUTH_CANCEL;
                    DlgData.lpszAboveMainString = StringIds.STRING_PRE_AUTH_CANCEL.GetString().ToUpperInvariant();
                    DlgData.IdBitmap = GlobalResource.MB_ICONAPPROVAL_BMP;
                    DlgData.lszMainString = Localize.GetString(StringIds.STRING_ACCEPTED);
                    DlgData.lPurchaseApproval = 11000;
                    DlgData.Amount = 8000;
                    DlgData.lpszResult = Localize.GetString(StringIds.STRING_EMVSTD_APPROVED).ToUpperInvariant();
                    DlgData.lpszSecondaryResult = Localize.GetString(StringIds.STRING_SIGNATUREDIDNTMATCH);
                    DlgData.lpszThirdResult = Localize.GetString(StringIds.STRING_PRINT_MERCHANT_COPY);
                    DlgData.fApproved = true;
                    DlgData.FunctionType = FunctionType.PreAuthCancel;
                    DlgData.TransactionTypeStringId = GetStringId(FunctionType.PreAuthCancel);
                    DlgData.CardInfo = Localize.GetString(StringIds.STRING_CARDTYPE_VISA).ToUpperInvariant();
                    DlgData.CardInfo += $" *8765";
                    DlgData.AuthCode = "8569";
                    DlgData.fCustomerDisplay = false;
                    break;

                case TrasactionCase.Purchase:
                    DlgData.PrintStage = printStage;
                    //DlgData.HeaderTitleStringId = StringIds.STRING_PURCHASE;
                    DlgData.lpszAboveMainString = StringIds.STRING_PURCHASE.GetString().ToUpperInvariant();
                    DlgData.IdBitmap = GlobalResource.MB_ICONAPPROVAL_BMP;
                    DlgData.lszMainString = Localize.GetString(StringIds.STRING_APPROVED);
                    DlgData.lPurchaseApproval = 11000;
                    DlgData.Amount = 8000;
                    DlgData.lpszResult = Localize.GetString(StringIds.STRING_EMVSTD_APPROVED).ToUpperInvariant();
                    DlgData.lpszSecondaryResult = Localize.GetString(StringIds.STRING_GATEWAY_ERR_TRANSNOTSUPPORTED);
                    DlgData.lpszThirdResult = Localize.GetString(StringIds.STRING_PRINT_MERCHANT_COPY);
                    DlgData.fApproved = true;
                    DlgData.FunctionType = FunctionType.Purchase;
                    DlgData.TransactionTypeStringId = GetStringId(FunctionType.Purchase);
                    DlgData.CardInfo = Localize.GetString(StringIds.STRING_CARDTYPE_VISA).ToUpperInvariant();
                    DlgData.CardInfo += $" *8765";
                    DlgData.AuthCode = "8569";
                    DlgData.fCustomerDisplay = false;
                    break;

                case TrasactionCase.PreAuth:
                    DlgData.PrintStage = printStage;
                    //DlgData.HeaderTitleStringId = StringIds.STRING_PREAUTH;
                    DlgData.lpszAboveMainString = StringIds.STRING_PREAUTH.GetString().ToUpperInvariant();
                    DlgData.IdBitmap = GlobalResource.MB_ICONAPPROVAL_BMP;
                    DlgData.lszMainString = Localize.GetString(StringIds.STRING_APPROVED);
                    DlgData.lPurchaseApproval = 11000;
                    DlgData.Amount = 8000;
                    DlgData.lpszResult = Localize.GetString(StringIds.STRING_EMVSTD_APPROVED).ToUpperInvariant();
                    DlgData.lpszSecondaryResult = Localize.GetString(StringIds.STRING_GATEWAY_ERR_TRANSNOTSUPPORTED);
                    DlgData.lpszThirdResult = Localize.GetString(StringIds.STRING_PRINT_MERCHANT_COPY);
                    DlgData.fApproved = true;
                    DlgData.FunctionType = FunctionType.PreAuth;
                    DlgData.TransactionTypeStringId = GetStringId(FunctionType.PreAuth);
                    DlgData.CardInfo = Localize.GetString(StringIds.STRING_CARDTYPE_VISA).ToUpperInvariant();
                    DlgData.CardInfo += $" *8765";
                    DlgData.AuthCode = "8569";
                    DlgData.fCustomerDisplay = false;
                    break;

            }

            DlgData.TransactionTypeStringId = GetStringId(DlgData.FunctionType);

            var approvalDialog = new ShellUI.ApprovalDialog(lpszTitleString, null, DlgData);

            approvalDialog.Evt += (iResult, args) =>
            {
                approvalDialog.Dismiss();
            };
            approvalDialog.DialogStyle = DialogStyle.FULLSCREEN;
            approvalDialog.Show(this);
#endif
        }

        private void ShowSettlementApprovalDialog(DialogCase caseDialog)
        {
            SettlementApprovalDlgData DlgData = new SettlementApprovalDlgData();

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    DlgData.lszMainString = Localize.GetString(StringIds.STRING_EMVSTD_DECLINED);
                    DlgData.fApproved = false;
                    DlgData.lpszResult = "CANNOT COMPLETE";
                    DlgData.lpszSecondaryResult = "SIGNATURE DIDN'T MATCH";
                    break;
                case DialogCase.CASE2:
                    DlgData.lszMainString = Localize.GetString(StringIds.STRING_EMVSTD_APPROVED);
                    DlgData.fApproved = true;
                    DlgData.lpszResult = "CONNECTION SUCCESSFUL";
                    DlgData.lpszSecondaryResult = "ACCESS CODE HAS BEEN VALIDATED";
                    break;
            }

            var approvalDialog = new ShellUI.SettlementApprovalDialog(StringIds.STRING_TRANSACTION, null, DlgData);
            approvalDialog.Evt += (iResult, args) =>
            {
                approvalDialog.Dismiss();
            };
            approvalDialog.DialogStyle = DialogStyle.FULLSCREEN;
            approvalDialog.Show(this);
        }

        public static string GetStringId(FunctionType functionType)
        {
            var lszTitle = "";

            switch (functionType)
            {
                case FunctionType.Refund: lszTitle = StringIds.STRING_FUNCTIONTYPES_REFUND; break;
                case FunctionType.Purchase: lszTitle = StringIds.STRING_PURCHASE; break;
                case FunctionType.PurchaseCash: lszTitle = StringIds.STRING_PURCHASE_AND_CASH; break;
                case FunctionType.Deposit: lszTitle = StringIds.STRING_FUNCTIONTYPES_DEPOSIT; break;
                case FunctionType.CardAuthentication: lszTitle = StringIds.STRING_FUNCTIONTYPES_CARDAUTHENTICATION; break;
                case FunctionType.TestComm: lszTitle = StringIds.STRING_FUNCTIONTYPES_TESTCOMM; break;
                case FunctionType.CardStatusCheck: lszTitle = StringIds.STRING_FUNCTIONTYPES_CARDSTATUSCHECK; break;
                case FunctionType.PreAuth: lszTitle = StringIds.STRING_FUNCTIONTYPES_PREAUTH; break;
                case FunctionType.CashOut: lszTitle = StringIds.STRING_CASHOUT; break;
                case FunctionType.Void: lszTitle = StringIds.STRING_FUNCTIONTYPES_VOID; break;
                case FunctionType.Adjust: lszTitle = StringIds.STRING_FUNCTIONTYPES_ADJUST; break;
                    //case FunctionType.IncrementalAdjust: lszTitle = StringIds.STRING_FUNCTIONTYPES_INCREMENTALADJUST; break;
            }

            return lszTitle;
        }

        void ShowSwipeMerchantCardDialog(DialogCase caseDialog)
        {
#if false
            string headerTitleId = string.Empty;

            TrasactionCase trasactionCase = TrasactionCase.GiftRechargeOne;

            SwipeMerchantCardDlgData initDlgData = new SwipeMerchantCardDlgData();
            initDlgData.TotalAmount = 13800;
            initDlgData.IsEmulator = false;

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    trasactionCase = TrasactionCase.GiftRechargeOne;
                    initDlgData.MainCardTitleId = StringIds.STRING_TAP_INSERT_SWIPE;
                    initDlgData.OtherButtonIconId = IconIds.VECTOR_VOUCHER;
                    initDlgData.OtherButtonTitleID = StringIds.STRING_VOUCHERS;

                    break;

                case DialogCase.CASE2:
                    trasactionCase = TrasactionCase.GiftRechargeTwo;
                    initDlgData.MainCardTitleId = StringIds.STRING_TAP_INSERT_SWIPE;
                    initDlgData.IsShowCardIconList = true;
                    initDlgData.OtherButtonIconId = IconIds.VECTOR_QR_PAYMENTS;
                    initDlgData.OtherButtonTitleID = StringIds.STRING_SCAN_CARD;
                    initDlgData.IsShowCardIconList = false;
                    break;

                case DialogCase.CASE3:
                    trasactionCase = TrasactionCase.GiftActive_accepted;
                    initDlgData.MainCardTitleId = StringIds.STRING_TAP_INSERT_SWIPE;
                    break;

                case DialogCase.CASE4:
                    trasactionCase = TrasactionCase.GiftActiveRecharge_accepted;
                    initDlgData.MainCardTitleId = StringIds.STRING_TAP_INSERT_SWIPE;
                    break;

                case DialogCase.CASE5:
                    initDlgData.MainCardTitleId = StringIds.STRING_TAP_INSERT_SWIPE;
                    break;
            }

            switch (trasactionCase)
            {
                case TrasactionCase.GiftRechargeOne:
                    headerTitleId = StringIds.STRING_GIFT_RECHARGE;
                    initDlgData.PamentTitleId = StringIds.STRING_GIFT_CARD_RECHARGE;
                    initDlgData.IsShowCardIconList = false;
                    break;

                case TrasactionCase.GiftRechargeTwo:
                    headerTitleId = StringIds.STRING_GIFT_RECHARGE;
                    initDlgData.PamentTitleId = StringIds.STRING_RECHARGE_PAYMENT;
                    initDlgData.IsShowCardIconList = true;
                    break;

                case TrasactionCase.GiftActive_accepted:
                    headerTitleId = StringIds.STRING_GIFTACTIVATE_TITLE;
                    initDlgData.PamentTitleId = StringIds.STRING_GIFT_CARD_ACTIVATE;
                    initDlgData.IsShowCardIconList = false;
                    break;

                case TrasactionCase.GiftActiveRecharge_accepted:
                    headerTitleId = StringIds.STRING_GIFT_CARD_ACTIVATE_RECHARGE;
                    initDlgData.PamentTitleId = StringIds.STRING_GIFT_CARD_ACTIVATE;
                    initDlgData.IsShowCardIconList = false;
                    break;
            }

            var brandsToCheck = new List<(CARDTYPE Type, MerchantCreditCardType CreditType, MerchantDebitCardType DebitType, string IconName, bool IsVector)>
                {
                    (CARDTYPE.CARD_VISA, MerchantCreditCardType.Visa, MerchantDebitCardType.Visa, IconIds.VECTOR_VISA, true),
                    (CARDTYPE.CARD_MASTER, MerchantCreditCardType.MasterCard, MerchantDebitCardType.MasterCard, IconIds.VECTOR_MASTER_CARD, true),
                    (CARDTYPE.CARD_JCB, MerchantCreditCardType.JCB, MerchantDebitCardType.JCB, IconIds.VECTOR_JBC, true),
                    (CARDTYPE.CARD_UNIONPAY, MerchantCreditCardType.UnionPay, MerchantDebitCardType.UnionPay, IconIds.VECTOR_UNION_PAY, true),
                    (CARDTYPE.CARD_DISCOVER, MerchantCreditCardType.Discover, MerchantDebitCardType.Discover, IconIds.VECTOR_DISCOVER_NETWORK, true),
                    (CARDTYPE.CARD_AMEX, MerchantCreditCardType.Amex, MerchantDebitCardType.Amex, IconIds.VECTOR_AMERICAN_EXPRESS, false),
                    (CARDTYPE.CARD_DINERS, MerchantCreditCardType.Diners, MerchantDebitCardType.Diners, IconIds.VECTOR_DINNERS, true),
                    (CARDTYPE.CARD_TROY, MerchantCreditCardType.Troy, MerchantDebitCardType.Troy, IconIds.VECTOR_CARD_TROY, true),
                    (CARDTYPE.CARD_EFTPOS, MerchantCreditCardType.EFTPOS, MerchantDebitCardType.EFTPOS, IconIds.VECTOR_CARD_EFTPOS, true)
                };

            initDlgData.CardBrandLogoList = new List<CardBrandLogoDisplayData>();

            foreach (var brand in brandsToCheck)
            {
                if (true)
                {
                    if (brand.Type == CARDTYPE.CARD_UNIONPAY)
                    {
                        initDlgData.CardBrandLogoList.Add(new CardBrandLogoDisplayData
                        {
                            CardType = brand.Type,
                            IsSupported = true,
                            RateDisplay = "***",
                            IconName = brand.IconName,
                            IsVector = brand.IsVector
                        });
                    }
                    else
                    {
                        initDlgData.CardBrandLogoList.Add(new CardBrandLogoDisplayData
                        {
                            CardType = brand.Type,
                            IsSupported = true,
                            RateDisplay = "0.05%",
                            IconName = brand.IconName,
                            IsVector = brand.IsVector
                        });
                    }
                }
            }

            DialogBuilder.Show(IShellDialog.SWIPE_MERCHANT_CARD_DIALOG, true, headerTitleId, (iResult, args) =>
            {

            }, false, false, initDlgData);
#endif
        }

        private void ShowRequestCardDialog(DialogCase caseDialog)
        {
#if true
            var RequestDlgData = new RequestCardDlgData();
            var pInitProcessData = new ShellInitProcessData()
            {
                lAmount = 380000,
                lDiscount = 0,
                lDiscountPercent = 0,
                PaymentDonations = new PaymentDonations()
                {
                    lTotalDonations = 0,
                },
                lTipAmount = 0,
                lCashOut = 2000,
                lCashOutFee = 0,
                //lSurChargeFee = 0,
                //lSurChargePercent = 0,
                //lAccountSurChargeFee = 0,
                //lAccountSurChargePercent = 0,
                PaymentVouchers = new PaymentVouchers()
                {
                },
            };

            //RequestDlgData.RequestCardScreenType = RequestCardScreenType.OnlyPresentCard;
            //RequestDlgData.RequestCardScreenType = RequestCardScreenType.Mixture;
            RequestDlgData.RequestCardScreenType = RequestCardScreenType.NoPresentCard;

            RequestDlgData.fNoPresentCard = false;// change to show difference case
            RequestDlgData.pInitProcessData = pInitProcessData;
            //RequestDlgData.fMultiplePayments = false;
            RequestDlgData.fCanCancel = true;
            RequestDlgData.lTotal = pInitProcessData.lAmount
                                    + pInitProcessData.lTipAmount
                                    + pInitProcessData.lCashOut
                                    + (pInitProcessData.PaymentDonations != null ? pInitProcessData.PaymentDonations.lTotalDonations : 0)
                                    + (pInitProcessData.PaymentVouchers != null ? pInitProcessData.PaymentVouchers.lTotalVouchers : 0);

            RequestDlgData.PresentCardTitleId = StringIds.STRING_PRESENTCARD_TITLE;
            RequestDlgData.IsEmulator = true;
            RequestDlgData.fShowMenu = true;
            RequestDlgData.IsAccessibilityFlowEnabled = false;
            RequestDlgData.IsInAccessibilityMode = false;
            RequestDlgData.lszSurcharge = StringIds.STRING_SURCHARGE_MAY_APPLY;
            RequestDlgData.lszSurcharge = StringIds.STRING_SURCHARGE_CREDIT___DEBIT_FEES_APPLY;
            RequestDlgData.ErrorMessageId = StringIds.STRING_CANNOTREADCARD;
            //RequestDlgData.fMultiTender = false;

            //RequestDlgData.fVisa = true;
            //RequestDlgData.fMasterCard = true;
            //RequestDlgData.fDiners = true;
            //RequestDlgData.fAmex = true;
            //RequestDlgData.fJBC = true;
            //RequestDlgData.fUnionPay = true;
            //RequestDlgData.fTroy = true;
            //RequestDlgData.fDiscover = true;
            //RequestDlgData.fAlipayWechatLogo = true;


            var brandsToCheck = new List<(CARDTYPE Type, MerchantCreditCardType CreditType, MerchantDebitCardType DebitType, string IconName, bool IsVector)>
                {
                    (CARDTYPE.CARD_VISA, MerchantCreditCardType.Visa, MerchantDebitCardType.Visa, IconIds.VECTOR_VISA, true),
                    (CARDTYPE.CARD_MASTER, MerchantCreditCardType.MasterCard, MerchantDebitCardType.MasterCard, IconIds.VECTOR_MASTER_CARD, true),
                    (CARDTYPE.CARD_UNIONPAY, MerchantCreditCardType.UnionPay, MerchantDebitCardType.UnionPay, IconIds.VECTOR_UNION_PAY, true),
                    (CARDTYPE.CARD_AMEX, MerchantCreditCardType.Amex, MerchantDebitCardType.Amex, IconIds.VECTOR_AMERICAN_EXPRESS, false),
                    (CARDTYPE.CARD_JCB, MerchantCreditCardType.JCB, MerchantDebitCardType.JCB, IconIds.VECTOR_JBC, true),
                    (CARDTYPE.CARD_DISCOVER, MerchantCreditCardType.Discover, MerchantDebitCardType.Discover, IconIds.VECTOR_DISCOVER_NETWORK, true),
                    (CARDTYPE.CARD_DINERS, MerchantCreditCardType.Diners, MerchantDebitCardType.Diners, IconIds.VECTOR_DINNERS, true),
                    (CARDTYPE.CARD_TROY, MerchantCreditCardType.Troy, MerchantDebitCardType.Troy, IconIds.VECTOR_CARD_TROY, true),
                    (CARDTYPE.CARD_EFTPOS, MerchantCreditCardType.EFTPOS, MerchantDebitCardType.EFTPOS, IconIds.VECTOR_CARD_EFTPOS, true)
                };

            RequestDlgData.CardBrandLogoList = new List<CardBrandLogoDisplayData>();

            foreach (var brand in brandsToCheck)
            {
                if (true)
                {
                    RequestDlgData.CardBrandLogoList.Add(new CardBrandLogoDisplayData
                    {
                        CardType = brand.Type,
                        IsSupported = true,
                        RateDisplay = "0.5%",
                        IconName = brand.IconName,
                        IsVector = brand.IsVector
                    });
                }
            }

            //RequestDlgData.CardLogo = new CardLogo();
            //RequestDlgData.CardLogo.fVisa = true;
            //RequestDlgData.CardLogo.fMasterCard = true;
            //RequestDlgData.CardLogo.fUnionPay = true;
            //RequestDlgData.CardLogo.fAmex = true;
            //RequestDlgData.CardLogo.fJCB = true;
            //RequestDlgData.CardLogo.fDiscover = true;
            //RequestDlgData.CardLogo.fDiners = true;
            //RequestDlgData.CardLogo.fTroy = true;

            switch (caseDialog)
            {
                case DialogCase.CASE1:

                    RequestDlgData.iFunctionButton = FunctionType.Purchase;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;
                    RequestDlgData.ErrorMessageId = StringIds.STRING_CANNOTREADCARD;

                    RequestDlgData.fAliPay = false;
                    RequestDlgData.fWePay = false;
                    RequestDlgData.fOtherPay = false;
                    RequestDlgData.fManualPay = false;

                    RequestDlgData.fShowInsertCardIcon = true;
                    RequestDlgData.fShowSwipeCardIcon = true;
                    RequestDlgData.fShowTapCardIcon = false;
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_PRESENT_INSERT_OR_SWIPE_CARD_UPCASE;
                    RequestDlgData.fShowCardAnimation = true;
                    //RequestDlgData.PresentCardAnimFileName = GlobalConstants.PRESENT_CARD_LOTTIE_INSERT_SWIPE;

                    RequestDlgData.FirstTenderType = new ButtonData()
                    {
                        Command = TransResponse.APPCOMMAND_ALI_PAY,
                        IconHorizontal = IconIds.ICON_ALIPAY_HORIZONTAL_LOGO,
                        Icon = IconIds.VECTOR_ALI_PAY,
                        Title = StringIds.STRING_ALIPAY
                    };

                    RequestDlgData.SecondTenderType = new ButtonData()
                    {
                        Command = TransResponse.APPCOMMAND_WE_PAY,
                        IconHorizontal = IconIds.ICON_WECHAT_HORIZONTAL_LOGO,
                        Icon = IconIds.VECTOR_WECHAT,
                        Title = StringIds.STRING_WECHAT_PAY
                    };

                    break;

                case DialogCase.CASE2:

                    RequestDlgData.iFunctionButton = FunctionType.PurchaseCash;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.fAliPay = true;
                    RequestDlgData.fWePay = false;
                    RequestDlgData.fOtherPay = false;
                    RequestDlgData.fManualPay = false;

                    RequestDlgData.fShowInsertCardIcon = true;
                    RequestDlgData.fShowTapCardIcon = true;
                    RequestDlgData.fShowSwipeCardIcon = false;
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTORTAPCARD;
                    RequestDlgData.fShowCardAnimation = true;
                    //RequestDlgData.PresentCardAnimFileName = GlobalConstants.PRESENT_CARD_LOTTIE_INSERT_TAP;

                    RequestDlgData.OtherPayment = new ButtonData()
                    {
                        Icon = IconIds.VECTOR_OTHER_PAYMENTS,
                        Title = StringIds.STRING_OTHER_PAYMENTS,
                    };

                    RequestDlgData.FirstTenderType = new ButtonData()
                    {
                        Command = GlobalResource.MANUAL_BUTTON,
                        Title = StringIds.STRING_MANUAL_ENTER,
                        CommandLang = StringIds.STRING_MANUAL_ENTER,
                        IconHorizontal = IconIds.ICON_MANUAL_TEXT,
                        Icon = IconIds.VECTOR_MANUAL_CARD
                    };

                    RequestDlgData.SecondTenderType = new ButtonData()
                    {
                        Command = TransResponse.APPCOMMAND_MULTI_TENDER_PAY,
                        IconHorizontal = IconIds.ICON_MULTI_TENDER_TEXT,
                        Icon = IconIds.VECTOR_MENU_MULTI_TENDER,
                        Title = StringIds.STRING_MULTI_TENDER,
                    };

                    break;

                case DialogCase.CASE3:

                    RequestDlgData.iFunctionButton = FunctionType.Cash;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = false;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.ErrorMessageId = StringIds.STRING_CANNOTREADCARD;

                    RequestDlgData.fAliPay = false;
                    RequestDlgData.fWePay = true;
                    RequestDlgData.fManualPay = false;
                    RequestDlgData.fOtherPay = false;

                    RequestDlgData.fShowInsertCardIcon = true;
                    RequestDlgData.fShowSwipeCardIcon = true;
                    RequestDlgData.fShowTapCardIcon = false;
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTORSWIPECARD;
                    RequestDlgData.fShowCardAnimation = true;
                    //RequestDlgData.PresentCardAnimFileName = GlobalConstants.PRESENT_CARD_LOTTIE_INSERT_SWIPE;

                    break;

                case DialogCase.CASE4:

                    RequestDlgData.iFunctionButton = FunctionType.Refund;
                    RequestDlgData.fMSR = false;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.fAliPay = true;
                    RequestDlgData.fWePay = true;
                    RequestDlgData.fManualPay = false;
                    RequestDlgData.fOtherPay = false;

                    RequestDlgData.fShowInsertCardIcon = true;
                    RequestDlgData.fShowTapCardIcon = false;
                    RequestDlgData.fShowSwipeCardIcon = false;
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTCARD;
                    RequestDlgData.fShowCardAnimation = true;
                    //RequestDlgData.PresentCardAnimFileName = GlobalConstants.PRESENT_CARD_LOTTIE_INSERT;

                    RequestDlgData.OtherPayment = new ButtonData()
                    {
                        Icon = IconIds.VECTOR_OTHER_PAYMENTS,
                        Title = StringIds.STRING_OTHER_PAYMENTS,
                    };

                    RequestDlgData.FirstTenderType = new ButtonData()
                    {
                        Command = GlobalResource.MSR_READER_ENABLED_BUTTON,
                        Title = true ? StringIds.STRING_SWIPE_OR_MANUAL : StringIds.STRING_SWIPECARD,
                        CommandLang = true ? StringIds.STRING_SWIPE_OR_MANUAL : StringIds.STRING_SWIPECARD,
                        Icon = IconIds.VECTOR_MANUAL_CARD,
                        IconHorizontal = true ? IconIds.ICON_SWIPE_OR_MANUAL_TEXT : IconIds.ICON_SWIPE_CARD_TEXT,
                    };

                    RequestDlgData.SecondTenderType = new ButtonData()
                    {
                        Command = GlobalResource.MSR_READER_ENABLED_BUTTON,
                        Title = false ? StringIds.STRING_SWIPE_OR_MANUAL : StringIds.STRING_SWIPECARD,
                        CommandLang = false ? StringIds.STRING_SWIPE_OR_MANUAL : StringIds.STRING_SWIPECARD,
                        Icon = IconIds.VECTOR_MANUAL_CARD,
                        IconHorizontal = false ? IconIds.ICON_SWIPE_OR_MANUAL_TEXT : IconIds.ICON_SWIPE_CARD_TEXT,
                    };

                    break;

                case DialogCase.CASE5:

                    RequestDlgData.iFunctionButton = FunctionType.PreAuth;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = false;
                    RequestDlgData.fRfid = false;

                    RequestDlgData.fAliPay = false;
                    RequestDlgData.fWePay = false;
                    RequestDlgData.fManualPay = true;
                    RequestDlgData.fOtherPay = true;

                    RequestDlgData.PresentCardSubTitleId = StringIds.STRING_OPEN_PREAUTH_UPCASE;

                    RequestDlgData.fShowTapCardIcon = true;
                    RequestDlgData.fShowSwipeCardIcon = true;
                    RequestDlgData.fShowInsertCardIcon = false;
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_TAPORSWIPECARD;
                    RequestDlgData.fShowCardAnimation = true;
                    //RequestDlgData.PresentCardAnimFileName = GlobalConstants.PRESENT_CARD_LOTTIE_SWIPE_TAP;

                    RequestDlgData.OtherPayment = new ButtonData()
                    {
                        Icon = IconIds.VECTOR_OTHER_PAYMENTS,
                        Title = StringIds.STRING_OTHER_PAYMENTS,
                    };

                    RequestDlgData.FirstTenderType = new ButtonData()
                    {
                        Command = TransResponse.APPCOMMAND_CENTRA_PAY,
                        IconHorizontal = IconIds.ICON_CENTRALPAY_TEXT,
                        Icon = IconIds.VECTOR_OTHERPAY_CENTRAPAY,
                        Title = StringIds.STRING_CENTRAPAY,
                    };

                    RequestDlgData.SecondTenderType = new ButtonData()
                    {
                        Command = TransResponse.APPCOMMAND_GIFT_CARD_PAY,
                        IconHorizontal = IconIds.ICON_EPAY_TEXT,
                        Icon = IconIds.ICON_EPAY_PRODUCTS,
                        Title = StringIds.STRING_EZIPAY_UPCASE,
                    };

                    break;

                case DialogCase.CASE6:

                    RequestDlgData.iFunctionButton = FunctionType.PurchaseCash;
                    RequestDlgData.fMSR = false;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = false;

                    RequestDlgData.fAliPay = true;
                    RequestDlgData.fWePay = false;
                    RequestDlgData.fManualPay = true;
                    RequestDlgData.fOtherPay = true;

                    RequestDlgData.fShowTapCardIcon = true;
                    RequestDlgData.fShowInsertCardIcon = false;
                    RequestDlgData.fShowSwipeCardIcon = false;
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_PLEASE_PRESENT_CARD_UPCASE;
                    RequestDlgData.fShowCardAnimation = true;
                    //RequestDlgData.PresentCardAnimFileName = GlobalConstants.PRESENT_CARD_LOTTIE_TAP;

                    RequestDlgData.OtherPayment = new ButtonData()
                    {
                        Icon = IconIds.VECTOR_OTHER_PAYMENTS,
                        Title = StringIds.STRING_OTHER_PAYMENTS,
                    };

                    RequestDlgData.FirstTenderType = new ButtonData()
                    {
                        Command = TransResponse.APPCOMMAND_ALI_PAY,
                        IconHorizontal = IconIds.ICON_ALIPAY_HORIZONTAL_LOGO,
                        Icon = IconIds.ICON_ALIPAY_WITH_BOTTOM_TEXT,
                        Title = string.Empty
                    };

                    break;

                case DialogCase.CASE7:

                    RequestDlgData.iFunctionButton = FunctionType.PurchaseCash;
                    RequestDlgData.fMSR = false;
                    RequestDlgData.fSmart = false;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.fAliPay = false;
                    RequestDlgData.fWePay = true;
                    RequestDlgData.fManualPay = true;
                    RequestDlgData.fOtherPay = true;

                    RequestDlgData.fShowSwipeCardIcon = true;
                    RequestDlgData.fShowInsertCardIcon = false;
                    RequestDlgData.fShowTapCardIcon = false;
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_SWIPECARD;
                    RequestDlgData.fShowCardAnimation = true;
                    //RequestDlgData.PresentCardAnimFileName = GlobalConstants.PRESENT_CARD_LOTTIE_SWIPE;

                    break;

                case DialogCase.CASE8:

                    RequestDlgData.iFunctionButton = FunctionType.CardStatusCheck;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.fAliPay = true;
                    RequestDlgData.fWePay = true;
                    RequestDlgData.fManualPay = true;
                    RequestDlgData.fOtherPay = true;

                    RequestDlgData.fShowSwipeCardIcon = true;
                    RequestDlgData.fShowTapCardIcon = true;
                    RequestDlgData.fShowInsertCardIcon = true;
                    RequestDlgData.PresentCardSubTitleId = StringIds.STRING_CARD_STATUS_CHECK_UPCASE;
                    RequestDlgData.fShowCardAnimation = true;
                    //RequestDlgData.PresentCardAnimFileName = GlobalConstants.PRESENT_CARD_LOTTIE_INSERT_SWIPE_TAP;

                    break;
            }

            var lszTitle = string.Empty;
            var totalTitleId = string.Empty;
            switch (RequestDlgData.iFunctionButton)
            {
                case FunctionType.Refund: lszTitle = StringIds.STRING_FUNCTIONTYPES_REFUND; totalTitleId = StringIds.STRING_FUNCTIONTYPES_REFUND; break;
                case FunctionType.Purchase: lszTitle = StringIds.STRING_PRESENTCARD_TITLE; totalTitleId = StringIds.STRING_PURCHASE; break;
                case FunctionType.PurchaseCash: lszTitle = StringIds.STRING_PRESENTCARD_TITLE; totalTitleId = StringIds.STRING_PURCHASE_AND_CASH; break;
                case FunctionType.Deposit: lszTitle = StringIds.STRING_FUNCTIONTYPES_DEPOSIT; totalTitleId = StringIds.STRING_DEPOSIT; break;
                case FunctionType.CardAuthentication: lszTitle = StringIds.STRING_FUNCTIONTYPES_CARDAUTHENTICATION; totalTitleId = StringIds.STRING_CARD_AUTH; break;
                case FunctionType.TestComm: lszTitle = StringIds.STRING_FUNCTIONTYPES_TESTCOMM; totalTitleId = StringIds.STRING_TESTCOMM; break;
                case FunctionType.CardStatusCheck: lszTitle = StringIds.STRING_FUNCTIONTYPES_CARDSTATUSCHECK; totalTitleId = StringIds.STRING_CARD_CHECK_OPTIONS; break;
                case FunctionType.PreAuth: lszTitle = StringIds.STRING_FUNCTIONTYPES_PREAUTH; totalTitleId = StringIds.STRING_PRE_AUTH; break;
                case FunctionType.CashOut: lszTitle = StringIds.STRING_CASHOUT; totalTitleId = StringIds.STRING_CASHOUT; break;
                case FunctionType.Void: lszTitle = StringIds.STRING_FUNCTIONTYPES_VOID; totalTitleId = StringIds.STRING_VOID; break;
                case FunctionType.Adjust: lszTitle = StringIds.STRING_FUNCTIONTYPES_ADJUST; totalTitleId = StringIds.STRING_ADJUST; break;
                    //case FunctionType.IncrementalAdjust: lszTitle = StringIds.STRING_FUNCTIONTYPES_INCREMENTALADJUST; totalTitleId = StringIds.STRING_INCREMENTAL_ADJUST; break;
            }

            RequestDlgData.szTotalTitle = totalTitleId;

            var menuItems = new List<MenuDlgData>()
            {
            };

            if (true)
            {
                menuItems.Add(new MenuDlgData()
                {
                    Command = TransResponse.APPCOMMAND_CENTRA_PAY,
                    TitleId = StringIds.STRING_CENTRAPAY,
                    IconName = IconIds.VECTOR_OTHERPAY_CENTRAPAY
                });
            }

            if (true)
            {
                menuItems.Add(new MenuDlgData()
                {
                    Command = TransResponse.APPCOMMAND_GIFT_CARD_PAY,
                    TitleId = "Ezipay",
                    IconName = IconIds.VECTOR_OTHERPAY_EZIPAY
                });
            }

            List<MerchantCreditCardsAccepted> _creditCardsAccepteds = new List<MerchantCreditCardsAccepted>();
            List<MerchantDebitCardsAccepted> _debitCardAccepteds = new List<MerchantDebitCardsAccepted>();

            DialogBuilder.Show(IShellDialog.REQUEST_CARD_DIALOG, StringIds.STRING_PAYMENT_METHODS, (iResult, args) =>
            {

            }, true, false, RequestDlgData, menuItems, _creditCardsAccepteds, _debitCardAccepteds);

            //var requestCardDialog = new RequestCardDialog(StringIds.STRING_PAYMENT_METHODS, (iResult, args) =>
            //{
            //}, RequestDlgData);

            ////comment out
            //var requestCardDialog = new AnimatedRequestCardDialog(StringIds.STRING_PAYMENT_METHODS, (iResult, args) =>
            //{
            //}, RequestDlgData);

            //requestCardDialog.DialogStyle = DialogStyle.FULLSCREEN;
            //requestCardDialog.Show(this);
#endif
        }

        private void ShowCusDisplayRequestCardDialog(DialogCase caseDialog)
        {
#if false
            var RequestDlgData = new RequestCardDlgData();
            var pInitProcessData = new ShellInitProcessData()
            {
                lAmount = 10000,
                lDiscount = 0,
                lDiscountPercent = 0,
                PaymentDonations = new PaymentDonations()
                {
                    lTotalDonations = 0,
                },
                lTipAmount = 0,
                lCashOut = 2000,
                lCashOutFee = 0,
                //lSurChargeFee = 0,
                //lSurChargePercent = 0,
                //lAccountSurChargeFee = 0,
                //lAccountSurChargePercent = 0,
                PaymentVouchers = new PaymentVouchers()
                {
                },
            };

            RequestDlgData.fNoPresentCard = false;
            //RequestDlgData.fShowCardFees = false;
            RequestDlgData.pInitProcessData = pInitProcessData;
            RequestDlgData.fMultiplePayments = false;
            RequestDlgData.fCanCancel = true;
            RequestDlgData.lTotal = pInitProcessData.lAmount
                                    + pInitProcessData.lTipAmount
                                    + pInitProcessData.lCashOut
                                    + (pInitProcessData.PaymentDonations != null ? pInitProcessData.PaymentDonations.lTotalDonations : 0)
                                    + (pInitProcessData.PaymentVouchers != null ? pInitProcessData.PaymentVouchers.lTotalVouchers : 0);

            RequestDlgData.PresentCardTitleId = StringIds.STRING_PRESENTCARD_TITLE;
            RequestDlgData.fAliPay = false;
            RequestDlgData.fWePay = false;
            RequestDlgData.IsEmulator = false;
            RequestDlgData.fShowMenu = false;
            RequestDlgData.fMultiTender = false;

            RequestDlgData.fVisa = true;
            RequestDlgData.fMasterCard = true;
            RequestDlgData.fDiners = true;
            RequestDlgData.fAmex = true;
            RequestDlgData.fJBC = true;
            RequestDlgData.fUnionPay = true;
            RequestDlgData.fTroy = true;
            RequestDlgData.fDiscover = true;

            switch (caseDialog)
            {
                case DialogCase.CASE1:

                    RequestDlgData.iFunctionButton = FunctionType.Purchase;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;
                    RequestDlgData.fManualPay = true;
                    RequestDlgData.ErrorMessageId = StringIds.STRING_CANNOTREADCARD;

                    break;

                case DialogCase.CASE2:

                    RequestDlgData.iFunctionButton = FunctionType.PurchaseCash;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = false;
                    RequestDlgData.fManualPay = false;

                    break;

                case DialogCase.CASE3:

                    RequestDlgData.iFunctionButton = FunctionType.Cash;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = false;
                    RequestDlgData.fRfid = true;
                    RequestDlgData.fManualPay = false;
                    RequestDlgData.ErrorMessageId = StringIds.STRING_CANNOTREADCARD;

                    break;

                case DialogCase.CASE4:

                    RequestDlgData.iFunctionButton = FunctionType.Refund;
                    RequestDlgData.fMSR = false;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;
                    RequestDlgData.fManualPay = true;

                    break;

                case DialogCase.CASE5:

                    RequestDlgData.iFunctionButton = FunctionType.PreAuth;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = false;
                    RequestDlgData.fRfid = false;
                    RequestDlgData.fManualPay = false;
                    RequestDlgData.PresentCardSubTitleId = StringIds.STRING_OPEN_PREAUTH_UPCASE;

                    break;

                case DialogCase.CASE6:

                    RequestDlgData.iFunctionButton = FunctionType.PurchaseCash;
                    RequestDlgData.fMSR = false;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = false;
                    RequestDlgData.fManualPay = true;

                    break;

                case DialogCase.CASE7:

                    RequestDlgData.iFunctionButton = FunctionType.PurchaseCash;
                    RequestDlgData.fMSR = false;
                    RequestDlgData.fSmart = false;
                    RequestDlgData.fRfid = true;
                    RequestDlgData.fManualPay = false;

                    break;

                case DialogCase.CASE8:

                    RequestDlgData.iFunctionButton = FunctionType.CardStatusCheck;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;
                    RequestDlgData.fManualPay = true;
                    RequestDlgData.PresentCardSubTitleId = StringIds.STRING_CARD_STATUS_CHECK_UPCASE;

                    break;
            }

            var lszTitle = string.Empty;
            var totalTitleId = string.Empty;
            switch (RequestDlgData.iFunctionButton)
            {
                case FunctionType.Refund: lszTitle = StringIds.STRING_FUNCTIONTYPES_REFUND; totalTitleId = StringIds.STRING_FUNCTIONTYPES_REFUND; break;
                case FunctionType.Purchase: lszTitle = StringIds.STRING_PRESENTCARD_TITLE; totalTitleId = StringIds.STRING_PURCHASE; break;
                case FunctionType.PurchaseCash: lszTitle = StringIds.STRING_PRESENTCARD_TITLE; totalTitleId = StringIds.STRING_PURCHASE_AND_CASH; break;
                case FunctionType.Deposit: lszTitle = StringIds.STRING_FUNCTIONTYPES_DEPOSIT; totalTitleId = StringIds.STRING_DEPOSIT; break;
                case FunctionType.CardAuthentication: lszTitle = StringIds.STRING_FUNCTIONTYPES_CARDAUTHENTICATION; totalTitleId = StringIds.STRING_CARD_AUTH; break;
                case FunctionType.TestComm: lszTitle = StringIds.STRING_FUNCTIONTYPES_TESTCOMM; totalTitleId = StringIds.STRING_TESTCOMM; break;
                case FunctionType.CardStatusCheck: lszTitle = StringIds.STRING_FUNCTIONTYPES_CARDSTATUSCHECK; totalTitleId = StringIds.STRING_CARD_CHECK_OPTIONS; break;
                case FunctionType.PreAuth: lszTitle = StringIds.STRING_FUNCTIONTYPES_PREAUTH; totalTitleId = StringIds.STRING_PRE_AUTH; break;
                case FunctionType.CashOut: lszTitle = StringIds.STRING_CASHOUT; totalTitleId = StringIds.STRING_CASHOUT; break;
                case FunctionType.Void: lszTitle = StringIds.STRING_FUNCTIONTYPES_VOID; totalTitleId = StringIds.STRING_VOID; break;
                case FunctionType.Adjust: lszTitle = StringIds.STRING_FUNCTIONTYPES_ADJUST; totalTitleId = StringIds.STRING_ADJUST; break;
                    //case FunctionType.IncrementalAdjust: lszTitle = StringIds.STRING_FUNCTIONTYPES_INCREMENTALADJUST; totalTitleId = StringIds.STRING_INCREMENTAL_ADJUST; break;
            }

            RequestDlgData.szTotalTitle = totalTitleId;

            if (RequestDlgData.fSmart && RequestDlgData.fMSR && RequestDlgData.fRfid)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_INSERT_SWIPE_TAP_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_PRESENT_INSERT_OR_SWIPE_CARD_UPCASE;
            }
            else if (RequestDlgData.fSmart && RequestDlgData.fRfid)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_INSERT_TAP_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTORTAPCARD;
            }
            else if (RequestDlgData.fSmart && RequestDlgData.fMSR)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_INSERT_SWIPE_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTORSWIPECARD;
            }
            else if (RequestDlgData.fSmart)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_INSERT_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTCARD;
            }
            else if (RequestDlgData.fMSR && RequestDlgData.fRfid)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_SWIPE_TAP_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_TAPORSWIPECARD;
            }
            else if (RequestDlgData.fRfid)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_TAP_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_PLEASE_PRESENT_CARD_UPCASE;
            }
            else
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_SWIPE_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_SWIPECARD;
            }

            var requestCardDialog = new CustomerDisplayRequestCardDialog(StringIds.STRING_PAYMENT_METHODS, (iResult, args) =>
            {
            }, RequestDlgData);

            requestCardDialog.DialogStyle = DialogStyle.FULLSCREEN;
            requestCardDialog.Show(this);
#endif
        }

        private void ShowDynamicOptionDialog(DialogCase caseDialog)
        {
#if true
            var generalType = new List<GenericType>();

            var item1 = new GenericType();
            var item2 = new GenericType();
            var item3 = new GenericType();

            int bottomButtonId = -1;
            string bottomButtonStringId = string.Empty;

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    item1.Id = AccountType.ACCOUNT_TYPE_CHEQUE;
                    item1.Icon = IconIds.VECTOR_CHEQUE;
                    item1.lszText = StringIds.STRING_ACCOUNTTYPECHEQUE;
                    generalType.Add(item1);

                    item2.Id = AccountType.ACCOUNT_TYPE_SAVINGS;
                    item2.Icon = IconIds.VECTOR_SAVINGS;
                    item2.lszText = StringIds.STRING_ACCOUNTTYPESAVINGS;
                    generalType.Add(item2);

                    item3.Id = AccountType.ACCOUNT_TYPE_CREDIT;
                    item3.Icon = IconIds.VECTOR_CREDIT;
                    item3.lszText = StringIds.STRING_ACCOUNTTYPECREDITCARD;
                    generalType.Add(item3);

                    bottomButtonId = GlobalResource.CANCEL_BUTTON;
                    bottomButtonStringId = StringIds.STRING_CANCEL;
                    break;
                case DialogCase.CASE2:

                    item1.Id = AccountType.ACCOUNT_TYPE_CHEQUE;
                    item1.Icon = IconIds.VECTOR_CHEQUE;
                    item1.lszText = StringIds.STRING_ACCOUNTTYPECHEQUE;
                    generalType.Add(item1);

                    item2.Id = AccountType.ACCOUNT_TYPE_SAVINGS;
                    item2.Icon = IconIds.VECTOR_SAVINGS;
                    item2.lszText = StringIds.STRING_ACCOUNTTYPESAVINGS;
                    generalType.Add(item2);
                    bottomButtonId = GlobalResource.CANCEL_BUTTON;
                    bottomButtonStringId = StringIds.STRING_CANCEL;
                    break;

                case DialogCase.CASE3:

                    item1.Id = AccountType.ACCOUNT_TYPE_CHEQUE;
                    item1.Icon = IconIds.VECTOR_CHEQUE;
                    item1.lszText = StringIds.STRING_ACCOUNTTYPECHEQUE;
                    generalType.Add(item1);
                    bottomButtonId = GlobalResource.CANCEL_BUTTON;
                    bottomButtonStringId = StringIds.STRING_CANCEL;
                    break;

                case DialogCase.CASE4:
                    item1.Id = AccountType.ACCOUNT_TYPE_CHEQUE;
                    item1.Icon = IconIds.VECTOR_CHEQUE;
                    item1.lszText = StringIds.STRING_ACCOUNTTYPECHEQUE;
                    generalType.Add(item1);

                    item2.Id = AccountType.ACCOUNT_TYPE_SAVINGS;
                    item2.Icon = IconIds.VECTOR_SAVINGS;
                    item2.lszText = StringIds.STRING_ACCOUNTTYPESAVINGS;
                    generalType.Add(item2);

                    item3.Id = AccountType.ACCOUNT_TYPE_CREDIT;
                    item3.Icon = IconIds.VECTOR_CREDIT;
                    item3.lszText = StringIds.STRING_ACCOUNTTYPECREDITCARD;
                    generalType.Add(item3);
                    break;

                case DialogCase.CASE5:

                    item1.Id = AccountType.ACCOUNT_TYPE_CHEQUE;
                    item1.Icon = IconIds.VECTOR_CHEQUE;
                    item1.lszText = StringIds.STRING_ACCOUNTTYPECHEQUE;
                    generalType.Add(item1);

                    item2.Id = AccountType.ACCOUNT_TYPE_SAVINGS;
                    item2.Icon = IconIds.VECTOR_SAVINGS;
                    item2.lszText = StringIds.STRING_ACCOUNTTYPESAVINGS;
                    generalType.Add(item2);
                    break;

                case DialogCase.CASE6:

                    item1.Id = AccountType.ACCOUNT_TYPE_CHEQUE;
                    item1.Icon = IconIds.VECTOR_CHEQUE;
                    item1.lszText = StringIds.STRING_ACCOUNTTYPECHEQUE;
                    generalType.Add(item1);
                    break;

                default:
                    break;
            }

            //ACCOUNT SELECTION CHQ / SAV / CRD is the normal account selection order in NZ
            var sortedGeneralType = generalType.OrderBy(p => p.Id == AccountType.ACCOUNT_TYPE_CHEQUE ? 0 : p.Id == AccountType.ACCOUNT_TYPE_SAVINGS ? 1 : 2).ToList();

            var dynamicOptionDialog = new CloudBanking.UI.DynamicOptionDialog(StringIds.STRING_ACCOUNT_TYPES, null, sortedGeneralType, bottomButtonId, bottomButtonStringId, true);
            dynamicOptionDialog.DialogStyle = DialogStyle.FULLSCREEN;
            dynamicOptionDialog.Show(this);
#endif
        }

        private void ShowMessageDialogShell(DialogCase caseDialog)
        {
            MessageType messageData = new MessageType();

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    messageData.idImg = GlobalResource.MB_ICONDECLINED_BMP;
                    ApplicationFlow.CustomStringMessageBox(true, StringIds.STRING_PRINT_PENDING_HOSPITALITY, StringIds.STRING_REPORT_PRINTED_FAILED, false, GlobalResource.MB_OK, ref messageData);
                    break;

                case DialogCase.CASE2:
                    messageData.idImg = GlobalResource.MB_ICONAPPROVAL_BMP;
                    ApplicationFlow.CustomStringMessageBox(true, StringIds.STRING_PRINT_PENDING_HOSPITALITY, StringIds.STRING_REPORT_PRINTED_SUCCESSFULLY, false, GlobalResource.MB_OK, ref messageData);
                    break;

                case DialogCase.CASE3:
                    ApplicationFlow.CustomStringMessageBox(true, StringIds.STRING_WARNING_TITLE, StringIds.STRING_PROCESSORNOTFOUND, false, GlobalResource.MB_OK, ref messageData);
                    break;

                case DialogCase.CASE4:
                    messageData.idImg = GlobalResource.MB_ICONAPPROVAL_BMP;
                    ApplicationFlow.CustomStringMessageBox(true, StringIds.STRING_PRINTPENDING, StringIds.STRING_REPORT_PRINTED_SUCCESSFULLY, false, GlobalResource.MB_OK, ref messageData);
                    break;

                case DialogCase.CASE5:
                    messageData.idImg = GlobalResource.MB_ICONDECLINED_BMP;
                    ApplicationFlow.CustomStringMessageBox(true, StringIds.STRING_ERROR_TITLE, StringIds.STRING_CARDREADERROR, false, GlobalResource.MB_OK, ref messageData);
                    break;

                case DialogCase.CASE6:
                    messageData.idImg = GlobalResource.MB_ICONDECLINED_BMP;
                    messageData.SubMessage = StringIds.STRING_PLEASE_TRY_AGAIN;
                    messageData.IsSubActualText = false;
                    ApplicationFlow.CustomStringMessageBox(true, StringIds.STRING_RKI, StringIds.STRING_RKI_INITIALISATION_FAILED, false, GlobalResource.MB_RETRYCANCEL, ref messageData);
                    break;

                case DialogCase.CASE7:
                    messageData.idImg = GlobalResource.MB_ICONAPPROVAL_BMP;
                    ApplicationFlow.CustomStringMessageBox(true, StringIds.STRING_LOGON, StringIds.STRING_LOGON_SUCCESSFUL_UPCASE, false, GlobalResource.MB_OK, ref messageData);
                    break;

                case DialogCase.CASE8:
                    ApplicationFlow.CustomStringMessageBox(true, StringIds.STRING_WARNING_TITLE, StringIds.STRING_PROCESSORNOTFOUND, false, GlobalResource.MB_OK, ref messageData);
                    break;
            }
        }

        private void ShowMessageDialogDroid(DialogCase caseDialog)
        {
#if true
            MessageType messageData = new MessageType();
            long lBalance = 13800;
            string mainTitle, mainResult, secondaryRes;

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    mainTitle = StringIds.STRING_BALANCE_ENQUIRY;
                    mainResult = string.Empty;

                    mainResult = StringIds.STRING_APPROVED;

                    secondaryRes = StringIds.STRING_PRINTMERCHANTRECEIPT;

                    //ApplicationBaseFlow.CustomStringMessageBox(true, mainTitle, mainResult, false,
                    //    GlobalResource.MB_OKCANCEL, GlobalResource.MB_ICONAPPROVAL_BMP,
                    //    bottomWarningId: secondaryRes, fThirdActualText: false,
                    //    aboveMsg: mainTitle,
                    //    subMsg: lBalance.ToFormatLocalCurrencyAmount(),
                    //    textLeftButton: StringIds.STRING_NO_RECEIPT,
                    //    textRightButton: StringIds.STRING_PRINT_RECEIPT);

                    messageData.idImg = GlobalResource.MB_ICONDECLINED_BMP;
                    messageData.BottomWarningId = StringIds.STRING_PRINT_MERCHANT_COPY;
                    ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_ERROR, StringIds.STRING_ERRORDATA, false, GlobalResource.MB_OK, ref messageData);
                    break;

                case DialogCase.CASE2:

                    mainTitle = StringIds.STRING_BALANCE_ENQUIRY;
                    mainResult = StringIds.STRING_DECLINED;

                    ApplicationBaseFlow.CustomStringMessageBox(true, mainTitle, mainResult, false,
                        GlobalResource.MB_OK, GlobalResource.MB_ICONDECLINED_BMP,
                        aboveMsg: mainTitle);

                    //messageData.idImg = GlobalResource.MB_ICON_SIGNATURE_RESULT;
                    //ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_MESSAGE, StringIds.STRING_SIGNATUREACCEPTED, false, GlobalResource.MB_OK, ref messageData);
                    break;

                case DialogCase.CASE3:
                    messageData.idImg = GlobalResource.ICON_SHIFT_STARTED;
                    ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_SHIFT, StringIds.STRING_SHIFTHASALREADYSTARTED, false, GlobalResource.MB_OK, ref messageData);
                    break;

                case DialogCase.CASE4:
                    messageData = new MessageType();
                    messageData.idImg = GlobalResource.MB_ICONDECLINED_BMP;
                    messageData.IsShowBackBtn = true;
                    messageData.IsShowCancelBtn = false;
                    messageData.SubMessage = StringIds.STRING_NO_TICKET_FOUND;
                    messageData.IsSubActualText = false;
                    ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_LINK_OPEN_TAB, StringIds.STRING_NO_OPEN_TAB_FOUND_UPCASE, false, GlobalResource.MB_RETRYCANCEL, ref messageData);
                    break;

                case DialogCase.CASE5:
                    messageData = new MessageType();
                    messageData.idImg = GlobalResource.MB_ICONAPPROVAL_BMP;
                    messageData.SubMessage = StringIds.STRING_ACCESS_CODE_HAS_BEEN_VALIDATED;
                    //messageData.strSubMessageColor = GlobalConstants.STRING_PRIMARY_COLOR;
                    ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_ACCESSCODE, StringIds.STRING_CONNECTION_SUCCESSFULL, false, GlobalResource.MB_OK, ref messageData);
                    break;

                case DialogCase.CASE6:
                    messageData.idImg = GlobalResource.MB_ICONAPPROVAL_BMP;
                    ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_PRINT_PENDING_HOSPITALITY, StringIds.STRING_REPORT_PRINTED_SUCCESSFULLY, false, GlobalResource.MB_OK, ref messageData);
                    break;

                case DialogCase.CASE7:
                    messageData = new MessageType();
                    messageData.idImg = GlobalResource.MB_ICONDECLINED_BMP;
                    messageData.IsShowBackBtn = true;
                    messageData.IsShowCancelBtn = false;
                    messageData.SubMessage = StringIds.STRING_NO_TICKET_FOUND;
                    messageData.IsSubActualText = false;
                    ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_LINK_OPEN_TAB, StringIds.STRING_NO_OPEN_TAB_FOUND_UPCASE, false, GlobalResource.MB_RETRYCANCEL, ref messageData);
                    break;

                case DialogCase.CASE8:
                    messageData = new MessageType();
                    messageData.idImg = GlobalResource.ICON_SHIFT_STARTED;
                    ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_SHIFT, StringIds.STRING_SHIFTHASALREADYSTARTED, false, GlobalResource.MB_OK, ref messageData);
                    break;
            }
#endif
        }


        private void ShowEOVProcessingDialog()
        {
            //var pProcessingData = new ProcessingData();

            //pProcessingData.Processed = 3;
            //pProcessingData.cPending = 17;

            //var enterPinDialog = new EOVProcessingDialog("", null, pProcessingData);
            //enterPinDialog.DialogStyle = DialogStyle.FULLSCREEN;
            //enterPinDialog.Show(this);
        }

        private void ShowPresentCardErrorDlg(DialogCase caseDialog)
        {
            PresentCardErrorDlgData DlgData = new PresentCardErrorDlgData();

            string IdSecondText = string.Empty;

            DlgData.plszTitle = StringIds.STRING_PRESENTCARD_TITLE;

            DlgData.fCardInserted = false;

            DlgData.fShowRetry = false;

            bool fShowRetry = DlgData.fShowRetry;

            bool fShowError = true;

            switch (caseDialog)
            {
                case DialogCase.CASE1:

                    DlgData.szMessageId = StringIds.STRING_CANNOTREADCARD;
                    fShowRetry = true;
                    break;

                case DialogCase.CASE2:

                    DlgData.szMessageId = StringIds.STRING_CANNOTREADCARD;
                    IdSecondText = StringIds.STRING_PLEASEREMOVECARD;
                    fShowRetry = false;
                    break;
            }

            DlgData.szSecondMessageId = IdSecondText;

            DlgData.fShowRetry = fShowRetry;

            int result = 0;

            if (DlgData.fCardInserted && IdSecondText == string.Empty)
            {
                IdSecondText = StringIds.STRING_PLEASEREMOVECARD;

                DlgData.fHide = true;
            }

            var messageDialog = new PresentCardErrorDialog(StringIds.STRING_TRANSACTION, null, DlgData);
            messageDialog.DialogStyle = DialogStyle.FULLSCREEN;
            messageDialog.Show(this);
        }

        private void ShowEnterPinDialog(DialogCase caseDialog)
        {
            GetPinNumberDlgData data = new GetPinNumberDlgData();

            long lTotal = 12000;

            data.lAmount = lTotal;

            data.fShowBackButton = true;

            switch (caseDialog)
            {
                case DialogCase.CASE1:

                    data.AccountType = AccountType.ACCOUNT_TYPE_CREDIT;
                    data.IsEmulator = false;
                    data.fPinByPass = false;
                    break;

                case DialogCase.CASE2:

                    data.AccountType = AccountType.ACCOUNT_TYPE_SAVINGS;
                    data.IsEmulator = false;
                    data.fPinByPass = true;
                    break;

                case DialogCase.CASE3:

                    data.AccountType = AccountType.ACCOUNT_TYPE_UNKNOWN;
                    data.IsEmulator = true;
                    data.fPinByPass = false;
                    break;

                case DialogCase.CASE4:

                    data.AccountType = AccountType.ACCOUNT_TYPE_CHEQUE;
                    data.IsEmulator = true;
                    data.fPinByPass = true;
                    break;
            }

            //var enterPinDialog = new EnterPinDialog(StringIds.STRING_ENTERPIN, null, data);
            //enterPinDialog.DialogStyle = DialogStyle.FULLSCREEN;
            //enterPinDialog.Show(this);

            DialogBuilder.Show(IShellDialog.ENTER_PIN_DIALOG, StringIds.STRING_ENTERPIN, (iResult, args) =>
            {

            }, true, false, data);
        }

        private void ShowProcessMessageDialog(DialogCase caseDialog)
        {
#if true
            var pProcessingData = new ProcessingData();

            pProcessingData.fAutoClose = true;
            string cancelBtnTitleId = "";

            pProcessingData.AnimationFilePath = Path.Combine(FileService.GetPersonFolder(GlobalConstants.FOLDER_LOTTIE_ANIMATIONS), Path.GetFileName(GlobalConstants.LOADING_LOTTIE_ANIMATION));

            if (File.Exists(pProcessingData.AnimationFilePath))
            {
                Console.WriteLine("Da thay file!!");
            }
            else
            {
                Console.WriteLine("Khong thay file!!");
            }

            pProcessingData.HeaderTitleId = StringIds.STRING_GIFT_CARD;

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    pProcessingData.hTextTitle = "";
                    pProcessingData.hTextOne = Localize.GetString(StringIds.STRING_EMV_PROCESSINGNOW);
                    pProcessingData.hTextTwo = "";
                    pProcessingData.hTextThree = "";
                    pProcessingData.cancelText = StringIds.STRING_CANCEL;
                    break;

                case DialogCase.CASE2:

                    pProcessingData.hTextTitle = Localize.GetString(StringIds.STRING_EMAIL_RECEIPT);
                    pProcessingData.hTextOne = Localize.GetString(StringIds.STRING_EMV_PROCESSINGNOW);
                    pProcessingData.hTextTwo = "";
                    pProcessingData.hTextThree = Localize.GetString(StringIds.STRING_EMV_LEAVECARDINSERTED);
                    pProcessingData.cancelText = StringIds.STRING_CANCEL;
                    break;

                case DialogCase.CASE3:

                    pProcessingData.hTextTitle = Localize.GetString(StringIds.STRING_EMAIL_RECEIPT);
                    pProcessingData.hTextOne = Localize.GetString(StringIds.STRING_EMV_PROCESSINGNOW);
                    pProcessingData.hTextTwo = Localize.GetString(StringIds.STRING_EMV_TERMINALACTIONANALYSIS);
                    pProcessingData.hTextThree = Localize.GetString(StringIds.STRING_EMV_LEAVECARDINSERTED);
                    pProcessingData.cancelText = StringIds.STRING_CANCEL;
                    break;

                case DialogCase.CASE4:

                    pProcessingData.hTextTitle = Localize.GetString(StringIds.STRING_EMAIL_RECEIPT);
                    pProcessingData.hTextOne = Localize.GetString(StringIds.STRING_EMV_PROCESSINGNOW);
                    pProcessingData.hTextTwo = Localize.GetString(StringIds.STRING_EMV_TERMINALACTIONANALYSIS);
                    pProcessingData.hTextThree = Localize.GetString(StringIds.STRING_EMV_LEAVECARDINSERTED);
                    cancelBtnTitleId = StringIds.STRING_TEMPORARILY_HALT_TRANSMISSION;
                    break;
            }

            var enterPinDialog = new ProcessMessageDialog(StringIds.STRING_PROCESSING_TITLE, null, pProcessingData, 0);
            enterPinDialog.DialogStyle = DialogStyle.FULLSCREEN;
            enterPinDialog.Show(this);
#endif
        }

        private void ShowEntryCardNumberDialog()
        {
#if true
            var entryDlgData = new EntryCardNumberDlgData();

            entryDlgData.fShowExpiry = true;

            entryDlgData.fNonCreditCards = false;

            entryDlgData.fOffline = false;

            entryDlgData.fShowTokenFlag = false;

            entryDlgData.szPAN = "";

            entryDlgData.fAnyProcessorsUsingTokens = false;

            entryDlgData.fShowBackButton = true;

            //entryDlgData.fAlphaNumKeyboard = false;

            var entryCardNumberDialog = new ShellUI.EntryCardNumberDialog(StringIds.STRING_MANUAL_PAY, null, entryDlgData);
            entryCardNumberDialog.DialogStyle = DialogStyle.FULLSCREEN;
            entryCardNumberDialog.Show(this);
#endif
        }

        private void ShowEntryExpiryDateDialog()
        {
            var entryDlgData = new EntryCardNumberDlgData();

            entryDlgData.fShowExpiry = true;

            entryDlgData.fNonCreditCards = false;

            entryDlgData.fOffline = false;

            entryDlgData.fShowTokenFlag = false;

            entryDlgData.szPAN = "";

            entryDlgData.fAnyProcessorsUsingTokens = false;

            entryDlgData.fShowBackButton = true;

            entryDlgData.szExpiry = "";

            var entryExpiryDateDialog = new ShellUI.EntryExpiryDateDialog(StringIds.STRING_EXPIRYDATE, null, entryDlgData);
            entryExpiryDateDialog.DialogStyle = DialogStyle.FULLSCREEN;
            entryExpiryDateDialog.Show(this);
        }

        private void ShowEntryCVVDialog()
        {
            var entrySecurityData = new EntryCVVDlgData()
            {
                fCardHolderStatesCVVnotOnCard = true,
                fCVVUnreadable = true,
                fFullSecurity = true,
                fHideNotPresent = true,
                fMotoCVVEntryBypassAllowed = true,
                iCardType = (ushort)CARDTYPE.CARD_AMEX,
                szCVV = "123"
            };


            var entryCVVDialog = new ShellUI.EntryCVVDialog(StringIds.STRING_CSC_CODE, null, entrySecurityData);
            entryCVVDialog.DialogStyle = DialogStyle.FULLSCREEN;
            entryCVVDialog.Show(this);
        }

        private void ShowStandardSetupDialog()
        {
            var noCVVStatusDlgData = new StandardSetupDialogModel()
            {
                OkBtnTitleId = StringIds.STRING_SELECT,
                OKBtnCommandId = GlobalResource.OK_BUTTON,
                Items = new List<BaseEditModel>()
                    {
                        new RadioEditModel()
                        {
                            GroupName = "NoCVV",
                            TitleId = StringIds.STRING_CVV_NOT_PRESENT,
                            Identifier = GlobalResource.NOT_PRESENT,
                            Value = false
                        },
                        new RadioEditModel()
                        {
                            GroupName = "NoCVV",
                            TitleId = StringIds.STRING_CVV_UNREADABLE,
                            Identifier = GlobalResource.CVV_UNREADABLE,
                            Value = false
                        },
                        new RadioEditModel()
                        {
                            GroupName = "NoCVV",
                            TitleId = StringIds.STRING_NO_CVV_ON_CARD,
                            Identifier = GlobalResource.NO_CVV_ON_CARD,
                            Value = false
                        }
                    }
            };

            var standardSetupDialog = new ShellUI.StandardSetupDialog(StringIds.STRING_NO_CVV, null, noCVVStatusDlgData);
            standardSetupDialog.DialogStyle = DialogStyle.FULLSCREEN;
            standardSetupDialog.Show(this);
        }

        private void ShowCancelPreAuthConfirmDialog()
        {
#if true
            var data = new PreAuthConfirmDlgData()
            {
                lAmount = 488,
                AuthCode = "287635",
                CardType = string.Format("{0} {1}", Localize.GetString(StringIds.STRING_CARDTYPE_VISA), Localize.GetString(StringIds.STRING_CREDIT)),
                TopTitle = Localize.GetString(StringIds.STRING_EXTEND_PRE_AUTH_UPCASE),
                Message = Localize.GetString(StringIds.STRING_DO_YOU_WANT_TO_EXTEND_PRE_AUTH_28_DAYS),
                IconId = IconIds.VECTOR_EXTEND_PREAUTH_WITHOUT_BG,
                LeftButtonTitleId = StringIds.STRING_CANCEL,
                RightButtonTitleId = StringIds.STRING_EXTEND_PRE_AUTH
            };
            
            DialogBuilder.Show(IPayDialog.PREAUTH_CANCEL_CONFIRM_DIALOG, StringIds.STRING_CANCEL_PRE_AUTH, (iResult, args) =>
            {
                //CancelPreAuthConfirmDialog
            }, true, false, data);
#endif
        }

        private void ShowMainDialog()
        {
            var dialog = new MainDialog(StringIds.STRING_STARTAPP, null, 0);
            dialog.DialogStyle = DialogStyle.FULLSCREEN;
            dialog.Show(this);
        }

        private void ShowSelectMoto()
        {
#if true
            var generalType = new List<GenericType>();

            generalType.Add(new GenericType()
            {
                Icon = IconIds.VECTOR_MOTO_PURCHASE,
                lszText = StringIds.STRING_MOTO_OPTION_PURCHASE,
                Id = GlobalResource.FNC_SALE_BUTTON,
            });

            generalType.Add(new GenericType()
            {
                Icon = IconIds.VECTOR_MOTO_PURCHASE,
                lszText = StringIds.STRING_MOTO_PURCHASE_REFUND,
                Id = GlobalResource.FNC_PURCHASE_REFUND_BUTTON,
            });

            generalType.Add(new GenericType()
            {
                Icon = IconIds.VECTOR_MOTO_REFUND,
                lszText = StringIds.STRING_MOTO_OPTION_REFUND_CREDIT,
                Id = GlobalResource.FNC_REFUND_BUTTON,
            });

            generalType.Add(new GenericType()
            {
                Icon = IconIds.VECTOR_MOTO_PREAUTH,
                lszText = StringIds.STRING_MOTO_OPTION_PRE_AUTH,
                Id = GlobalResource.FNC_PREAUTH_BUTTON,
            });

            DialogBuilder.Show(IPayDialog.MOTO_OPTIONS_DIALOG, StringIds.STRING_MOTO_TRANSACTIONS, (iResult, args) =>
            {
                
            }, true, false, generalType);

#endif
        }

        private void ShowSelectDate()
        {
#if true
            ////hardcode dialog here
            var generalType = new List<GenericType>()
            {
                new GenericType()
                {
                        Icon = IconIds.VECTOR_CURRENT_SETTLEMENT_DATE,
                        lszText =  StringIds.STRING_CURRENT_SETTLEMENT_DATE,
                        //Id = GlobalResource.CURRENT_BUTTON,
                },
                new GenericType()
                {
                        Icon = IconIds.VECTOR_OTHER_DATE,
                        lszText =  StringIds.STRING_OTHER_DATE,
                        //Id = GlobalResource.OTHER_BUTTON,
                },
            };

            var dialog3 = new DynamicOptionDialog(StringIds.STRING_SETTLEMENT_INQUIRY, null, generalType, GlobalResource.CANCEL_SUB_FLOW, StringIds.STRING_CANCEL);
            dialog3.DialogStyle = DialogStyle.FULLSCREEN;
            dialog3.Show(this);
#endif
        }


        private void ShowSettlementOptions()
        {
#if true
            var generalType = new List<GenericType>
            {
                new GenericType()
                {
                    Icon = IconIds.VECTOR_SETTLEMENT_INQUIRY,
                    lszText = StringIds.STRING_SETTLEMENT_INQUIRY,
                    Id = GlobalResource.SETTLEMENT_ENQUIRY_BUTTON,
                },
                new GenericType()
                {
                    Icon = IconIds.VECTOR_SETTLEMENT_CUTOVER,
                    lszText = StringIds.STRING_SETTLEMENT_CUTOVER,
                    Id = GlobalResource.SETTLEMENT_CUTOVER_BUTTON,
                }
            };

            DialogBuilder.Show(IPayDialog.SETTLEMMENT_OPTION_DIALOG, StringIds.STRING_GATEWAY_FUNCTION_SETTLEMENT, (iResult, args) =>
            {

            }, true, false, generalType);
#endif
        }

        private void ShowReprintOptions()
        {
#if true
            var generalType = new List<GenericType>()
            {
                new GenericType()
                {
                        Icon = IconIds.VECTOR_LAST_RECEIPT,
                        lszText =  StringIds.STRING_LAST_RECEIPT,
                        Id = GlobalResource.REPRINTLAST_BUTTON,
                },
                new GenericType()
                {
                        Icon = IconIds.VECTOR_FIND_RECEIPT,
                        lszText =  StringIds.STRING_FIND_RECEIPT,
                        Id = GlobalResource.REPRINTFIND_BUTTON,
                },
            };

            DialogBuilder.Show(IPayDialog.REPRINT_OPTION_DIAL0G, StringIds.STRING_REPRINT_TITLE, (iResult, args) =>
            {
              
            }, true, false, generalType);
#endif
        }

        private void ShowPreAuthEnterAmountDialog(DialogCase caseDialog)
        {
#if true
            long amount = 10000;

            bool fReferenceEnable = false;

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    fReferenceEnable = true;
                    break;
                case DialogCase.CASE2:
                    fReferenceEnable = false;
                    break;
            }

            GetAmountDlgData data = new GetAmountDlgData()
            {
                plAmount = 13800,
                fShowReference = fReferenceEnable,
                EntryAmountTitleId = StringIds.STRING_PRE_AUTH_AMOUNT
            };

            //DialogBuilder.Show(IPayDialog.PREAUTH_ENTER_AMOUNT_DIALOG, StringIds.STRING_PRE_AUTH, (result, args) =>
            //{
            //}, true, false, data);

            //for develop/worldline/wl/1.2
            DialogBuilder.Show(IPayDialog.PREAUTH_ENTER_AMOUNT_DIALOG, StringIds.STRING_PRE_AUTH, (result, args) =>
            {
            }, true, false, amount, true);
#endif
        }

        private void ShowSettlementGetDateDialog()
        {
            InitProcessData pInitProcessData = new InitProcessData();
            var dateFormat = GlobalConstants.FORMAT_DATE_DD_MM_YYYY;

            var dialog = new SettlementGetDateDialog(StringIds.STRING_ENTER_SETTLEMENT_DATE, null, pInitProcessData, dateFormat);
            dialog.DialogStyle = DialogStyle.FULLSCREEN;
            dialog.Show(this);
        }


        private void ShowSearchOptions()
        {
            FunctionType functionType = FunctionType.PreAuthComplete;
            bool isReferenceDisabled = false;
            string IdDlgTitle = string.Empty;

            TransactionFindModel findModel = new TransactionFindModel()
            {
                Amount = 1000,
                IsExactAmount = false,
                Last4Digit = "1234",
                AuthCode = "5678",
                STAN = "224466"
            };

            FindPurchaseOptionDlgData dlgData = new FindPurchaseOptionDlgData();
            dlgData.fQrCode = true;
            dlgData.fCardSearch = true;
            dlgData.fShowCardSearch = true;
            dlgData.fAdvancedSearch = true;
            dlgData.fViewList = true;
            dlgData.fManualFinalCompletion = true;
            dlgData.ProcessorName = "Worldline";
            dlgData.IsShowTopTitle = true;
            dlgData.ProcessorLogo = IconIds.VECTOR_OTHERPAY_CENTRAPAY;

            dlgData.Items.Add(new InputAmountEditModel()
            {
                TitleId = StringIds.STRING_AMOUNT,
                PropertyName = nameof(TransactionFindModel.Amount),
                Value = findModel.Amount,
                SpanSize = 1
            });

            dlgData.Items.Add(new SwitcherEditModel()
            {
                TitleId = StringIds.STRING_EXACT_AMOUNT,
                PropertyName = nameof(TransactionFindModel.IsExactAmount),
                Value = findModel.IsExactAmount,
                SpanSize = 1
            });


            var endCardNumb = new InputNumberFixedKeyboardEditModel()
            {
                TitleId = StringIds.STRING_LAST_FOUR_DIGITS,
                Value = findModel.Last4Digit,
                MaxLength = 4,
                PropertyName = nameof(TransactionFindModel.Last4Digit),
                SpanSize = 1
            };

            var authCodeModel = new InputNumberAndTextFixedKeyboardEditModel()
            {
                TitleId = StringIds.STRING_AUTHCODE,
                Value = findModel.AuthCode,
                IsEnabled = true,
                PropertyName = nameof(TransactionFindModel.AuthCode),
                SpanSize = 1
            };

            var stanModel = new InputNumberFixedKeyboardEditModel()
            {
                TitleId = StringIds.STRING_STAN,
                Value = findModel.STAN,
                IsEnabled = true,
                PropertyName = nameof(TransactionFindModel.STAN),
                SpanSize = 1
            };

            dlgData.Items.Add(endCardNumb);
            dlgData.Items.Add(authCodeModel);
            dlgData.Items.Add(stanModel);

            switch (functionType)
            {
                case FunctionType.Refund:

                    IdDlgTitle = StringIds.STRING_REFUND_PURCHASE;

                    dlgData.TopTitleId = StringIds.STRING_FIND_PURCHASE_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_FIND_PURCHASE;

                    break;

                case FunctionType.PreAuthComplete:
                case FunctionType.PreAuthIncrement:
                case FunctionType.PreAuthPartial:
                case FunctionType.PreAuthCancel:
                case FunctionType.PreAuthDelayedCompletion:

                    IdDlgTitle = StringIds.STRING_FINAL_COMPLETION;

                    dlgData.TopTitleId = StringIds.STRING_FIND_PREAUTH_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_FIND_PRE_AUTH;

                    break;

                case FunctionType.OpenTab:

                case FunctionType.CloseTab:

                    IdDlgTitle = functionType == FunctionType.OpenTab ? StringIds.STRING_OPEN_TAB : StringIds.STRING_CLOSE_TAB;

                    dlgData.TopTitleId = StringIds.STRING_FIND_OPEN_TAB;

                    dlgData.RightBtnTitleId = StringIds.STRING_FIND_OPEN_TAB;

                    break;

                case FunctionType.ReprintPreAuth:

                    IdDlgTitle = StringIds.STRING_REPRINT_RECEIPT;

                    dlgData.TopTitleId = StringIds.STRING_FIND_PREAUTH_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_FIND_PRE_AUTH;

                    break;

                case FunctionType.Reprint:

                    IdDlgTitle = StringIds.STRING_REPRINT_RECEIPT;

                    dlgData.TopTitleId = StringIds.STRING_SEARCH_PAYMENTS;

                    dlgData.RightBtnTitleId = StringIds.STRING_SEARCH_PAYMENTS;

                    break;

                default:

                    break;
            }

            var dialog = new FindPurchaseOptionDialog(IdDlgTitle, null, dlgData, findModel);
            dialog.DialogStyle = DialogStyle.FULLSCREEN;
            dialog.Show(this);
        }

        private void PreAuthItemGetNewAmount(DialogCase caseDialog)
        {
#if true
            RecordViewModel selectedPayment = new RecordViewModel();
            selectedPayment.iCardType = CARDTYPE.CARD_AMEX;
            selectedPayment.iAccountTypeCode = AccountType.ACCOUNT_TYPE_SAVINGS;
            selectedPayment.szApprovalCode = "123456";
            selectedPayment.lAmount = 10000;
            selectedPayment.lszEndCardNumber = "7654";
            selectedPayment.CustomerReferenceType = 1;
            selectedPayment.lszCustomerReference = "6789";
            selectedPayment.AuthorizationExpiryDate = new XDate();

            FunctionType functionType;

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    functionType = FunctionType.PreAuthPartial;
                    break;
                case DialogCase.CASE2:
                    functionType = FunctionType.PreAuthComplete;
                    break;
                case DialogCase.CASE3:
                    functionType = FunctionType.PreAuthIncrement;
                    break;
                default:
                    functionType = FunctionType.PreAuthPartial;
                    break;
            }


            var data = new PreAuthCompletionDlgData()
            {
                CustomAmount = 38000,
                Amount = selectedPayment.lAmount,
                OriginalCardType = string.Format("{0} {1}", Localize.GetString(StringIds.STRING_CARDTYPE_AMEX), Localize.GetString(StringIds.STRING_ACCOUNTTYPESAVINGS)),
                LastFourDigitCardNumber = "6787",
                Reference = selectedPayment.CustomerReferenceType,
                ReferenceNumber = selectedPayment?.lszCustomerReference,
                ExpireTime = DateTime.Now,
                CustomerName = "David Smith",
                PaymentStatus = Localize.GetString(StringIds.STRING_APPROVED),
                AuthCode = selectedPayment?.szApprovalCode,
                CardBrandIconResName = CARDTYPE.CARD_AMEX.GetIconDrawable(),
                FunctionType = functionType,
            };

            switch (functionType)
            {
                case FunctionType.PreAuthPartial:

                    data.RightBottomButtonTitle = StringIds.STRING_PAY;
                    data.TopTitle = StringIds.STRING_ENTER_PARTIAL_AMOUNT;

                    break;

                case FunctionType.PreAuthDelayedCompletion:

                    data.Amount = 0;
                    data.RightBottomButtonTitle = StringIds.STRING_COMPLETE_PRE_AUTH;
                    data.TopTitle = StringIds.STRING_DELAYED_PAYMENT_AMOUNT;

                    break;

                case FunctionType.PreAuthIncrement:

                    data.RightBottomButtonTitle = StringIds.STRING_TOP_UP;
                    data.TopTitle = StringIds.STRING_ENTER_TOP_UP_AMOUNT;

                    break;

                case FunctionType.PreAuthComplete:

                    data.RightBottomButtonTitle = StringIds.STRING_COMPLETE_PRE_AUTH;
                    data.TopTitle = StringIds.STRING_ENTER_FINAL_AMOUNT;

                    break;
            }

            var ret = DialogBuilder.Show(IPayDialog.PREAUTH_COMPLE_GET_NEW_AMOUNT_DIALOG, functionType.ToStringId(), (iResult, args) =>
            {
                //PreAuthCompleGetNewAmountDialog
            }, true, false, data);
#endif
        }

        private void ShowListPaymentDialog()
        {
            var item1 = new TransactionInfoModel();
            item1.Amount = 10000;
            item1.AuthNumber = "87654";
            item1.CardType = "Visa Debit";
            item1.CardInfo = "****6785";
            var date = new XDateTime();
            date.Year = 2023;
            date.Month = 6;
            date.Day = 30;
            date.Hours = 11;
            date.Minutes = 30;
            item1.CreatedDate = date;
            item1.CustomerName = "David";
            item1.ReferenceTypeStringIds = "Table 10";
            item1.Value = "4";
            item1.FunctionType = "Refund";
            item1.TransactionNumber = "4200000027201709294868542706";
            item1.FunctionType = Localize.GetString(FunctionType.Wechat.ToStringId());
            item1.ReferenceTypeStringIds = "Invoice";
            item1.ReferenceNumber = "123";
            item1.IconId = IconIds.VECTOR_REFUNDED;
            item1.Status = PaymentStatus.Refunded;


            var item2 = new TransactionInfoModel();
            item2.Amount = 10000;
            item2.AuthNumber = "87654";
            item2.CardType = "Visa Debit";
            item2.CardInfo = "****6785";
            date.Year = 2023;
            date.Month = 6;
            date.Day = 30;
            date.Hours = 11;
            date.Minutes = 30;
            item2.CreatedDate = date;
            item2.CustomerName = "David";
            item2.ReferenceTypeStringIds = "Table 10";
            item2.Value = "4";
            item2.FunctionType = "Refund";
            item2.TransactionNumber = "4200000027201709294868542706";
            item2.FunctionType = Localize.GetString(FunctionType.Wechat.ToStringId());
            item2.ReferenceTypeStringIds = "Invoice";
            item2.ReferenceNumber = "123";
            item2.IconId = IconIds.VECTOR_REFUNDED;
            item2.Status = PaymentStatus.Refunded;

            var item3 = new TransactionInfoModel();
            item3.Amount = 10000;
            item3.AuthNumber = "87654";
            item3.CardType = "Visa Debit";
            item3.CardInfo = "****6785";
            date.Year = 2023;
            date.Month = 6;
            date.Day = 30;
            date.Hours = 11;
            date.Minutes = 30;
            item3.CreatedDate = date;
            item3.CustomerName = "David";
            item3.ReferenceTypeStringIds = "Table 10";
            item3.Value = "4";
            item3.FunctionType = "Refund";
            item3.TransactionNumber = "4200000027201709294868542706";
            item3.FunctionType = Localize.GetString(FunctionType.Wechat.ToStringId());
            item3.ReferenceTypeStringIds = "Invoice";
            item3.ReferenceNumber = "123";
            item3.IconId = IconIds.VECTOR_REFUNDED;
            item3.Status = PaymentStatus.Refunded;

            var data = new ListPaymentRecordsDlgData();
            data.Items.Add(item1);
            data.Items.Add(item2);
            data.Items.Add(item3);
            DialogBuilder.Show(IPayDialog.LIST_ITEM_RECORDS_DIALOG, StringIds.STRING_REFUND_PURCHASE, null, true, false, data, FunctionType.WechatRefund);
            //ListPaymentDialog
        }

        void BasketItemSelectOffer()
        {
            var baskets = new List<BasketItemModel>()
            {
                new BasketItemModel()
                {
                    Name = "Bloody Mary",
                    Price = 1750,
                    Quantity = 1,
                    ImageName = "taco_mondays"
                },
                new BasketItemModel()
                {
                    Name = "Cosmopolitans",
                    Price = 1885,
                    Quantity = 3
                },
                new BasketItemModel()
                {
                    Name = "Lemon Drops",
                    Price = 1600,
                    Quantity = 5
                },
                new BasketItemModel()
                {
                    Name = "Mill House Kold One",
                    Price = 950,
                    Quantity = 1
                },
                new BasketItemModel()
                {
                    Name = "Blonde Bottle",
                    Price = 950,
                    Quantity = 1
                },
                new BasketItemModel()
                {
                    Name = "Carlton Draft",
                    Price = 850,
                    Quantity = 2,
                    IsVoucherOffer = false,
                    ImageName = IconIds.ICON_VOUCHER_OFFER_TACO_MONDAYS
                },
                new BasketItemModel()
                {
                    Name = "Apples Red Victoria 1kg",
                    Price = 1000,
                    Quantity = 4,
                    IsVoucherOffer = true,
                    ImageName = IconIds.ICON_VOUCHER_OFFER_TACO_MONDAYS
                },
                new BasketItemModel()
                {
                    Name = "Nestles Dark Chocolate 300gms",
                    Price = 3000,
                    Quantity = 1,
                    IsVoucherOffer = true,
                    ImageName = IconIds.ICON_VOUCHER_OFFER_TACO_MONDAYS
                }
            };

            DialogBuilder.Show(IPayDialog.CUS_DISPLAY_BASKET_ITEM_SELECT_OFFER_DIALOG, string.Empty, (result, args) =>
            {

            }, true, false, baskets);
        }

        void SignOrPin()
        {
            DialogBuilder.Show(IShellDialog.SIGN_OR_PIN_DIALOG, StringIds.STRING_SIGNATURE_AND_PIN, (iResult, args) =>
            {

            }, true, false);
        }

        void DigitalSignature()
        {
            DigitalSignatureDlgData data = new DigitalSignatureDlgData();

            //DialogBuilder.MerchantName = "Dr Michael PATterson";
            //DialogBuilder.IsShowMerchantName = true;
            var ret = DialogBuilder.Show(IShellDialog.DIGITAL_SIGNATURE_DIALOG, StringIds.STRING_DIGITAL_SIGNATURE, (iResult, args) =>
            {

            }, true, false, data);
        }

        int CustomerAuthenticateOptions()
        {
            var ret = DialogBuilder.Show(IPayDialog.CUS_DISPLAY_AUTHENTICATE_OPTIONS_DIALOG, StringIds.STRING_ICUSTOMER_AUTHENTICATE, (result, args) =>
            {

            }, true, false);

            return ret;
        }

        void ShowBasketItemReviewDialog()
        {
            var baskets = new List<BasketItemModel>()
            {
                new BasketItemModel()
                {
                    Name = "Bloody Mary",
                    Price = 1750,
                    Quantity = 1,
                    ImageName = "taco_mondays"
                },
                new BasketItemModel()
                {
                    Name = "Cosmopolitans",
                    Price = 1885,
                    Quantity = 3
                },
                new BasketItemModel()
                {
                    Name = "Lemon Drops",
                    Price = 1600,
                    Quantity = 5
                },
                new BasketItemModel()
                {
                    Name = "Mill House Kold One",
                    Price = 950,
                    Quantity = 1
                },
                new BasketItemModel()
                {
                    Name = "Blonde Bottle",
                    Price = 950,
                    Quantity = 1
                },
                new BasketItemModel()
                {
                    Name = "Carlton Draft",
                    Price = 850,
                    Quantity = 2,
                    IsVoucherOffer = false,
                    ImageName = IconIds.ICON_VOUCHER_OFFER_TACO_MONDAYS
                },
                new BasketItemModel()
                {
                    Name = "Apples Red Victoria 1kg",
                    Price = 1000,
                    Quantity = 4,
                    IsVoucherOffer = true,
                    ImageName = IconIds.ICON_VOUCHER_OFFER_TACO_MONDAYS
                },
                new BasketItemModel()
                {
                    Name = "Nestles Dark Chocolate 300gms",
                    Price = 3000,
                    Quantity = 1,
                    IsVoucherOffer = true,
                    ImageName = IconIds.ICON_VOUCHER_OFFER_TACO_MONDAYS
                }
            };

            DialogBuilder.Show(IPayDialog.CUS_DISPLAY_BASKET_ITEM_REVIEW_DIALOG, string.Empty, (result, args) =>
            {

            }, true, false, baskets, false);
        }

        void ShowConfirmServiceDialog()
        {
            object[] param = new object[1];
            var data = new List<ServiceItem>();

            data.Add(new ServiceItem()
            {
                Title = "Excellent",
                Icon = "vector_excellent",
                RatingScore = 5

            });

            data.Add(new ServiceItem()
            {
                Title = "Fair",
                Icon = "vector_fair",
                RatingScore = 3

            });
            data.Add(new ServiceItem()
            {
                Title = "Good",
                Icon = "vector_good",
                RatingScore = 4

            });

            data.Add(new ServiceItem()
            {
                Title = "Poor",
                Icon = "vector_poor",
                RatingScore = 3

            });

            DialogBuilder.Show(IPayDialog.CONFIRM_SERVICE_DIALOG, StringIds.STRING_CUSTOMER_RATING, (iResult, args) =>
            {

            }, true, false, data, true);
        }

        void ShowConfirmSurveyDialog()
        {
            var item1 = new SurveyItem() { Title = "Service Quality", Icon = "vector_service_quality", StarMaxRating = 5 };
            var item2 = new SurveyItem() { Title = "Employee Efficiency", Icon = "vector_employee_efficiency", StarMaxRating = 5 };
            var item3 = new SurveyItem() { Title = "Product Quality", Icon = "vector_product_quality", StarMaxRating = 5 };
            var item4 = new SurveyItem() { Title = "Return Likelihood", Icon = "vector_return_likelihood", StarMaxRating = 5 };
            var item5 = new SurveyItem() { Title = "Rated to Competitors", Icon = "vector_rated_to_competitors", StarMaxRating = 5 };
            var data = new List<SurveyItem>() { item1, item2, item3, item4, item5 };

            DialogBuilder.Show(IPayDialog.CONFIRM_SURVEY_DIALOG, StringIds.STRING_CUSTOMER_SURVEY, (iResult, args) =>
            {
            }, true, false, data);
        }

        void AdvancedSearch()
        {
            FunctionType iFunctionButton = FunctionType.PreAuthComplete;
            TransactionFindModel localModel = new TransactionFindModel();

            string RightButtonTextId = string.Empty;

            switch (iFunctionButton)
            {
                case FunctionType.Refund:

                    RightButtonTextId = StringIds.STRING_FIND_PURCHASE;

                    break;

                case FunctionType.PreAuthComplete:
                case FunctionType.PreAuthIncrement:
                case FunctionType.PreAuthPartial:
                case FunctionType.PreAuthCancel:
                case FunctionType.PreAuthDelayedCompletion:

                    RightButtonTextId = StringIds.STRING_FIND_PRE_AUTH;

                    break;

                case FunctionType.Reprint:

                case FunctionType.ReprintPreAuth:

                    RightButtonTextId = StringIds.STRING_FIND_RECEIPT;

                    break;
            }

            var result = DialogBuilder.Show(IPayDialog.ADVANCED_SEARCH_DIALOG, StringIds.STRING_ADVANCE_SEARCH, (iResult, args) =>
            {

            }, true, false, localModel, RightButtonTextId);

        }

        void ShowEmailReceiptSendResultDialog(DialogCase caseDialog)
        {
            var selectedEmail = "d.timms@yahoo.com";
            var selectedCellNumber = "+61 404 033 099";

            switch (caseDialog)
            {
                case DialogCase.CASE1:

                    DialogBuilder.Show(IPayDialog.RECEIPT_RESULT_DIALOG, StringIds.STRING_EMAIL_RECEIPT_LOWCASE, (iResult, args) =>
                    {
                        //EmailReceiptSendResultDialog
                    }, true, false, new ReceiptResultDlgData(selectedEmail, UtilEnum.ReceiptType.Email, true));
                    break;

                case DialogCase.CASE2:

                    DialogBuilder.Show(IPayDialog.RECEIPT_RESULT_DIALOG, StringIds.STRING_EMAIL_RECEIPT_LOWCASE, (iResult, args) =>
                    {
                        //EmailReceiptSendResultDialog
                    }, true, false, new ReceiptResultDlgData(selectedEmail, UtilEnum.ReceiptType.Email, false));
                    break;

                case DialogCase.CASE3:
                    DialogBuilder.Show(IPayDialog.RECEIPT_RESULT_DIALOG, StringIds.STRING_TEXT_RECEIPT, (iResult, args) =>
                    {
                        //EmailReceiptSendResultDialog
                    }, true, false, new ReceiptResultDlgData(selectedCellNumber, UtilEnum.ReceiptType.Text, true));
                    break;

                case DialogCase.CASE4:
                    DialogBuilder.Show(IPayDialog.RECEIPT_RESULT_DIALOG, StringIds.STRING_TEXT_RECEIPT, (iResult, args) =>
                    {
                        //EmailReceiptSendResultDialog
                    }, true, false, new ReceiptResultDlgData(selectedCellNumber, UtilEnum.ReceiptType.Text, false));
                    break;
            }
        }

        void ListPaymentRecordDialog()
        {
#if true
            //Hardcode for UI testing 
            var item1 = new TransactionInfoModel();
            item1.CardType = "Visa Debit";
            item1.CardInfo = "****7654";
            item1.Amount = 10000;
            item1.AuthNumber = "87654";
            item1.DateTimeCreated = DateTimeOffset.Now;
            item1.TransactionNumber = "4200000027201709294868542706";

            var date = new XDateTime();
            date.Year = 2023;
            date.Month = 6;
            date.Day = 30;
            date.Hours = 11;
            date.Minutes = 30;
            item1.CreatedDate = date;

            item1.CustomerName = "David";
            item1.FunctionType = Localize.GetString(FunctionType.Wechat.ToStringId());
            item1.ReferenceNumber = "123";
            item1.TransactionReferenceValue = "432";
            item1.Value = 1;
            item1.IconId = IconIds.VECTOR_REFUNDED;
            item1.ReferenceTypeStringIds = "Table 10";
            item1.Status = PaymentStatus.Approved;
            item1.CardNumber = "6787";
            item1.TxnType = FunctionType.PreAuth;
            item1.ProcessorName = "Wpay";

            var item2 = new TransactionInfoModel();
            var item3 = new TransactionInfoModel();
            item2 = item1;
            item3 = item1;
            item1.IsSelected = true;
            item2.IsSelected = false;
            item3.IsSelected = false;
            var data = new ListPaymentRecordsDlgData();
            data.Items.Add(item1);
            data.Items.Add(item2);
            data.Items.Add(item3);
            DialogBuilder.Show(IPayDialog.LIST_ITEM_RECORDS_DIALOG, StringIds.STRING_REFUND_PURCHASE, null, true, false, data);
#endif
        }

        void ShowSelectTipDialog()
        {
            double x = 5.00;
            long y = 500000;
            long originalAmount = 90000;
            long amount = 10000;
            var keyValue01 = new KeyValuePair<double, long>(x, y);
            var keyValue02 = new KeyValuePair<double, long>(10.00, 1000);
            var keyValue03 = new KeyValuePair<double, long>(15.00, 1500);
            var keyValue04 = new KeyValuePair<double, long>(20.00, 2000);
            var data = new List<KeyValuePair<double, long>>() { keyValue01, keyValue02, keyValue03, keyValue04 };

            var dialog = new SelectTipDialog(StringIds.STRING_SELECT_TIP_AMOUNT, null, data, true, amount, originalAmount);
            dialog.DialogStyle = DialogStyle.FULLSCREEN;
            dialog.Show(this);
        }

        void ShowEnterTipAmountDialog()
        {
            DialogBuilder.Show(IPayDialog.GETTIPS_AMOUNT_DIALOG, StringIds.STRING_TIP_OPTION, (iResult, args) =>
            {
            }, true, false, false);
        }

        void ShowSurchargeConfirmDialog()
        {
#if true
            var data = new SurchargeConfirmationDlgData();
            StringBuilder cardNumber = new StringBuilder("6789876534567654");

            data.iCardType = CARDTYPE.CARD_VISA;

            if (cardNumber.Length > 4)
            {
                for (int i = 0; i < cardNumber.Length - 4; i++)
                {
                    cardNumber[i] = '*';
                }
            }

            data.szCardNumber = cardNumber.ToString().FormatCardNumber(true);
            data.szCardNumber = cardNumber.ToString().FormatCardNumber();
            data.szCardHolderName = "PAX MASTERCARD TEST CARD";
            data.fRemoveSurchargeFee = false;
            data.wszCurrencyCode = "NZD Currency";
            data.fShowSurchargeFee = true;

            var initData = new ShellInitProcessData();
            initData.lAmount = 13018;
            initData.lCashOut = 1000;
            //initData.lAccountSurChargeFee = 25;
            initData.lServiceFee = 2000;
            initData.lTotalAmount = 10000;
            initData.lTotalAmountPaid = 5000;
            //initData.lSurChargeFee = 25;
            //initData.lSurChargePercent = 10;
            //initData.lAccountSurChargePercent = 5;
            initData.iFunctionButton = FunctionType.PreAuthComplete;
            initData.ExpandedPayment = new Payment()
            {
                lAmount = 5000
            };
            data.pInitProcessData = initData;

            DialogBuilder.Show(IShellDialog.SURCHARGECONFIRMATION_DIALOG, StringIds.STRING_CONFIRMATION, (iResult, args) =>
            {
                //SurchargeConfirmDialog
            }, true, false, data);
        }

        void ShowAuthenticatingDialog()
        {
            CustomerDisplayAuthType authType = CustomerDisplayAuthType.FingerPrintID;

            DialogBuilder.Show(IPayDialog.CUS_DISPLAY_AUTHENTICATING_DIALOG, StringIds.STRING_AUTHENTICATING_CUSTOMER, (iResult, args) =>
            {
            }, true, false, authType, false);
#endif
        }

        void ShowGetAmountDialog(DialogCase caseDialog)
        {
#if true
            var data = new GetAmountDlgData();

            //data.fShowAmountRightButton = false;
            data.plTotalAmount = 13800;
            string title = string.Empty;

            TrasactionCase trasactionCase = TrasactionCase.GiftCard;

            switch (trasactionCase)
            {
                case TrasactionCase.Purchase:
                    title = StringIds.STRING_PURCHASE;
                    data.EntryAmountTitleId = StringIds.STRING_PURCHASE;
                    data.lszPayButtonText = StringIds.STRING_OK;
                    break;

                case TrasactionCase.MultiTender:
                    title = $"{StringIds.STRING_TENDER.GetString()} 5 - {StringIds.STRING_AMOUNT.GetString()}";
                    data.lszPayButtonText = StringIds.STRING_OK;
                    //data.SubHeaderTitleId = StringIds.STRING_TENDER;
                    break;

                case TrasactionCase.GiftCard:
                    //data.EntryAmountTitleId = StringIds.STRING_RECHARGE_AMOUNT;
                    //title = StringIds.STRING_GIFT_RECHARGE;
                    data.lszPayButtonText = StringIds.STRING_NEXT;

                    break;

                default:
                    title = StringIds.STRING_PURCHASE;
                    data.EntryAmountTitleId = StringIds.STRING_PURCHASE;
                    data.lszPayButtonText = StringIds.STRING_OK;

                    break;
            }

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    data.fShowSubHeader = true;
                    data.fShowReference = false;
                    data.fInstoreCashoutFeeEnable = true;
                    data.fShowReferenceNoteButton = true;
                    break;

                case DialogCase.CASE2:
                    data.fShowSubHeader = false;
                    data.fShowReference = true;
                    data.fInstoreCashoutFeeEnable = false;
                    data.plszReference = "BA17865";
                    GlobalData.CurrentNote = "This is a reference note for testing purposes.";
                    data.fShowReferenceNoteButton = false;

                    data.ReferenceTypeTitleId = DataHelper.GetRefName(1);
                    title = StringIds.STRING_TENDER;
                    break;

                case DialogCase.CASE3:
                    data.fShowSubHeader = true;
                    data.fShowReference = true;
                    data.plszReference = "BA17865";
                    data.ReferenceTypeTitleId = DataHelper.GetRefName(1);
                    break;

                default:
                    data.fShowReference = true;
                    data.fInstoreCashoutFeeEnable = false;
                    break;
            }


            //var dialog = new GetAmountDialog(StringIds.STRING_PURCHASE_UPCASE, 13800, amount => { });
            //dialog.DialogStyle = DialogStyle.FULLSCREEN;
            //dialog.Show(this);

            DialogBuilder.Show(IPayDialog.GET_AMOUNT_DIALOG, title, (iResult, args) =>
            {
            }, true, false, data);
#endif
        }

        void ShowCustomerDisplayGetCashOutDialog()
        {
            GetAmountDlgData dlgData = new GetAmountDlgData();

            dlgData.plszReference = "7654";
            //dlgData.ReferenceTypeTitleId = DataHelper.GetRefName(ReferenceType.Employee);
            dlgData.plAmount = 38000;
            dlgData.fCalculator = false;
            dlgData.fShowReference = true;
            dlgData.EntryAmountTitleId = StringIds.STRING_REFERENCE;
            dlgData.fInstoreCashoutFeeEnable = true;
            dlgData.fInstoreCashoutFeePercent = true;
            dlgData.lInstoreCashoutFeeAmount = 10000;

            var ret = DialogBuilder.Show(IPayDialog.CUS_DISPLAY_GET_CASH_OUT_DIALOG, string.Empty, (result, args) =>
            {


            }, true, false, 68000, dlgData);
        }

        void ShowPreAuthCompletePreAuthInfoDialog()
        {
#if true
            RecordViewModel selectedPayment = new RecordViewModel();
            selectedPayment.iCardType = CARDTYPE.CARD_AMEX;
            selectedPayment.iAccountTypeCode = AccountType.ACCOUNT_TYPE_SAVINGS;
            selectedPayment.szApprovalCode = "123456";
            selectedPayment.lAmount = 10000;
            selectedPayment.DateTime = DateTime.Now.ToXDateTime();
            selectedPayment.lszEndCardNumber = "7654";
            selectedPayment.CustomerReferenceType = 1;
            selectedPayment.CustomerReferenceType = 1;
            selectedPayment.lszCustomerReference = "123";
            selectedPayment.szSTAN = "2345";
            selectedPayment.szReferenceNumber = "1234";
            selectedPayment.AuthorizationExpiryDate = new XDate();

            var data = new PreAuthCompletePreAuthDetailsDlgData()
            {
                Status = UtilEnum.PaymentStatus.Approved,
                CreatedBy = selectedPayment.DateTime,
                Amount = selectedPayment.lAmount,
                Balance = 15000,
                AuthCode = selectedPayment.szApprovalCode,
                OriginalLastFourDigitCardNumber = "****" + selectedPayment.lszEndCardNumber,
                TruncatedCardNumber = "1234",
                OriginalCardType = string.Format("{0} {1}", Localize.GetString(selectedPayment.iCardType.GetNameStringId()), Localize.GetString(StringIds.STRING_CREDIT)),
                Reference = selectedPayment.CustomerReferenceType,
                ReferenceNumber = selectedPayment.lszCustomerReference,
                STAN = selectedPayment.szSTAN,
                RREF = selectedPayment.szReferenceNumber,
                TransactionId = selectedPayment.Id.ToString(),
                LastFourDigitCardNumber = $"****{selectedPayment.lszEndCardNumber}",
                RRNNumber = selectedPayment.szReferenceNumber,
                TransactionReferenceValue = selectedPayment.lszCustomerReference,
                CustomerName = "David Smith",  //GetCustomerName.OriginalPayment,TODO disabled on certification
                ExpireTime = DateTime.Now,
                OriginalTransTypeId = "1",
                TRV = "123",
                FunctionType = FunctionType.PreAuthComplete,
                EntryMode = ENTRYMODE.EM_SWIPED,
                MotoOrderType = MotoOrderType.MailOrder,
                OrderTypeName = "Mail",
                EmployeeName = "LOI TRUONG",
                SplitPayId = "1",
                MultiTenderId = "1",
                GuestNumber = "5",
                GuestName = "David",
                ProcessorName = "Wpay",

            };

            string titleDialog = StringIds.STRING_FINAL_COMPLETION;

            FunctionType functionType = FunctionType.PreAuthComplete;

            switch (functionType)
            {
                case FunctionType.PreAuthComplete:

                    data.BottomRightBtnTitleId = StringIds.STRING_COMPLETE_PRE_AUTH;

                    titleDialog = StringIds.STRING_FINAL_COMPLETION;

                    break;

                case FunctionType.PreAuthCancel:

                    data.BottomRightBtnTitleId = StringIds.STRING_CANCEL_PRE_AUTH;

                    titleDialog = StringIds.STRING_CANCEL_PRE_AUTH;

                    break;

                case FunctionType.PreAuthIncrement:

                    data.BottomRightBtnTitleId = StringIds.STRING_TOP_UP;

                    titleDialog = StringIds.STRING_TOP_UP;

                    break;

                case FunctionType.PreAuthDelayedCompletion:

                    data.Amount = 0;

                    data.BottomRightBtnTitleId = StringIds.STRING_DELAYED_COMPLETION;

                    titleDialog = StringIds.STRING_DELAYED_COMPLETION;

                    break;

                case FunctionType.PreAuthPartial:

                    data.BottomRightBtnTitleId = StringIds.STRING_PARTIAL_COMPLETION;

                    titleDialog = StringIds.STRING_PARTIAL_COMPLETION;

                    break;

                case FunctionType.ReprintPreAuthPending:

                    if (selectedPayment.iFunctionType == FunctionType.PreAuthComplete)
                        data.Amount = 0;

                    data.BottomRightBtnTitleId = StringIds.STRING_REPRINT_RECEIPT;

                    titleDialog = StringIds.STRING_PRINT_PENDING_HOSPITALITY;

                    break;
            }

            DialogBuilder.Show(IPayDialog.PREAUTH_COMPLETE_PREAUTH_INFO_DIALOG, titleDialog, (iResult, args) =>
            {
                //PreAuthCompletePreAuthInfoDialog
            }, true, false, data);
#endif
        }

        void ShowSingleUserLoginDialog()
        {
            var userId = string.Empty;
            var passcode = string.Empty;
            var pLogonData = new LogonDlgData()
            {
                InitData = new InitLogonModel()
                {
                    fLogonPasscode = true,
                    fAutoLogin = false,
                }
            };

            DialogBuilder.Show(IPayDialog.SINGLE_USER_LOGIN_DIALOG, StringIds.STRING_LOGON, (iResult, args) =>
            {

            }, true, false, pLogonData, false);
        }

        void ShowGetAmountCashOutDialog(DialogCase caseDialog)
        {
            var data = new GetAmountDlgData();
            data.lszPayButtonText = StringIds.STRING_OK_UPCASE;
            data.lInstoreCashoutFeeAmount = 1000;
            data.plAmount = 2800;

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    data.fInstoreCashoutFeeEnable = true;
                    data.fInstoreCashoutFeePercent = true;
                    break;

                case DialogCase.CASE2:
                    data.fInstoreCashoutFeeEnable = false;
                    data.fInstoreCashoutFeePercent = false;
                    break;

                default:
                    data.fInstoreCashoutFeeEnable = true;
                    data.fInstoreCashoutFeePercent = false;
                    break;
            }

            DialogBuilder.Show(IPayDialog.GET_AMOUNT_CASH_OUT_DIALOG, StringIds.STRING_CASH, (iResult, args) =>
            {
            }, true, false, data);
        }

        void ShowSelectMerchantDialog()
        {
            IList<Merchant> merchants = new List<Merchant>();
            Merchant madison = new Merchant();

            madison.lszMerchantName = "Madison";
            madison.Id = 1;
            madison.lszLogo = "icon_default_merchant";
            madison.lszPicture = "icon_default_merchant";
            madison.lszTerminalIDNumber = "49500096";
            madison.Setup.fPromptCustomerRef = false;
            madison.Setup.fRefundMerchantCard = true;
            madison.Setup.fRefundAccessCode = false;
            madison.Setup.lszRefundAccessCode = "1111";
            madison.Setup.fPrintQRClaiming = true;
            madison.Setup.fAdvertising = false;
            madison.Setup.fInstoreCashoutFeeEnable = false;
            madison.Setup.fInstoreCashoutFeePercent = false;
            madison.Setup.lInstoreCashoutFeeAmount = 0;
            merchants.Add(madison);

            Merchant david = new Merchant();

            david.lszMerchantName = "David";
            david.Id = 1;
            david.lszLogo = "icon_default_merchant";
            david.lszPicture = "icon_default_merchant";
            david.lszTerminalIDNumber = "49500096";
            david.Setup.fPromptCustomerRef = false;
            david.Setup.fRefundMerchantCard = true;
            david.Setup.fRefundAccessCode = false;
            david.Setup.lszRefundAccessCode = "1111";
            david.Setup.fPrintQRClaiming = true;
            david.Setup.fAdvertising = false;
            david.Setup.fInstoreCashoutFeeEnable = false;
            david.Setup.fInstoreCashoutFeePercent = false;
            david.Setup.lInstoreCashoutFeeAmount = 0;
            merchants.Add(david);

            Merchant John = new Merchant();

            John.lszMerchantName = "John Smith";
            John.Id = 1;
            John.lszLogo = "icon_default_merchant";
            John.lszPicture = "icon_default_merchant";
            John.lszTerminalIDNumber = "49500096";
            John.Setup.fPromptCustomerRef = false;
            John.Setup.fRefundMerchantCard = true;
            John.Setup.fRefundAccessCode = false;
            John.Setup.lszRefundAccessCode = "1111";
            John.Setup.fPrintQRClaiming = true;
            John.Setup.fAdvertising = false;
            John.Setup.fInstoreCashoutFeeEnable = false;
            John.Setup.fInstoreCashoutFeePercent = false;
            John.Setup.lInstoreCashoutFeeAmount = 0;

            merchants.Add(John);

            Merchant luke = new Merchant();

            luke.lszMerchantName = "Dr Luke";
            luke.Id = 4;
            luke.lszLogo = "icon_default_merchant";
            luke.lszPicture = "icon_default_merchant";
            luke.lszTerminalIDNumber = "49500096";
            luke.Setup.fPromptCustomerRef = false;
            luke.Setup.fRefundMerchantCard = true;
            luke.Setup.fRefundAccessCode = false;
            luke.Setup.lszRefundAccessCode = "1111";
            luke.Setup.fPrintQRClaiming = true;
            luke.Setup.fAdvertising = false;
            luke.Setup.fInstoreCashoutFeeEnable = false;
            luke.Setup.fInstoreCashoutFeePercent = false;
            luke.Setup.lInstoreCashoutFeeAmount = 0;

            merchants.Add(luke);

            DialogBuilder.Show(IPayDialog.SELECT_MERCHANT_DIALOG, StringIds.STRING_MERCHANT, (int iResult, object[] args) =>
            {

            }, true, false, merchants);
        }

        void ShowSelectDonationDialog()
        {
#if false
            var data = new CusDisplaySelectDonationDlgData();

            //landscape
            //data.DonationImgName = "donation_port_demo_02";

            //portrait
            data.DonationImgName = "donation_small";

            var listValue = new List<long>() { 1, 2, 5, 10, 50 };
            data.DonationValues = listValue;

            DialogBuilder.Show(IPayDialog.SELECT_DONATION_AMOUNT_DIALOG, StringIds.STRING_DONATION, (iResult, args) =>
            {

            }, true, false, data);
#endif
        }

        void ShowAdjustDonationDialog()
        {
            long amount = 38000;

            List<long> donation = new List<long> { 50, 200, 500, 1000 };

            //landscape
            //string iconId = "donation_port_demo_02.png";

            //portrait
            string iconId = "donation_small.png";

            string noBtnTitleId = "STRING_DONT_WANT_TO_DONATE";
            int noBtnCommand = 5016;

            var dialog = new AdjustDonationDialog(StringIds.STRING_DONATION, null, amount, donation, iconId, noBtnTitleId, noBtnCommand);
            dialog.DialogStyle = DialogStyle.FULLSCREEN;
            dialog.Show(this);
        }

        void ShowAdvertisingDialog()
        {
#if true
            IList<string> imagePaths = new List<string>();

            //portrait
            //for (int index = 1; index <= GlobalConstants.INIT_POS_ADVERTISING_ADS_COUNT; index++)
            //{
            //    imagePaths.Add(Path.Combine(FileService.GetPersonFolder(GlobalConstants.FOLDER_POS_ADVERTISING), $"ads_{index}.jpg"));
            //}

            //landspace
            imagePaths.Add("land_avertising_1.png");
            imagePaths.Add("ads_1_land.png");
            imagePaths.Add("ads_3_land.png");

            int ellapseSeconds = 2;

            var dialog = new AdvertisingDialog(StringIds.STRING_ANDROID_PAYMENTS, null, imagePaths, ellapseSeconds, GlobalResource.NEXT_BUTTON, true);
            dialog.DialogStyle = DialogStyle.FULLSCREEN;
            dialog.Show(this);
#endif
        }

        void ShowReceiptOptionDialog(DialogCase caseDialog)
        {
#if true
            var data = new ReceiptOptionsDlgData();

            data.QRReceiptResult = "ReceiptOptionsDialog";
            data.Amount = 13800;
            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    data.fShowQrCode = true;
                    break;

                case DialogCase.CASE2:
                    data.fShowQrCode = false;
                    //data.fShowNewSaleButton = true;
                    break;

                default:
                    break;
            }

            data.FunctionButtons = new List<SelectButton>();

            if (!data.fShowQrCode)
            {
                data.FunctionButtons.Add(new SelectButton()
                {
                    Title = StringIds.STRING_QR_CODE,
                    idImage = IconIds.VECTOR_QR_CODE_RECEIPT,
                    IdProcessor = 0,
                    iCommand = GlobalResource.BUTTON_QR_CODE_RECEIPT,
                });
            }

            data.FunctionButtons.Add(new SelectButton()
            {
                Title = StringIds.STRING_EMAIL_RECEIPT_LOWCASE,
                idImage = IconIds.VECTOR_EMAIL_RECEIPT,
                IdProcessor = 0,
                iCommand = GlobalResource.BUTTON_EMAIL_RECEIPT,
            });

            data.FunctionButtons.Add(new SelectButton()
            {
                Title = StringIds.STRING_TEXT_RECEIPT,
                idImage = IconIds.VECTOR_TEXT_RECEIPT,
                IdProcessor = 0,
                iCommand = GlobalResource.BUTTON_TEXT_RECEIPT,
            });

            data.FunctionButtons.Add(new SelectButton()
            {
                Title = StringIds.STRING_PRINT_CUSTOMER,
                idImage = IconIds.VECTOR_PRINT_RECEIPT,
                IdProcessor = 0,
                iCommand = GlobalResource.BUTTON_PRINT_RECEIPT,
            });

            var dialog4 = new ReceiptOptionsDialog(StringIds.STRING_RECEIPT_OPTIONS, null, data);
            dialog4.DialogStyle = DialogStyle.FULLSCREEN;
            dialog4.Show(this);
#endif
        }

        void ShowRequestAliPayWechat(string szQRCode, bool fAliPay = true, bool blockUI = false, ResultStatus status = ResultStatus.None)
        {
            QrCodeAlipayWeChatDlgData dlgData = new QrCodeAlipayWeChatDlgData();

            FunctionType iFunctionButton;

            iFunctionButton = FunctionType.Purchase;

            var titleId = string.Empty;

            dlgData.lAmount = 13800;

            dlgData.fAliPay = fAliPay;

            dlgData.szQRCode = szQRCode;

            dlgData.status = status;

            dlgData.lSurcharge = 8000;

            switch (iFunctionButton)
            {
                case FunctionType.Refund: titleId = StringIds.STRING_FUNCTIONTYPES_REFUND; break;
                case FunctionType.Purchase: titleId = StringIds.STRING_PURCHASE; break;
                case FunctionType.PurchaseCash: titleId = StringIds.STRING_PURCHASE_AND_CASH; break;
                case FunctionType.Deposit: titleId = StringIds.STRING_DEPOSIT; break;
                case FunctionType.CardAuthentication: titleId = StringIds.STRING_CARD_AUTH; break;
                case FunctionType.TestComm: titleId = StringIds.STRING_TESTCOMM; break;
                case FunctionType.CardStatusCheck: titleId = StringIds.STRING_CARD_CHECK_OPTIONS; break;
                case FunctionType.PreAuth: titleId = StringIds.STRING_PRE_AUTH; break;
                case FunctionType.CashOut: titleId = StringIds.STRING_CASHOUT; break;
                case FunctionType.Void: titleId = StringIds.STRING_VOID; break;
                case FunctionType.Adjust: titleId = StringIds.STRING_ADJUST; break;
                    //case FunctionType.IncrementalAdjust: titleId = StringIds.STRING_INCREMENTAL_ADJUST; break;
            }
            dlgData.szTotalTitle = titleId;

            dlgData.CurrencySymbol = "$";
            dlgData.szContent = StringIds.STRING_TRANSMISSIONERROR;

            DialogBuilder.Show(IPayDialog.REQUEST_ALIPAY_WECHAT_DIALOG, StringIds.STRING_QR_PAYMENTS, (iResult, args) =>
            {
                //RequestAliPayWechatDialog
            }, blockUI, false, dlgData);

            //hardcode in dialog to show all case
            //_data_PropertyChanged(this, new System.ComponentModel.PropertyChangedEventArgs(nameof(_data.status)));
        }

        void ShowViewLeftIconRightQuadrupleTextOverlayDialog()
        {

            //List<ViewFourthLineModel> dlgCardFeeData = new List<ViewFourthLineModel>();

            //Action<ViewFourthLineModel> addCardFee = model => { if (model != null) dlgCardFeeData.Add(model); };

            //addCardFee(SetDataCardFees(MerchantCardType.Visa));
            //addCardFee(SetDataCardFees(MerchantCardType.MasterCard));
            //addCardFee(SetDataCardFees(MerchantCardType.UnionPay));
            //addCardFee(SetDataCardFees(MerchantCardType.Amex));
            //addCardFee(SetDataCardFees(MerchantCardType.JCB));
            //addCardFee(SetDataCardFees(MerchantCardType.Discover));
            //addCardFee(SetDataCardFees(MerchantCardType.Diners));
            //addCardFee(SetDataCardFees(MerchantCardType.Troy));

            //var dialogCardFees = new ViewLeftIconRightQuadrupleTextOverlayDialog(StringIds.STRING_SURCHARGE_AND_SERVICE_FEES_UPCASE, dlgCardFeeData);

            //dialogCardFees.OnLoadedEvt += delegate
            //{
            //};

            //dialogCardFees?.Show(CrossCurrentActivity.Current.Activity);
        }

        void ShowListCardBrandDialog()
        {

            //List<int> listCardBrandImgId = new List<int>();

            //listCardBrandImgId.Add(Resource.Drawable.vector_visa);
            //listCardBrandImgId.Add(Resource.Drawable.vector_master_card_text);
            //listCardBrandImgId.Add(Resource.Drawable.vector_american_express);
            //listCardBrandImgId.Add(Resource.Drawable.vector_union_pay_bg);
            //listCardBrandImgId.Add(Resource.Drawable.vector_discover_network);
            //listCardBrandImgId.Add(Resource.Drawable.vector_jcb_bg);
            //listCardBrandImgId.Add(Resource.Drawable.vector_diners_bg);
            //listCardBrandImgId.Add(Resource.Drawable.vector_eft_pos);
            //listCardBrandImgId.Add(Resource.Drawable.wechatpay_logo);
            //listCardBrandImgId.Add(Resource.Drawable.alipay_logo);
            //listCardBrandImgId.Add(Resource.Drawable.vector_epay);
            //listCardBrandImgId.Add(Resource.Drawable.vector_centra_pay);
            //listCardBrandImgId.Add(Resource.Drawable.vector_bnpl);
            //listCardBrandImgId.Add(Resource.Drawable.vector_crypto);

            List<CardBrandViewModel> listCardBrandModel = new List<CardBrandViewModel>();

            listCardBrandModel.Add(new CardBrandViewModel() { iCardType = CARDTYPE.CARD_VISA, CardBrandImg = "vector_visa" });
            listCardBrandModel.Add(new CardBrandViewModel() { iCardType = CARDTYPE.CARD_MASTER, CardBrandImg = "vector_master_card_text" });
            listCardBrandModel.Add(new CardBrandViewModel() { iCardType = CARDTYPE.CARD_AMEX, CardBrandImg = "vector_american_express" });
            listCardBrandModel.Add(new CardBrandViewModel() { iCardType = CARDTYPE.CARD_UNIONPAY, CardBrandImg = "vector_union_pay_bg" });
            listCardBrandModel.Add(new CardBrandViewModel() { iCardType = CARDTYPE.CARD_DISCOVER, CardBrandImg = "vector_discover_network" });
            listCardBrandModel.Add(new CardBrandViewModel() { iCardType = CARDTYPE.CARD_JCB, CardBrandImg = "vector_jcb_bg" });
            listCardBrandModel.Add(new CardBrandViewModel() { iCardType = CARDTYPE.CARD_DINERS, CardBrandImg = "vector_diners_bg" });
            listCardBrandModel.Add(new CardBrandViewModel() { iCardType = CARDTYPE.CARD_EFTPOS, CardBrandImg = "vector_eft_pos" });
            listCardBrandModel.Add(new CardBrandViewModel() { iCardType = CARDTYPE.CARD_WESTFLD, CardBrandImg = "wechatpay_logo" });
            listCardBrandModel.Add(new CardBrandViewModel() { iCardType = CARDTYPE.CARD_ALLIEDP, CardBrandImg = "alipay_logo" });
            listCardBrandModel.Add(new CardBrandViewModel() { iCardType = CARDTYPE.CARD_ALLIEDP, CardBrandImg = "vector_epay" });
            listCardBrandModel.Add(new CardBrandViewModel() { iCardType = CARDTYPE.CARD_EFTPOSDEBIT, CardBrandImg = "vector_centra_pay" });

            DialogBuilder.Show(IShellDialog.SELECT_CARD_BRAND_DIALOG, StringIds.STRING_MERCHANT_FEES, (iResult, args) =>
            {

                //ListCardBrandDialog
            }, true, false, listCardBrandModel);
        }

        void ShowSurchargeFeeDetailDialog()
        {
#if true
            SurchargeFeeDetailDlgData data = new SurchargeFeeDetailDlgData()
            {
                CardResId = "vector_visa",
                lAmount = 38000,
                iCardType = CARDTYPE.CARD_AMEX,
                Rules = new List<SurchargeRule>()
                {
                    new SurchargeRule()
                    {
                        Surcharge = new MerchantCardSurcharge()
                        {
                            lFeeChange = 1000,
                            usFeeHigh = 40,
                            usFeeLow = 20,
                            fPercent = true
                        },
                        EFTPaymentMethods = new List<ENTRYMODE>()
                        {
                            ENTRYMODE.EM_SMC,
                            ENTRYMODE.EM_RFID,
                            ENTRYMODE.EM_SWIPED,
                            ENTRYMODE.EM_MOTO,
                            ENTRYMODE.EM_MANUAL,
                        },
                        AccountTypes = new List<ushort>()
                        {
                            AccountType.ACCOUNT_TYPE_CREDIT,
                            AccountType.ACCOUNT_TYPE_CHEQUE,
                            AccountType.ACCOUNT_TYPE_SAVINGS
                        },

                        CardLocation = CardLocation.All
                    },
                    new SurchargeRule()
                    {
                        Surcharge = new MerchantCardSurcharge()
                        {
                            lFeeChange = 1000,
                            usFeeHigh = 40,
                            usFeeLow = 20,
                            fPercent = true

                        },
                        EFTPaymentMethods = new List<ENTRYMODE>()
                        {
                            ENTRYMODE.EM_SMC,
                            ENTRYMODE.EM_RFID,
                            ENTRYMODE.EM_SWIPED,
                            ENTRYMODE.EM_MOTO,
                            ENTRYMODE.EM_MANUAL,
                        },
                        AccountTypes = new List<ushort>()
                        {
                            AccountType.ACCOUNT_TYPE_CREDIT,
                            AccountType.ACCOUNT_TYPE_CHEQUE,
                            AccountType.ACCOUNT_TYPE_SAVINGS
                        },
                        CardLocation = CardLocation.All

                    },new SurchargeRule()
                    {
                        Surcharge = new MerchantCardSurcharge()
                        {
                            lFeeChange = 1000,
                            usFeeHigh = 40,
                            usFeeLow = 20,
                            fPercent = true

                        },
                        EFTPaymentMethods = new List<ENTRYMODE>()
                        {
                            ENTRYMODE.EM_SMC,
                            ENTRYMODE.EM_RFID,
                            ENTRYMODE.EM_SWIPED,
                            ENTRYMODE.EM_MOTO,
                            ENTRYMODE.EM_MANUAL
                        },
                        AccountTypes = new List<ushort>()
                        {
                            AccountType.ACCOUNT_TYPE_CREDIT,
                            AccountType.ACCOUNT_TYPE_CHEQUE,
                            AccountType.ACCOUNT_TYPE_SAVINGS
                        },
                        CardLocation = CardLocation.All

                    },new SurchargeRule()
                    {
                        Surcharge = new MerchantCardSurcharge()
                        {
                            lFeeChange = 1000,
                            usFeeHigh = 40,
                            usFeeLow = 20,
                            fPercent = true

                        },
                        EFTPaymentMethods = new List<ENTRYMODE>()
                        {
                            ENTRYMODE.EM_SMC,
                            ENTRYMODE.EM_RFID,
                            ENTRYMODE.EM_SWIPED,
                            ENTRYMODE.EM_MOTO,
                            ENTRYMODE.EM_MANUAL
                        },
                        AccountTypes = new List<ushort>()
                        {
                            AccountType.ACCOUNT_TYPE_CREDIT,
                            AccountType.ACCOUNT_TYPE_CHEQUE,
                            AccountType.ACCOUNT_TYPE_SAVINGS
                        },
                        CardLocation = CardLocation.All

                    },
                }

            };
            var dialog = new SurchargeFeeDetailDialog(StringIds.STRING_SURCHARGE_AND_SERVICE_FEES, null, data);

            dialog.DialogStyle = DialogStyle.FULLSCREEN;
            dialog?.Show(CrossCurrentActivity.Current.Activity);
#endif
        }

        private ViewFourthLineModel SetDataCardFees(MerchantCardType merchantCardType)
        {
            ViewFourthLineModel data = null;

            MerchantCreditCardsAccepted creditCardAccepted = new MerchantCreditCardsAccepted();

            MerchantDebitCardsAccepted debitCardAccepted = new MerchantDebitCardsAccepted();

            long lSurcharge = 0;

            long lCreditAccountSurcharge = 0;

            long lSavingsAccountSurcharge = 0;

            long lChequeAccountSurcharge = 0;

            string cardName = string.Empty;

            switch (merchantCardType)
            {
                case MerchantCardType.Debit:

                    cardName = Localize.GetString(StringIds.STRING_CARDTYPE_DEBIT);

                    data = new ViewFourthLineModel()
                    {
                        //LeftIconImgResId = Resource.Drawable.vector_debit_logo
                    };

                    break;

                case MerchantCardType.Visa:

                    cardName = Localize.GetString(StringIds.STRING_CARDTYPE_VISA);

                    data = new ViewFourthLineModel()
                    {
                        LeftIconImgResId = Resource.Drawable.vector_visa
                    };

                    break;

                case MerchantCardType.MasterCard:

                    cardName = Localize.GetString(StringIds.STRING_CARDTYPE_MASTERCARD);

                    data = new ViewFourthLineModel()
                    {
                        LeftIconImgResId = Resource.Drawable.vector_master_card
                    };

                    break;

                case MerchantCardType.Amex:

                    cardName = Localize.GetString(StringIds.STRING_CARDTYPE_AMEX);

                    data = new ViewFourthLineModel()
                    {
                        LeftIconImgResId = Resource.Drawable.vector_american_express
                    };

                    break;

                case MerchantCardType.Diners:

                    cardName = Localize.GetString(StringIds.STRING_CARDTYPE_DINERS);

                    data = new ViewFourthLineModel()
                    {
                        LeftIconImgResId = Resource.Drawable.vector_diners
                    };

                    break;

                case MerchantCardType.JCB:

                    cardName = Localize.GetString(StringIds.STRING_CARDTYPE_JCB);

                    data = new ViewFourthLineModel()
                    {
                        LeftIconImgResId = Resource.Drawable.vector_jcb
                    };

                    break;

                case MerchantCardType.Discover:

                    cardName = Localize.GetString(StringIds.STRING_CARDTYPE_DISCOVER);

                    data = new ViewFourthLineModel()
                    {
                        LeftIconImgResId = Resource.Drawable.vector_discover_network
                    };

                    break;

                case MerchantCardType.UnionPay:

                    cardName = Localize.GetString(StringIds.STRING_CARDTYPE_UNIONPAY);

                    data = new ViewFourthLineModel()
                    {
                        LeftIconImgResId = Resource.Drawable.vector_union_pay
                    };

                    break;

                case MerchantCardType.Interact:

                    cardName = Localize.GetString(StringIds.STRING_CARDTYPE_INTERACT);

                    data = new ViewFourthLineModel()
                    {
                        //LeftIconImgResId = Resource.Drawable.vector_interac_logo
                    };

                    break;

                case MerchantCardType.Maestro:

                    cardName = Localize.GetString(StringIds.STRING_CARDTYPE_MAESTRO);

                    data = new ViewFourthLineModel()
                    {
                        //LeftIconImgResId = Resource.Drawable.vector_maestro_logo
                    };

                    break;

                case MerchantCardType.Troy:

                    cardName = Localize.GetString(StringIds.STRING_CARDTYPE_TROY);

                    data = new ViewFourthLineModel()
                    {
                        //LeftIconImgResId = Resource.Drawable.vector_troy_logo
                    };

                    break;
            }

            double dPercent = 0;
            bool fAdd = false;

            if (data != null && (creditCardAccepted != null || debitCardAccepted != null))
            {
                data.IsLeftIconVector = true;

                if (creditCardAccepted != null)
                {
                    lSurcharge = 10000;

                    if (lSurcharge != 0)
                    {
                        fAdd = true;

                        data.FirstLine_Title = cardName + " " + Localize.GetString(StringIds.STRING_SURCHARGE);

                        if (dPercent > 0)
                            data.FirstLine_Title += $" {(dPercent / 100).ToString("F2")}%";

                        data.FirstLine_Value = lSurcharge.ToFormatLocalCurrencyAmount();
                    }

                    lChequeAccountSurcharge = 1000;

                    if (lChequeAccountSurcharge != 0)
                    {
                        fAdd = true;

                        data.SecondLine_Title = cardName + " " + Localize.GetString(StringIds.STRING_CHEQUE);

                        if (dPercent > 0)
                            data.SecondLine_Title += $" {(dPercent / 100).ToString("F2")}%";

                        data.SecondLine_Value = lChequeAccountSurcharge.ToFormatLocalCurrencyAmount();
                    }

                    lSavingsAccountSurcharge = 1000;

                    if (lSavingsAccountSurcharge != 0)
                    {
                        fAdd = true;

                        data.ThirdLine_Title = cardName + " " + Localize.GetString(StringIds.STRING_SAVINGS);

                        if (dPercent > 0)
                            data.ThirdLine_Title += $" {(dPercent / 100).ToString("F2")}%";

                        data.ThirdLine_Value = lSavingsAccountSurcharge.ToFormatLocalCurrencyAmount();
                    }

                    lCreditAccountSurcharge = 2000;

                    if (lCreditAccountSurcharge != 0)
                    {
                        fAdd = true;

                        data.FourthLine_Title = cardName + " " + Localize.GetString(StringIds.STRING_CREDIT);

                        if (dPercent > 0)
                            data.FourthLine_Title += $" {(dPercent / 100).ToString("F2")}%";

                        data.FourthLine_Value = lCreditAccountSurcharge.ToFormatLocalCurrencyAmount();
                    }

                    if (!fAdd)
                        return null;
                }
                else if (debitCardAccepted != null)
                {
                    lSurcharge = 1000;

                    if (lSurcharge != 0)
                    {
                        fAdd = true;

                        data.FirstLine_Title = cardName + " " + Localize.GetString(StringIds.STRING_SURCHARGE);

                        if (dPercent > 0)
                            data.FirstLine_Title += $" {(dPercent / 100).ToString("F2")}%";

                        data.FirstLine_Value = lSurcharge.ToFormatLocalCurrencyAmount();
                    }

                    lChequeAccountSurcharge = 2000;

                    if (lChequeAccountSurcharge != 0)
                    {
                        fAdd = true;

                        data.SecondLine_Title = cardName + " " + Localize.GetString(StringIds.STRING_CHEQUE);

                        if (dPercent > 0)
                            data.SecondLine_Title += $" {(dPercent / 100).ToString("F2")}%";

                        data.SecondLine_Value = lChequeAccountSurcharge.ToFormatLocalCurrencyAmount();
                    }

                    lSavingsAccountSurcharge = 3000;

                    if (lSavingsAccountSurcharge != 0)
                    {
                        fAdd = true;

                        data.ThirdLine_Title = cardName + " " + Localize.GetString(StringIds.STRING_SAVINGS);

                        if (dPercent > 0)
                            data.ThirdLine_Title += $" {(dPercent / 100).ToString("F2")}%";

                        data.ThirdLine_Value = lSavingsAccountSurcharge.ToFormatLocalCurrencyAmount();
                    }

                    lCreditAccountSurcharge = 4000;

                    if (lCreditAccountSurcharge != 0)
                    {
                        fAdd = true;

                        data.FourthLine_Title = cardName + " " + Localize.GetString(StringIds.STRING_CREDIT);

                        if (dPercent > 0)
                            data.FourthLine_Title += $" {(dPercent / 100).ToString("F2")}%";

                        data.FourthLine_Value = lCreditAccountSurcharge.ToFormatLocalCurrencyAmount();
                    }
                }
            }

            if (fAdd)
                return data;
            else
                return null;
        }


        void ShowReceiptEmailAddressDialog()
        {
            DialogBuilder.Show(IPayDialog.RECEIPT_EMAIL_ADDRESS_DIALOG, StringIds.STRING_EMAIL_RECEIPT_LOWCASE, (iResult, args) =>
            {

            }, true, false);
        }

        void ShowEnterCellNumberDialog()
        {
            DialogBuilder.Show(IPayDialog.RECEIPT_TEXT_CELL_NUMBER_DIALOG, StringIds.STRING_CELL_NUMBER, (iResult, args) =>
            {

            }, true, false, new EnterCellNumberDlgData(string.Empty, string.Empty, StringIds.STRING_CANCEL, StringIds.STRING_SEND));
        }

        void ShowSplitReviewPaymentsDialog()
        {
            var data = new ReviewPaymentDialogModel();
            data.TotalBalance = 10732;
            data.TotalAmount = 53512;
            data.GuestName = "Table 21";
            data.TitlePaymentId = StringIds.STRING_PURCHASE;

            data.SplitItems = new List<POSSplitItem>();

            var posSplitItem1 = new POSSplitItem() { Id = 1 };
            posSplitItem1.TenderItems.Add(new POSTenderItem() { Amount = 10502, ApprovedTime = DateTime.Now, TenderName = "Jack Welsh" });
            posSplitItem1.TenderItems.Add(new POSTenderItem() { Amount = 10502, ApprovedTime = DateTime.Now, TenderName = "Jack Welsh" });
            data.SplitItems.Add(posSplitItem1);

            var posSplitItem2 = new POSSplitItem() { Id = 2 };
            posSplitItem2.TenderItems.Add(new POSTenderItem() { Amount = 10502, ApprovedTime = DateTime.Now, TenderName = "Alexie Smith" });
            posSplitItem2.TenderItems.Add(new POSTenderItem() { Amount = 10502, ApprovedTime = DateTime.Now, TenderName = "Alexie Smith" });
            data.SplitItems.Add(posSplitItem2);

            var posSplitItem3 = new POSSplitItem() { Id = 3 };
            posSplitItem3.TenderItems.Add(new POSTenderItem() { Amount = 10502, ApprovedTime = DateTime.Now, TenderName = "Paul" });
            posSplitItem3.TenderItems.Add(new POSTenderItem() { Amount = 10502, ApprovedTime = DateTime.Now, TenderName = "Paul" });
            data.SplitItems.Add(posSplitItem3);

            var posSplitItem4 = new POSSplitItem() { Id = 4 };
            posSplitItem4.TenderItems.Add(new POSTenderItem() { Amount = 10502, ApprovedTime = DateTime.Now, TenderName = "Thomas" });
            data.SplitItems.Add(posSplitItem4);

            var posSplitItem5 = new POSSplitItem() { Id = 4 };
            posSplitItem5.TenderItems.Add(new POSTenderItem() { Amount = 10502, ApprovedTime = DateTime.Now, TenderName = "Hilary" });
            data.SplitItems.Add(posSplitItem5);

            //var data = new ReviewPaymentDialogModel();
            //data.TotalBalance = 10732;
            //data.TotalAmount = 53512;
            //data.TableName = "Table 21";
            //data.TitlePaymentId = StringIds.STRING_PURCHASE;

            //data.SplitItems = new List<SplitItem>();
            //data.SplitItems.Add(new SplitItem() { Index = 1, GuestName = "Jack Welsh", Amount = 10502, IsMultipleTender = true });
            //data.SplitItems.Add(new SplitItem() { Index = 2, GuestName = "Alexie Smith", Amount = 10502, IsMultipleTender = false });
            //data.SplitItems.Add(new SplitItem() { Index = 3, GuestName = "Paul", Amount = 10502, IsMultipleTender = false });
            //data.SplitItems.Add(new SplitItem() { Index = 4, GuestName = "Thomas", Amount = 10502, IsMultipleTender = false });
            //data.SplitItems.Add(new SplitItem() { Index = 5, GuestName = "Hilary", Amount = 10502, IsMultipleTender = true });

            //TABLE_PAY_GUEST_SPLIT_PAYMENT_REVIEW_DIALOG
            var dialog = new SplitReviewPaymentsDialog(StringIds.STRING_REVIEW_PAYMENTS, null, data);
            dialog.DialogStyle = DialogStyle.FULLSCREEN;
            dialog.Show(this);
        }

        void ShowTicketSearchOptionsDialog()
        {
#if false
            POSTicketInfo searchData = new POSTicketInfo();
            var pullSetupDlgData = new StandardSetupDialogModel()
            {
                OKBtnCommandId = GlobalResource.SEARCH_BUTTON,
                OkBtnTitleId = StringIds.STRING_SEARCH,
            };

            searchData.TicketId = "12345";
            searchData.EmployeeId = 1;
            searchData.Reference = "6789";
            searchData.TableNumber = 54;
            searchData.GuestName = "Mr. Smith";

            pullSetupDlgData.Items.Add(new InputNumberFixedKeyboardEditModel()
            {
                PropertyName = nameof(searchData.TableNumber),
                TitleId = StringIds.STRING_TABLENUMBER,
                HeaderTitleId = StringIds.STRING_TABLENUMBER,
                FieldTitleId = StringIds.STRING_TABLENUMBER,
                Value = searchData.TableNumber
            });

            pullSetupDlgData.Items.Add(new InputNumberFixedKeyboardEditModel()
            {
                PropertyName = nameof(searchData.TicketId),
                TitleId = StringIds.STRING_TICKETNO,
                HeaderTitleId = StringIds.STRING_TICKETNO,
                FieldTitleId = StringIds.STRING_TICKETNO,
                Value = searchData.TicketId
            });

            pullSetupDlgData.Items.Add(new InputTextEditModel()
            {
                PropertyName = nameof(searchData.GuestName),
                TitleId = StringIds.STRING_GUEST_NAME,
                HeaderTitleId = StringIds.STRING_GUEST_NAME,
                FieldTitleId = StringIds.STRING_GUEST_NAME,
                Value = searchData.GuestName
            });

            pullSetupDlgData.Items.Add(new InputTextEditModel()
            {
                PropertyName = nameof(searchData.Reference),
                TitleId = StringIds.STRING_REFERENCE,
                HeaderTitleId = StringIds.STRING_REFERENCE,
                FieldTitleId = StringIds.STRING_REFERENCE,
                Value = searchData.Reference
            });

            DialogBuilder.Show(IPayDialog.TICKET_SEARCH_OPTIONS_DIALOG, StringIds.STRING_TABLE_PAY_TICKET, (iResult, args) =>
            {
                //TicketSearchOptionsDialog
            }, true, false, pullSetupDlgData);
#endif
        }

        void ShowIncreaseSplitDialog()
        {
            IncreaseSplitDialog adjustDialog = null;

            adjustDialog = new IncreaseSplitDialog(StringIds.STRING_INCREASE_MY_SPLIT_AMOUNT, (iResult, args) =>
            {
                adjustDialog.Dismiss();

            }, new AdjustSplitDlgData()
            {
                Reference = "Smith",
                Amount = 4000,
                MaxValue = 15000,
                AmountTitleId = StringIds.STRING_ADJUST_AMOUNT,
                MainBtnTitleId = StringIds.STRING_OK
            });

            adjustDialog.DialogStyle = DialogStyle.FULLSCREEN;

            adjustDialog.Show(CrossCurrentActivity.Current.Activity);
        }

        void ShowSplitPayDialog()
        {
            var splitItem = new SplitModel();

            splitItem.Items.Add(new SplitItem()
            {
                Amount = 1000,
                Reference = "LOI",
                Id = 1,
                IsPaid = false
            });

            splitItem.Items.Add(new SplitItem()
            {
                Amount = 2000,
                Reference = "KHA",
                Id = 2,
                IsPaid = true
            });

            splitItem.Items.Add(new SplitItem()
            {
                Amount = 3000,
                Reference = "DUY",
                Id = 3,
                IsPaid = true
            });

            splitItem.Items.Add(new SplitItem()
            {
                Amount = 4000,
                Reference = "LIEN",
                Id = 4,
                IsPaid = true
            });

            var data = new POSGuestBalanceDlgData()
            {
                TableId = 1,
                BalanceTotal = 150000,
                GuestName = "MARTIN",
                SplitItem = splitItem
            };

            DialogBuilder.Show(IPayDialog.SPLIT_PAY_DIALOG, StringIds.STRING_SPLIT_PAY, (iResult, args) =>
            {
                //SplitPayDialog
            }, true, false, data);
        }

        void ShowReviewPaymentDialog()
        {
            var tenderItems = new List<POSTenderItem>();
            tenderItems.Add(new POSTenderItem() { Amount = 10502, ApprovedTime = DateTime.Now, TenderName = "Wechat" });
            tenderItems.Add(new POSTenderItem() { Amount = 10502, ApprovedTime = DateTime.Now, TenderName = "Visa Credit" });
            tenderItems.Add(new POSTenderItem() { Amount = 10502, ApprovedTime = DateTime.Now, TenderName = "Alipay" });
            tenderItems.Add(new POSTenderItem() { Amount = 10502, ApprovedTime = DateTime.Now, TenderName = "Alipay" });
            tenderItems.Add(new POSTenderItem() { Amount = 10502, ApprovedTime = DateTime.Now, TenderName = "Visa Debit" });

            var data = new POSReviewPaymentsDlgData()
            {
                TenderItems = tenderItems,
                PurchaseTotal = 40000,
                TotalBalance = 50000,
                SubTitle = StringIds.STRING_ALL_GUESTS.GetString(),
                RightSubTitleId = StringIds.STRING_BALANCE
            };

            DialogBuilder.Show(IPayDialog.REVIEW_PAYMENTS_DIALOG, StringIds.STRING_REVIEW_PAYMENTS, (iResult, args) =>
            {
                //ReviewPaymentDialog
            }, true, false, data);
        }

        void ShowSelectOptionDialog()
        {
            var items = new List<SelectOptionItem>()
            {
                new SelectOptionItem()
                {
                    Command = GlobalResource.REVIEW_PAYMENTS_BUTTON,
                    TitleId = StringIds.STRING_REVIEW_PAYMENTS,
                    VectorIconResName = IconIds.VECTOR_SHOW_LIGHT,
                },
                new SelectOptionItem()
                {
                    Command = GlobalResource.EDIT_BUTTON,
                    TitleId = StringIds.STRING_EDIT_DETAILS,
                    VectorIconResName = IconIds.VECTOR_EDIT_GRAY_NO_BACKGROUND,
                },
            };

            var data = new SelectOptionDlgData();

            data.MenuItems = items;

            DialogBuilder.Show(IPayDialog.ACCESS_MENU_DIALOG, StringIds.STRING_REFERENCE_TYPE, (iResult, args) =>
            {
                //SelectOptionDialog
            }, true, true, data);
        }

        void ShowGuestBalanceDialog()
        {
            var data = new POSGuestBalanceDlgData()
            {
                BalanceTotal = 25000,
                GuestName = "Smith",
                TableId = 1,
            };

            DialogBuilder.Show(IPayDialog.GUEST_VIEW_BALANCE_DIALOG, StringIds.STRING_PAYMENT_AMOUNT, (iResult, args) =>
            {
                //GuestBalanceDialog
            }, true, false, data);
        }

        void ShowSelectGuestAccountDialog()
        {
            var data = new SelectGuestAccountDlgData()
            {
                TicketNumber = "12345",
                RefNumber = "12",
                RefTypeStringIds = StringIds.STRING_TABLE,
                TotalAmount = 25000,
                GuestItems = new List<GuestAccItemViewModel>()
            };


            data.GuestItems.Add(new GuestAccItemViewModel()
            {
                AvtUrl = "https://creazilla-store.fra1.digitaloceanspaces.com/icons/7912990/avatar-icon-md.png",
                Name = "Loi Truong",
                Id = 1,
                Number = "1",
                TotalAmount = 2000
            });

            data.GuestItems.Add(new GuestAccItemViewModel()
            {
                AvtUrl = "https://i.pngimg.me/thumb/f/720/comvecteezy420553.jpg",
                Name = "Duy Ha",
                Id = 2,
                Number = "2",
                TotalAmount = 2000
            });

            data.GuestItems.Add(new GuestAccItemViewModel()
            {
                AvtUrl = "https://cdn.iconscout.com/icon/free/png-512/free-avatar-369-456321.png?f=webp&w=256",
                Name = "Duy Ha",
                Id = 3,
                Number = "3",
                TotalAmount = 2000
            });

            data.GuestItems.Add(new GuestAccItemViewModel()
            {
                AvtUrl = "https://cdn.iconscout.com/icon/free/png-512/free-avatar-369-456321.png?f=webp&w=256",
                Name = "Huy Le",
                Id = 4,
                Number = "4",
                TotalAmount = 2000
            });

            DialogBuilder.Show(IPayDialog.SELECT_GUEST_ACCOUNT_DIALOG, StringIds.STRING_GUEST_ACCOUNT, (iResult, args) =>
            {
                //SelectGuestAccountDialog
            }, true, false, data);
        }

        void ShowSelectTablePayTicketsDialog()
        {
            var data = new List<ListTablePayItemViewModel>();

            data.Add(new ListTablePayItemViewModel()
            {
                Reference = "Jack Welsh",
                GuestAccCount = 1,
                Amount = 274140,
                TableNumber = 21,
                TicketNumber = "765323",
            });

            data.Add(new ListTablePayItemViewModel()
            {
                Reference = "Jack Welsh",
                GuestAccCount = 1,
                Amount = 274140,
                TableNumber = 21,
                TicketNumber = "765323",
            });

            data.Add(new ListTablePayItemViewModel()
            {
                Reference = "Jack Welsh",
                GuestAccCount = 1,
                Amount = 274140,
                TableNumber = 21,
                TicketNumber = "765323",
            });

            data.Add(new ListTablePayItemViewModel()
            {
                Reference = "Jack Welsh",
                GuestAccCount = 1,
                Amount = 274140,
                TableNumber = 21,
                TicketNumber = "765323",
            });

            var localSelectedTicketNumber = string.Empty;

            DialogBuilder.Show(IPayDialog.SELECT_TABLE_PAY_TICKET_DIALOG, StringIds.STRING_ALL_TICKETS, (iResult, args) =>
            {
                //SelectTablePayTicketsDialog

            }, true, false, data);
        }

        void ShowSelectTenderExtraAmountDialog(DialogCase caseDialog)
        {
#if false
            var dlgData = new SelectTenderExtraAmountDlgData();

            dlgData.TenderNumber = 5;

            dlgData.lAmount = 36000;

            dlgData.lCashout = 6000;

            dlgData.lPreCashout = 2000;

            dlgData.lTip = 500;

            dlgData.Donations = new PaymentDonations();
            dlgData.Donations.AddCharityItem("Charity 1", null, 100, 1);
            dlgData.Donations.AddCharityItem("Charity 2", null, 150, 1);

            //dlgData.PaymentVouchers = new PaymentVouchers() { lTotalVouchers = 1000 };

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    dlgData.fApply = true;
                    dlgData.TenderImgResId = IconIds.VECTOR_MASTER_CARD_BG_WITH_TEXT;

                    break;
                case DialogCase.CASE2:
                    dlgData.fApply = false;
                    dlgData.TenderImgResId = IconIds.VECTOR_CENTRA_PAY_ICON_TEXT_BG;

                    break;
            }

            string headerTitle = string.Format($"{StringIds.STRING_TENDER.GetString()} {dlgData.TenderNumber}");


            DialogBuilder.Show(IPayDialog.SELECT_TENDER_EXTRA_AMOUNT_DIALOG, headerTitle, (int iResult, object[] args) =>
            {
                //SelectTenderExtraAmountDialog
            }, true, false, dlgData);
#endif
        }

        void ShowGetAmountRefundAlipayWeChatDialog_01()
        {
            RefundAlipayWechatDlgData data = new RefundAlipayWechatDlgData()
            {
                szTransactionId = "4200000027201709294868542706",
                lAmount = 20000,
                lOrginalAmount = 40000
            };

            var fAlipay = true;
            var fManual = true;

            GetAmountRefundAlipayWeChatDialog dialog = new GetAmountRefundAlipayWeChatDialog(StringIds.STRING_WECHAT_REFUND_ONLY, null, data, fAlipay, fManual);
            dialog.DialogStyle = DialogStyle.FULLSCREEN;
            dialog.Show(this);
        }

        void ShowGetAmountRefundAlipayWeChatDialog_02()
        {
            var data = new RefundAlipayWechatDlgData()
            {
                szTransactionId = "4200000027201709294868542706",
                lAmount = 20000,
                lOrginalAmount = 40000
            };

            var fAlipay = true;
            var fManual = false;

            var dialog = new GetAmountRefundAlipayWeChatDialog(StringIds.STRING_WECHAT_REFUND_ONLY, null, data, fAlipay, fManual);
            dialog.DialogStyle = DialogStyle.FULLSCREEN;
            dialog.Show(this);
        }

        void EditTicket()
        {
#if false
            var viewModel = new StandardSetupDialogModel()
            {
                OKBtnCommandId = GlobalResource.SAVE_BUTTON,
                OkBtnTitleId = StringIds.STRING_SAVE,
                CancelBtnCommandId = GlobalResource.CANCEL_SUB_FLOW,
                CancelTitleId = StringIds.STRING_CANCEL
            };

            var data = new POSTicketEditModel()
            {
                OriginalTicketNumber = "1234567",
                NewData = new POSTicketInfo()
                {
                    TicketId = "1234567",
                    GuestName = "Smith",
                    Reference = "Table 1",
                    TableNumber = 1
                }
            };

            viewModel.Items.Add(new InputNumberFixedKeyboardEditModel()
            {
                PropertyName = nameof(data.NewData.TableNumber),
                TitleId = StringIds.STRING_TABLE,
                HeaderTitleId = StringIds.STRING_TABLE,
                FieldTitleId = StringIds.STRING_TABLE,
                Value = data.NewData.TableNumber
            });

            viewModel.Items.Add(new InputNumberFixedKeyboardEditModel()
            {
                PropertyName = nameof(data.NewData.TicketId),
                TitleId = StringIds.STRING_TICKETNO,
                HeaderTitleId = StringIds.STRING_TICKETNO,
                FieldTitleId = StringIds.STRING_TICKETNO,
                Value = data.NewData.TicketId
            });

            viewModel.Items.Add(new InputTextEditModel()
            {
                PropertyName = nameof(data.NewData.GuestName),
                TitleId = StringIds.STRING_GUEST_NAME,
                HeaderTitleId = StringIds.STRING_GUEST_NAME,
                FieldTitleId = StringIds.STRING_GUEST_NAME,
                Value = data.NewData.GuestName
            });

            viewModel.Items.Add(new InputTextEditModel()
            {
                PropertyName = nameof(data.NewData.Reference),
                TitleId = StringIds.STRING_REFERENCE,
                HeaderTitleId = StringIds.STRING_REFERENCE,
                FieldTitleId = StringIds.STRING_REFERENCE,
                Value = data.NewData.Reference
            });

            DialogBuilder.Show(IPayDialog.STANDARD_SETUP_DIALOG, StringIds.STRING_EDIT_DETAILS, (iResult, args) =>
            {
                //StandardSetupDialog
            }, true, false, viewModel);
#endif
        }

        void ShowConfirmClosingTableDialog()
        {
#if false
            //TicketSearchItemModel selectedTicket = new TicketSearchItemModel()
            //{
            //    Balance = 35000,
            //    EmployeeId = 1,
            //    TableNumber = 4,
            //    TicketNumber = "1234567",
            //    GuestName = "John",
            //    Reference = "Jack Welsh",
            //    GuestAccCount = 5,
            //    PurchaseTotal = 25000,
            //    Stage = TicketStage.Opened
            //};

            TicketResponse selectedTicket = new TicketResponse()
            {
                Balance = 35000,
                EmployeeId = 1,
                TableNumber = 4,
                TableAreaId = 1,
                OrderTypeId = "abc",
                GuestName = "John",
                Reference = "Jack Welsh",
                TicketId = "1234567",
                GuestAccounts = new List<GuestAccountResponse>() { new GuestAccountResponse() { Id = "1", Avatar = "dr_madison", Name = "Madison", Balance = 10000 } },
                Payments = new List<POSTicketPayment>() { new POSTicketPayment() { } }
            };

            DialogBuilder.Show(IPayDialog.CONFIRM_CLOSING_TABLE_DIALOG, StringIds.STRING_NOTIFICATION, (iResult, args) =>
            {
                //ConfirmClosingTableDialog
            }, true, false, selectedTicket);
#endif
        }

        void ShowGetTenderBalanceDialog()
        {
            GetTenderBalanceDlgData dlgData = new GetTenderBalanceDlgData();
            dlgData.PaidAmount = 35000;
            dlgData.PurchaseAmount = 50000;
            dlgData.index = 2;

            var iResult = DialogBuilder.Show(IPayDialog.GET_TENDER_BALANCE_DIALOG, StringIds.STRING_MULTI_TENDER, (int iResult, object[] args) =>
            {
                //GetTenderBalanceDialog
            }, true, false, dlgData);
        }

        void RefundOptions()
        {
            SelRefndOptDlgData data = new SelRefndOptDlgData();

            data.fShowLogout = false;
            data.iExitButton = 0;
            data.pIdSecurityUser = 1;
            data.FunctionButtons = new List<SelectButton>();

            data.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_EFT_REFUND,
                Title = StringIds.STRING_EFT_REFUND,
                idImage = IconIds.VECTOR_REFUND_MERCHANT_CARD,
                IdProcessor = 0,
                iCommand = GlobalResource.REFUND_EFT_REFUND_BUTTON
            });

            // NOTE: Not supported
            data.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_VOUCHER,
                Title = StringIds.STRING_VOUCHER,
                idImage = IconIds.VECTOR_VOUCHER,
                IdProcessor = 0,
                iCommand = GlobalResource.REFUND_VOUCHER_BUTTON
            });

            var fAliPay = true;

            if (fAliPay)
                data.FunctionButtons.Add(new SelectButton()
                {
                    iCommandLang = StringIds.STRING_ALIPAY,
                    Title = StringIds.STRING_ALIPAY,
                    idImage = IconIds.VECTOR_ALI_PAY,
                    IdProcessor = 0,
                    iCommand = GlobalResource.ALI_PAY_BUTTON
                });

            var fWePay = true;

            //Unsupported in this version.
            //if (DialogBuilder.Orientation == ServiceLocators.ScreenOrientation.Landscape)
            //    fWePay = false;

            if (fWePay)
                data.FunctionButtons.Add(new SelectButton()
                {
                    iCommandLang = StringIds.STRING_WEPAY,
                    Title = StringIds.STRING_WEPAY,
                    idImage = IconIds.VECTOR_WECHAT,
                    IdProcessor = 0,
                    iCommand = GlobalResource.WECHAT_PAY_BUTTON
                });

            // NOTE: Not supported
            data.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_REWARDS,
                Title = StringIds.STRING_REWARDS,
                idImage = IconIds.VECTOR_REWARDS,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_REWARD_BUTTON
            });

            data.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_TOP_UP,
                Title = StringIds.STRING_TOP_UP,
                idImage = IconIds.VECTOR_TOP_UP,
                IdProcessor = 0,
                iCommand = GlobalResource.REFUND_TOP_UP_BUTTON
            });

            DialogBuilder.Show(IPayDialog.REFUND_OPTION_DIALOG, StringIds.STRING_REFUND_OPTIONS, (iResult, args) =>
            {
                //RefundOptionsDialog
            }, true, false, data);
        }

        void GetRefundAccessCode()
        {
            DialogBuilder.Show(IPayDialog.REFUND_ACCESS_DIALOG, StringIds.STRING_ACCESSCODE, (iResult, args) =>
            {
                //AccessCodeEnterDialog
            }, true, false);
        }

        void ShowRefundSeachResultDialog()
        {
            var results = new List<ResultViewModel>();

            long amount = 10000;

            results.Add(new ResultViewModel()
            {
                DataValueString = "abc",
                Id = 1,
                IsActualTitle = true,
                IsRightTextBold = true,
                IsSpecial = true,
                RightIconId = Resource.Drawable.vector_info_gray,
                SubValue = "subvalue",
                Title = StringIds.STRING_TRANSACTIONID,
                Value = amount.ToFormatLocalCurrencyAmount(),
            });

            results.Add(new ResultViewModel()
            {
                DataValueString = "abc",
                Id = 2,
                IsActualTitle = true,
                IsRightTextBold = true,
                IsSpecial = true,
                RightIconId = Resource.Drawable.vector_info_gray,
                SubValue = "subvalue",
                Title = StringIds.STRING_TRANSACTIONID,
                Value = amount.ToFormatLocalCurrencyAmount(),
            });

            results.Add(new ResultViewModel()
            {
                DataValueString = "abc",
                Id = 3,
                IsActualTitle = true,
                IsRightTextBold = true,
                IsSpecial = true,
                RightIconId = Resource.Drawable.vector_info_gray,
                SubValue = "subvalue",
                Title = StringIds.STRING_TRANSACTIONID,
                Value = amount.ToFormatLocalCurrencyAmount(),
            });

            results.Add(new ResultViewModel()
            {
                DataValueString = "abc",
                Id = 4,
                IsActualTitle = true,
                IsRightTextBold = true,
                IsSpecial = true,
                RightIconId = Resource.Drawable.vector_info_gray,
                SubValue = "subvalue",
                Title = StringIds.STRING_TRANSACTIONID,
                Value = amount.ToFormatLocalCurrencyAmount(),
            });

            DialogBuilder.Show(IPayDialog.REFUND_SEARCH_RESULT_DIALOG, StringIds.STRING_TRANSACTION_LIST, (iResult, args) =>
            {
                //RefundSeachResultDialog
            }, true, false, results);
        }

        void ShowRefundNFCDialog()
        {
            var dialogData = new RefundNFCDlgData()
            {
                fAdvaceSearch = true,
                BottomTitleId = StringIds.STRING_NFC,
                TopTitleId = StringIds.STRING_NFC
            };

            DialogBuilder.Show(IPayDialog.REFUND_NFC_DIALOG, StringIds.STRING_NFC, (iResult, args) =>
            {
                //RefundNFCDialog
            }, true, false, dialogData);
        }

        void ShowRefundSearchDetailDialog()
        {
            RefundPurchaseDetailDlgData dlgData = new RefundPurchaseDetailDlgData()
            {
                CustomerName = "Smith",
                OriginalAmount = 10000,
                OriginalAuthCode = "1234",
                OriginalCardNumber = "1234 5678 9876",
                OriginalCardType = "Debit",
                OriginalCreatedBy = DateTimeOffset.Now,
                OriginalLastFourDigitCardNumber = "5678",
                OriginalRRNNumber = "1234",
                OriginalSTAN = "1234",
                OriginalTransactionId = "4200000027201709294868542706",
                Reference = 1,
                ReferenceNumber = "1234",
                RefundedAmount = 2000,
                RefundedAuthCode = "3344",
                RefundedCardNumber = "8877 6655 8877",
                RefundedCardType = "Debit",
                RefundedCreatedBy = DateTimeOffset.Now,
                RefundedLastFourDigitCardNumber = "1234",
                RefundedRRNNumber = "123456",
                RefundedSTAN = "1122",
                RefundedTransactionId = "123",
                RREF = "1234",
                Status = PaymentStatus.Refunded,
                PurchaseBalance = 15000,
                RefundCount = 3000,
                ProcessorName = "WPAY"
            };

            FunctionType functionType = FunctionType.Refund;

            DialogBuilder.Show(IPayDialog.REFUND_SEARCH_DETAILS_DIALOG, StringIds.STRING_REFUND_PURCHASE, (iResult, args) =>
            {
                //RefundSearchDetailDialog
            }, true, false, dlgData, functionType);
        }

        void ShowRefundListCardDialog()
        {
            var dlgData = new RefundListCardDlgData()
            {
                RefundAmount = 36000,
                payment = new Payment()
                {
                    DateTime = DateTime.Now,
                    AuthorizationExpiryDate = DateTime.Now.ToXDateTime().ToXDateStruct().ToXDate(),
                    szReferenceNumber = "12354",
                    Id = 1,
                    IdProcessor = 1,
                    lAmount = (int)10000,
                    lCashOut = (int)5000,
                    lTipAmount = (int)1000,
                    iCardType = CARDTYPE.CARD_VISA,
                    iAccountTypeCode = 2,
                    lszEndCardNumber = "1234",
                    szApprovalCode = "5544",
                    CustomerReferenceType = 1,
                    lszCustomerReference = "3456",
                    fRefunded = true,
                    szSTAN = "4455",
                    szCardHolderName = "David Smith",
                    iPaymentType = (ushort)1,
                    Donations = new PaymentDonations()
                    {
                        lTotalDonations = 1000,
                        Donations = new List<PaymentDonation>()
                        {
                            new PaymentDonation(){IdCharity = 1, lDonation=1000, Name="abc",StringIcon="ic_ads_1.png"},
                            new PaymentDonation(){IdCharity = 2, lDonation=1000, Name="abc",StringIcon="ic_ads_1.png"},
                            new PaymentDonation(){IdCharity = 3, lDonation=1000, Name="abc",StringIcon="ic_ads_1.png"},
                        }
                    },
                    szAuthorizationResponseCode = "1234",
                    szTransactionId = "4567",
                },
                cardIconString = CARDTYPE.CARD_VISA.GetIconDrawable(),
            };

            DialogBuilder.Show(IPayDialog.REFUND_LIST_CARD_DIALOG, StringIds.STRING_REFUND_PURCHASE, (iResult, args) =>
            {
                //RefundListCardDialog
            }, true, false, dlgData);
        }

        void ShowAdvancedSearchDialog()
        {
            TransactionFindModel model = new TransactionFindModel()
            {
                //Reference = ReferenceType.Invoice,
                ReferenceNumber = "12345",
                Amount = 50000,
                IsExactAmount = false,
                TransactionId = "1"
            };

            string RightButtonTextId = string.Empty;

            string Title = StringIds.STRING_ADVANCE_SEARCH;

            FunctionType iFunctionButton = FunctionType.WechatRefund;

            switch (iFunctionButton)
            {
                case FunctionType.Refund:

                    RightButtonTextId = StringIds.STRING_FIND_PURCHASE;

                    break;
                case FunctionType.AlipayRefund:

                    Title = StringIds.STRING_ALIPAY_SEARCH;

                    RightButtonTextId = StringIds.STRING_FIND_PURCHASE;
                    break;

                case FunctionType.WechatRefund:

                    Title = StringIds.STRING_WECHAT_SEARCH;

                    RightButtonTextId = StringIds.STRING_FIND_PURCHASE;

                    break;

                case FunctionType.PreAuthComplete:
                case FunctionType.PreAuthIncrement:
                case FunctionType.PreAuthPartial:
                case FunctionType.PreAuthCancel:
                case FunctionType.PreAuthDelayedCompletion:

                    RightButtonTextId = StringIds.STRING_FIND_PRE_AUTH;

                    break;

                case FunctionType.Reprint:

                case FunctionType.ReprintPreAuth:

                    RightButtonTextId = StringIds.STRING_FIND_RECEIPT;

                    break;
            }

            DialogBuilder.Show(IPayDialog.ADVANCED_SEARCH_DIALOG, Title, (iResult, args) =>
            {
                //AdvancedSearchDialog
            }, true, false, model, RightButtonTextId);
        }

        protected int ShowRefundReasonDialog()
        {
            RefundReasonDlgData dlgData = new RefundReasonDlgData()
            {
                Comment = "abcdef",
                RefundValue = 50000,
                SelectedCommand = 1,
                MenuItems = new List<AccessMenuItem>()
                {
                    new AccessMenuItem()
                    {
                        Command = (int)UtilEnum.RefundReason.None,
                        TitleId = StringIds.STRING_NONE,
                    },
                    new AccessMenuItem()
                    {
                        Command = (int)UtilEnum.RefundReason.ReturnedGoods,
                        TitleId = StringIds.STRING_RETURNED_GOODS,
                    },
                    new AccessMenuItem()
                    {
                        Command = (int)UtilEnum.RefundReason.CancelledPurchase,
                        TitleId = StringIds.STRING_CANCELLED_PURCHASE
                    },
                    new AccessMenuItem()
                    {
                        Command = (int)UtilEnum.RefundReason.CustomerService,
                        TitleId = StringIds.STRING_CUSTOMER_SERVICE
                    },
                    new AccessMenuItem()
                    {
                        Command = (int)UtilEnum.RefundReason.EmployeeError,
                        TitleId = StringIds.STRING_EMPLOYEE_ERROR
                    },
                    new AccessMenuItem()
                    {
                        Command = (int)UtilEnum.RefundReason.Other,
                        TitleId = StringIds.STRING_OTHER
                    }
                }
            };
            return DialogBuilder.Show(IPayDialog.REFUND_REASON_DIALOG, StringIds.STRING_REFUND_REASON, (iResult, args) =>
            {
                //RefundReasonDialog
            }, true, false, dlgData);
        }

        void ShowRefundPurchaseListItemsDialog()
        {
#if true
            long amount = 10000;
            long lCashOut = 10000;
            long lDonation = 10000;
            long lTipAmount = 2000;
            RefundPurchaseListItemsDlgData dlgData = new RefundPurchaseListItemsDlgData()
            {
                Amount = 60000,
                ListPurchase = new List<LeftRightTextCheckIconModel>()
                {
                    new LeftRightTextCheckIconModel()
                    {
                        Id = 1,
                        Title = StringIds.STRING_PURCHASE,
                        Value = amount.ToFormatLocalCurrencyAmount(),
                        IsChecked = true,
                        IsTopRadiusBackground = true
                    },
                    new LeftRightTextCheckIconModel()
                    {
                        Id = 2,
                        Title = StringIds.STRING_CASHOUT,
                        Value = lCashOut.ToFormatLocalCurrencyAmount(),
                        IsChecked = true
                    },
                    new LeftRightTextCheckIconModel()
                    {
                        Id = 3,
                        IsActualTitle = false,
                        Title = StringIds.STRING_DONATION,
                        Value = lDonation.ToFormatLocalCurrencyAmount(),
                        IsChecked = true
                    },
                    new LeftRightTextCheckIconModel()
                    {
                        Id = 4,
                        Title = StringIds.STRING_TIP,
                        Value = lTipAmount.ToFormatLocalCurrencyAmount(),
                        IsChecked = true
                    },
                    new LeftRightTextCheckIconModel()
                    {
                        IsActualTitle = true,
                        Title = Localize.GetString(StringIds.STRING_SALESSUMMARY_TOTALREFUND).ToUpper(),
                        Value = amount.ToFormatLocalCurrencyAmount(),
                        HasCheckbox = false,
                        HasBottomLine = false,
                        IsBoldAll = true,
                        IsBottomRadiusBackground = true
                    }
                }
            };

            DialogBuilder.Show(IPayDialog.REFUND_PURCHASE_LIST_ITEMS, StringIds.STRING_REFUND_PURCHASE, (iResult, args) =>
            {
                //RefundPurchaseListItemsDialog
            }, true, false, dlgData);
#endif
        }

        void ShowRefundTypes()
        {
#if true
            var generalType = new List<GenericType>()
            {
                new GenericType()
                {
                     Icon = IconIds.VECTOR_REFUND_PURCHASE,
                     lszText =  StringIds.STRING_REFUND_PURCHASE,
                     Id = GlobalResource.FNC_REFUND_PURCHASE,
                },
                new GenericType()
                {
                     Icon = IconIds.VECTOR_REFUND_ONLY,
                     //lszText =  StringIds.STRING_REFUND_ONLY,
                     lszText =  StringIds.STRING_REFUND,
                     Id = GlobalResource.FNC_REFUND_ONLY,
                },
            };

            DialogBuilder.Show(IPayDialog.REFUND_SELECT_TYPE_DIALOG, StringIds.STRING_REFUND_TITLE, (iResult, args) =>
            {
                //DynamicOptionDialog
            }, true, false, generalType);
#endif
        }

        void ShowManualScanQRCodeDialog()
        {
#if true
            string IdDlgTitle = string.Empty;

            ManualScanQRCodeDlgData dlgData = new ManualScanQRCodeDlgData()
            {
                GuideTitleId = StringIds.STRING_PLACE_SCAN_CODE_INSIDE_THE_SCAN_AREA,
                ScanTitleId = StringIds.STRING_SCAN_QR_CODE,
                AboveScanViewTitleId = StringIds.STRING_FIND_PURCHASE,
                ManualTitleId = StringIds.STRING_MANUAL_ENTER,
                ManualCommand = 0,
                ManualIconId = string.Empty,
                fScanAlipayWechat = true
            };

            IdDlgTitle = StringIds.STRING_REFUND_PURCHASE;

            DialogBuilder.Show(IPayDialog.SCAN_QRCODE_DIALOG, IdDlgTitle, (iResult, args) =>
            {

                //ManualScanQRCodeDialog
            }, true, false, dlgData);
#endif
        }

        void ShowFindPurchaseOptionDialog(DialogCase caseDialog)
        {
#if true
            FunctionType functionType = FunctionType.Refund;
            GiftProcessorType giftType = GiftProcessorType.None;
            TransactionFindModel findModel = new TransactionFindModel();
            string IdDlgTitle = string.Empty;

            TransactionFindModel localModel = findModel;
            FindPurchaseOptionDlgData dlgData = new FindPurchaseOptionDlgData();

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    functionType = FunctionType.Refund;
                    giftType = GiftProcessorType.None;
                    findModel = new TransactionFindModel()
                    {
                        ReferenceId = 1,
                        ReferenceNumber = "1234",
                        Amount = 50000,
                        IsExactAmount = false,
                        AuthCode = "1234",
                        STAN = "1234",
                        Last4Digit = "1234"
                    };
                    break;
                case DialogCase.CASE2:
                    functionType = FunctionType.Refund;
                    giftType = GiftProcessorType.None;
                    findModel = new TransactionFindModel()
                    {
                        ReferenceId = 1,
                        ReferenceNumber = "1234",
                        Amount = 50000,
                        IsExactAmount = false,
                        AuthCode = "1234",
                        STAN = "1234",
                        Last4Digit = "1234"
                    };
                    break;
            }

            var isOtherPayRefund = PaymentProcessors.IsOtherPayRefund(functionType);

            var isPreauthFamily = PaymentProcessors.IsPreauthFamily(functionType) || functionType == FunctionType.PreAuthEditDetails;

            findModel.fShowBottomBtn = giftType != GiftProcessorType.Ezipay
                ? isOtherPayRefund || functionType == FunctionType.Refund || PaymentProcessors.IsVoidFamily(functionType) || isPreauthFamily || functionType == FunctionType.RefundPreAuthComplete
                : false;

            if (isOtherPayRefund)
            {
                if (giftType != GiftProcessorType.Ezipay)
                {
                    var referenceTypeModel = new SingleSelectEditModel()
                    {
                        TitleId = StringIds.STRING_REFERENCE_TYPE,
                        Value = findModel.ReferenceId,
                        PropertyName = nameof(TransactionFindModel.ReferenceId),
                    };

                    var referenceTypes = new List<RadioEditModel>();

                    referenceTypes.Add(new RadioEditModel()
                    {
                        GroupName = nameof(TransactionFindModel.ReferenceId),
                        TitleId = StringIds.STRING_NONE,
                        Identifier = 0,
                    });

                    //
                    referenceTypes.Add(new RadioEditModel()
                    {
                        GroupName = nameof(TransactionFindModel.ReferenceId),
                        TitleId = StringIds.STRING_NONE,
                        Identifier = 1,
                    });

                    referenceTypes.Add(new RadioEditModel()
                    {
                        GroupName = nameof(TransactionFindModel.ReferenceId),
                        TitleId = StringIds.STRING_NONE,
                        Identifier = 2,
                    });

                    referenceTypeModel.SetItems(referenceTypes);

                    dlgData.Items.Add(referenceTypeModel);
                }

                dlgData.Items.Add(new InputTextEditModel() // changed
                {
                    TitleId = StringIds.STRING_ENTER_TXN_ID,
                    Value = findModel.ReferenceNumber,
                    IsEnabled = true,
                    PropertyName = nameof(TransactionFindModel.ReferenceNumber),
                    SpanSize = 1
                });
            }
            else if (functionType == FunctionType.Refund || PaymentProcessors.IsVoidFamily(functionType) || isPreauthFamily || functionType == FunctionType.RefundPreAuthComplete)
            {
                var referenceTypes = new List<RadioEditModel>();
                referenceTypes.Add(new RadioEditModel()
                {
                    GroupName = nameof(TransactionFindModel.ReferenceId),
                    TitleId = StringIds.STRING_NONE,
                    Identifier = 0,
                    Value = findModel.ReferenceId == 0
                });

                if (GlobalData.GlobalSystemRec?.ReferenceTypeDict?.Any() ?? false)
                {
                    foreach (var kv in GlobalData.GlobalSystemRec.ReferenceTypeDict)
                    {
                        referenceTypes.Add(new RadioEditModel()
                        {
                            GroupName = nameof(TransactionFindModel.ReferenceId),
                            TitleId = kv.Value.Name,
                            Identifier = kv.Value.Id,
                            Value = kv.Value.Id == findModel.ReferenceId
                        });
                    }
                }

                var refTypeCodeModel = new LeftSingleSelectRightInputNumberModel()
                {
                    TitleId = StringIds.STRING_REFERENCE_TYPE,
                    Value = findModel.ReferenceId,
                    PropertyName = nameof(TransactionFindModel.ReferenceId),
                    LeftItems = referenceTypes,
                    RightTitleId = StringIds.STRING_REFERENCE_CODE,
                    RightValue = findModel.ReferenceNumber,
                    RightPropertyName = nameof(TransactionFindModel.ReferenceNumber),
                    IsEnabled = true
                };

                dlgData.Items.Add(refTypeCodeModel);

                var authCodeModel = new InputNumberAndTextFixedKeyboardEditModel()
                {
                    TitleId = StringIds.STRING_AUTHCODE,
                    Value = findModel.AuthCode,
                    IsEnabled = true,
                    PropertyName = nameof(TransactionFindModel.AuthCode),
                    SpanSize = 1
                };

                dlgData.Items.Add(authCodeModel);
            }
            else
            {
                dlgData.Items.Add(new InputAmountEditModel()
                {
                    TitleId = StringIds.STRING_AMOUNT,
                    PropertyName = nameof(TransactionFindModel.Amount),
                    Value = findModel.Amount,
                    SpanSize = 1
                });

                dlgData.Items.Add(new SwitcherEditModel()
                {
                    TitleId = StringIds.STRING_EXACT_AMOUNT,
                    PropertyName = nameof(TransactionFindModel.IsExactAmount),
                    Value = findModel.IsExactAmount,
                    SpanSize = 1
                });


                var endCardNumb = new InputNumberFixedKeyboardEditModel()
                {
                    TitleId = StringIds.STRING_LAST_FOUR_DIGITS,
                    Value = findModel.Last4Digit,
                    MaxLength = 4,
                    PropertyName = nameof(TransactionFindModel.Last4Digit),
                    SpanSize = 1
                };

                dlgData.Items.Add(endCardNumb);

                var authCodeModel = new InputNumberAndTextFixedKeyboardEditModel()
                {
                    TitleId = StringIds.STRING_AUTHCODE,
                    Value = findModel.AuthCode,
                    IsEnabled = true,
                    PropertyName = nameof(TransactionFindModel.AuthCode),
                    SpanSize = 1
                };

                dlgData.Items.Add(authCodeModel);

                var stanModel = new InputNumberFixedKeyboardEditModel()
                {
                    TitleId = StringIds.STRING_STAN,
                    Value = findModel.STAN,
                    IsEnabled = true,
                    PropertyName = nameof(TransactionFindModel.STAN),
                    SpanSize = 1
                };

                dlgData.Items.Add(stanModel);

                var refModel = new InputTextEditModel()
                {
                    TitleId = StringIds.STRING_CUSTOMERREF,
                    Value = findModel.ReferenceNumber,
                    IsEnabled = true,
                    PropertyName = nameof(TransactionFindModel.ReferenceNumber)
                };

                dlgData.Items.Add(refModel);
            }

            switch (functionType)
            {
                case FunctionType.RefundPreAuthComplete:

                    IdDlgTitle = StringIds.STRING_REFUND_PREAUTH_COMPLETE;

                    dlgData.TopTitleId = StringIds.STRING_FIND_PREAUTH_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_VIEW_LIST;

                    dlgData.fQrCode = dlgData.fAdvancedSearch = dlgData.fViewList = dlgData.fCardSearch = true;

                    break;

                case FunctionType.Refund:

                    IdDlgTitle = StringIds.STRING_REFUND_PURCHASE;

                    dlgData.TopTitleId = StringIds.STRING_FIND_PURCHASE_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_VIEW_LIST;

                    dlgData.fQrCode = dlgData.fAdvancedSearch = dlgData.fViewList = dlgData.fCardSearch = true;

                    break;

                case FunctionType.VoidPurchase:
                case FunctionType.VoidPreAuthComplete:
                case FunctionType.VoidPreAuth:
                case FunctionType.VoidRefundCredit:
                case FunctionType.Void:

                    IdDlgTitle = StringIds.STRING_VOID;

                    dlgData.TopTitleId = StringIds.STRING_FIND_PURCHASE_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_VIEW_LIST;

                    dlgData.fQrCode = dlgData.fAdvancedSearch = dlgData.fViewList = dlgData.fCardSearch = true;

                    break;

                case FunctionType.PreAuthEditDetails:

                    IdDlgTitle = StringIds.STRING_EDIT_PRE_AUTH_DETAILS;

                    dlgData.TopTitleId = StringIds.STRING_FIND_PREAUTH_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_VIEW_LIST;

                    dlgData.fQrCode = dlgData.fAdvancedSearch = dlgData.fViewList = dlgData.fCardSearch = true;

                    break;

                case FunctionType.GiftRefund:

                    IdDlgTitle = StringIds.STRING_REFUNDREFERENCE_TITLE;

                    dlgData.TopTitleId = StringIds.STRING_REFERENCE_CODE;

                    dlgData.RightBtnTitleId = StringIds.STRING_OK;

                    if (giftType == GiftProcessorType.Ezipay)
                    {
                        dlgData.ProcessorLogo = IconIds.VECTOR_OTHERPAY_EZIPAY;
                    }

                    break;

                case FunctionType.GiftCompletion:

                    IdDlgTitle = functionType.ToStringId();

                    dlgData.TopTitleId = StringIds.STRING_FIND_PREAUTH_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_FIND_PRE_AUTH;

                    if (giftType == GiftProcessorType.Ezipay)
                    {
                        dlgData.ProcessorLogo = IconIds.VECTOR_OTHERPAY_EZIPAY;
                        dlgData.TopTitleId = StringIds.STRING_TXN_ID;
                        dlgData.RightBtnTitleId = StringIds.STRING_SEARCH;
                    }

                    break;

                case FunctionType.OpenTab:

                case FunctionType.CloseTab:

                    IdDlgTitle = functionType == FunctionType.OpenTab ? StringIds.STRING_OPEN_TAB : StringIds.STRING_CLOSE_TAB;

                    dlgData.TopTitleId = StringIds.STRING_FIND_OPEN_TAB;

                    dlgData.RightBtnTitleId = StringIds.STRING_FIND_OPEN_TAB;

                    break;

                case FunctionType.ReprintPreAuth:

                    IdDlgTitle = StringIds.STRING_REPRINT_RECEIPT;

                    dlgData.TopTitleId = StringIds.STRING_FIND_PREAUTH_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_FIND_PRE_AUTH;

                    break;

                case FunctionType.ReprintPreAuthPending:

                    IdDlgTitle = StringIds.STRING_PRINT_PENDING_HOSPITALITY;

                    dlgData.TopTitleId = StringIds.STRING_FIND_PENDING_HOSPITALITY_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_FIND_PRE_AUTH;

                    break;

                case FunctionType.Reprint:

                    IdDlgTitle = StringIds.STRING_REPRINT_RECEIPT;

                    dlgData.TopTitleId = StringIds.STRING_SEARCH_PAYMENTS;

                    dlgData.RightBtnTitleId = StringIds.STRING_SEARCH_PAYMENTS;

                    break;

                case FunctionType.AlipayRefund:

                    IdDlgTitle = StringIds.STRING_ALIPAY_REFUND_PURCHASE;

                    dlgData.TopTitleId = StringIds.STRING_SEARCH_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_FIND_PURCHASE;

                    dlgData.fQrCode = dlgData.fAdvancedSearch = dlgData.fViewList = true;

                    dlgData.IsShowTopTitle = false;

                    break;

                case FunctionType.WechatRefund:

                    IdDlgTitle = StringIds.STRING_WECHAT_REFUND_PURCHASE;

                    dlgData.TopTitleId = StringIds.STRING_SEARCH_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_FIND_PURCHASE;

                    dlgData.fQrCode = dlgData.fAdvancedSearch = dlgData.fViewList = true;

                    dlgData.IsShowTopTitle = false;

                    break;

                case FunctionType.CentrapayRefund:

                    IdDlgTitle = StringIds.STRING_CENTRAPAY_REFUND_PURCHASE;

                    dlgData.TopTitleId = StringIds.STRING_SEARCH_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_FIND_PURCHASE;

                    dlgData.fQrCode = dlgData.fAdvancedSearch = dlgData.fViewList = true;

                    dlgData.IsShowTopTitle = false;

                    break;

                case FunctionType.DirectPayRefund:

                    IdDlgTitle = StringIds.STRING_DIRECT_PAY_REFUND;

                    dlgData.TopTitleId = StringIds.STRING_SEARCH_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_FIND_PURCHASE;

                    dlgData.fQrCode = dlgData.fAdvancedSearch = dlgData.fViewList = true;

                    dlgData.IsShowTopTitle = false;

                    break;

                case FunctionType.PreAuthDelayedCompletion:
                case FunctionType.PreAuthIncrement:
                case FunctionType.PreAuthPartial:
                case FunctionType.PreAuthCancel:
                case FunctionType.PreAuthComplete:
                case FunctionType.PreAuthCardVerification:
                case FunctionType.PreAuthCompleteInquiry:
                case FunctionType.PreAuthInquiry:
                case FunctionType.PreAuthExtend:
                case FunctionType.PreAuthReversal:
                case FunctionType.EzipayCompletion:

                    IdDlgTitle = StringIds.STRING_FIND_PRE_AUTH;

                    dlgData.TopTitleId = StringIds.STRING_FIND_PURCHASE_OPTIONS;

                    dlgData.RightBtnTitleId = StringIds.STRING_FIND_PRE_AUTH;

                    dlgData.fQrCode = dlgData.fAdvancedSearch = dlgData.fViewList = dlgData.fCardSearch = true;

                    if (functionType == FunctionType.PreAuthComplete)
                    {
                        dlgData.fManualFinalCompletion = true;
                    }

                    break;

                default:

                    break;
            }

            DialogBuilder.Show(IPayDialog.SEARCH_OPTION_DIALOG, IdDlgTitle, (iResult, args) =>
            {
                //FindPurchaseOptionDialog
            }, true, false, dlgData, findModel);
#endif
        }

        void ShowSearchFilterOptionsDialog()
        {
            FunctionType functionType = FunctionType.AlipayRefund;

            TransactionFindModel dlgData = new TransactionFindModel();

            string RightButtonTextId = string.Empty;

            switch (functionType)
            {
                case FunctionType.Refund:
                case FunctionType.AlipayRefund:
                case FunctionType.WechatRefund:

                    RightButtonTextId = StringIds.STRING_FIND_PURCHASE;

                    break;

                case FunctionType.PreAuthComplete:
                case FunctionType.PreAuthIncrement:
                case FunctionType.PreAuthPartial:
                case FunctionType.PreAuthCancel:
                case FunctionType.PreAuthDelayedCompletion:

                    RightButtonTextId = StringIds.STRING_FIND_PRE_AUTH;

                    break;

                case FunctionType.CloseTab:
                case FunctionType.OpenTab:

                    RightButtonTextId = StringIds.STRING_FIND_OPEN_TAB;

                    break;

                case FunctionType.Reprint:

                case FunctionType.ReprintPreAuth:

                    RightButtonTextId = StringIds.STRING_FIND_RECEIPT;

                    break;

                default:

                    break;
            }

            DialogBuilder.Show(IPayDialog.SEARCH_FILTER_OPTIONS_DIALOG, StringIds.STRING_VIEW_LIST, (iResult, args) =>
            {
                //SearchFilterOptionsDialog
            }, true, false, dlgData, RightButtonTextId, functionType);

        }

        void SetupMenu()
        {
            bool fDumpDb = true;

            var menuItems = new SelFncDlgData()
            {
                iPage = 0,
                iMaxPage = 4,
                iMinPage = 1,
                pIdProcessor = 0,
                fShowLogout = false,
                fGrid = false,
                fModeDisplay = false,
                pIdSecurityUser = 0,
            };

            menuItems.FunctionButtons = new List<SelectButton>();

            menuItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_INFO,
                Title = StringIds.STRING_INFO,
                idImage = IconIds.VECTOR_INFO,
                IdProcessor = 0,
                iCommand = GlobalResource.INFO_BUTTON
            });

            menuItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_SETUP,
                Title = StringIds.STRING_SETUP,
                idImage = IconIds.VECTOR_SETUP,
                IdProcessor = 0,
                iCommand = GlobalResource.SETUP_BUTTON
            });

            //menuItems.FunctionButtons.Add(new SelectButton()
            //{
            //    iCommandLang = StringIds.STRING_ADVANCE_SETUP,
            //    Title = StringIds.STRING_ADVANCE_SETUP,
            //    idImage = IconIds.VECTOR_AUTO_SETUP,
            //    IdProcessor = 0,
            //    iCommand = GlobalResource.ADMIN_SETUP_BUTTON
            //});

            menuItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = fDumpDb ? StringIds.STRING_DUMP_LOGS_AND_DATABASES : StringIds.STRING_DUMP_LOGS,
                Title = fDumpDb ? StringIds.STRING_DUMP_LOGS_AND_DATABASES : StringIds.STRING_DUMP_LOGS,
                idImage = IconIds.VECTOR_TEM_UPDATE,
                IdProcessor = 0,
                iCommand = GlobalResource.UPLOAD_LOGS
            });

            menuItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = string.Empty,
                Title = "Close POS Intergrated Mode",
                idImage = IconIds.VECTOR_EXIT,
                IdProcessor = 0,
                iCommand = GlobalResource.EXIT_POS_INTEGRATE
            });

            menuItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_EXIT,
                Title = StringIds.STRING_EXIT,
                idImage = IconIds.VECTOR_EXIT,
                IdProcessor = 0,
                iCommand = GlobalResource.EXIT_BUTTON
            });

            DialogBuilder.Show(IShellDialog.MENU_DIALOG, StringIds.STRING_MENU, (iResult, args) =>
            {
                //MenuDialog
            }, true, false, menuItems);
        }

        void SetupInfo()
        {
            var infoItems = new SelFncDlgData()
            {
                iPage = 0,
                iMaxPage = 4,
                iMinPage = 1,
                pIdProcessor = 0,
                fShowLogout = false,
                fGrid = false,
                pIdSecurityUser = 0
            };

            infoItems.FunctionButtons = new List<SelectButton>();

            infoItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_SETUP_MERCHANTINFO,
                Title = StringIds.STRING_SETUP_MERCHANTINFO,
                idImage = IconIds.VECTOR_MERCHANT_INFO,
                IdProcessor = 0,
                iCommand = GlobalResource.OK_BUTTON
            });

            infoItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_SECURITY_INFO,
                Title = StringIds.STRING_SECURITY_INFO,
                idImage = IconIds.VECTOR_SECURITY_INFO,
                IdProcessor = 0,
                iCommand = GlobalResource.OK_BUTTON + 1000
            });

            infoItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_TERMINAL_INFO,
                Title = StringIds.STRING_TERMINAL_INFO,
                idImage = IconIds.VECTOR_TERMINAL_INFO,
                IdProcessor = 0,
                iCommand = GlobalResource.OK_BUTTON + 2000
            });

            infoItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_PRINT_TERMINAL_INFO,
                Title = StringIds.STRING_PRINT_TERMINAL_INFO,
                idImage = IconIds.VECTOR_PRINT_TERMINAL_INFO,
                IdProcessor = 0,
                iCommand = GlobalResource.OK_BUTTON + 3000
            });

            DialogBuilder.Show(IShellDialog.MENU_DIALOG, StringIds.STRING_INFO, (iResult, args) =>
            {
                //MenuDialog
            }, true, false, infoItems);
        }

        void MerchantInfo()
        {
            var dataMerchant = new StandardSetupDialogModel()
            {
                OKBtnCommandId = GlobalResource.OK_BUTTON,
                OkBtnTitleId = "",
                Items = new List<BaseEditModel>()
                {
                    new InputNumberEditModel()
                    {
                        TitleId = StringIds.STRING_TERMINAL_ID,
                        Value =  "123456",
                        IsEnabled = false
                    },
                    new InputNumberEditModel()
                    {
                        TitleId = StringIds.STRING_MERCHANT_ID,
                        Value = "123456",
                        IsEnabled = false
                    }
                }
            };

            DialogBuilder.Show(IPayDialog.STANDARD_SETUP_DIALOG, StringIds.STRING_SETUP_MERCHANTINFO, (iResult, args) =>
            {
                //StandardSetupDialog
            }, true, false, dataMerchant);
        }

        void ShowSecurityInfo()
        {
            var dataSecurity = new StandardSetupDialogModel()
            {
                OKBtnCommandId = GlobalResource.OK_BUTTON,
                OkBtnTitleId = "",
                Items = new List<BaseEditModel>()
                {
                    new InputTextEditModel()
                    {
                        TitleId = StringIds.STRING_KEK_1_KVC,
                        Value =  "ACD765",
                        IsEnabled = false
                    },
                    new InputNumberEditModel()
                    {
                        TitleId = StringIds.STRING_KEK_2_KVC,
                        Value =  "ACD765",
                        IsEnabled = false
                    },
                    new InputNumberEditModel()
                    {
                        TitleId = StringIds.STRING_TSEK_KVC,
                        Value = "ACD765",
                        IsEnabled = false
                    }
                }
            };

            DialogBuilder.Show(IPayDialog.STANDARD_SETUP_DIALOG, StringIds.STRING_SECURITY_INFO, (iResult, args) =>
            {
                //StandardSetupDialog
            }, true, false, dataSecurity);
        }

        void ShowTerminalInfo()
        {
            var dataTerminal = new StandardSetupDialogModel()
            {
                OKBtnCommandId = GlobalResource.OK_BUTTON,
                OkBtnTitleId = "",
                Items = new List<BaseEditModel>()
                {
                    new InputNumberEditModel()
                    {
                        TitleId = StringIds.STRING_TERMINAL_SOFTWARE_VERSION,
                        Value = "PX78UIOI8976",
                        IsEnabled = false
                    },
                    new InputNumberEditModel()
                    {
                        TitleId = StringIds.STRING_TERMINAL_SERIAL_NUMBER,
                        Value = "PX78UIOI8976",
                        IsEnabled = false
                    },
                    new InputTextEditModel()
                    {
                        TitleId = StringIds.STRING_PIN_PAD_SOFTWARE_VERSION,
                        Value = "PX78UIOI8976",
                        IsEnabled = false
                    },
                    new InputTextEditModel()
                    {
                        TitleId = StringIds.STRING_PIN_PAD_SERIAL_NUMBER,
                        Value = "PX78UIOI8976",
                        IsEnabled = false
                    }
                }
            };

            DialogBuilder.Show(IPayDialog.STANDARD_SETUP_DIALOG, StringIds.STRING_TERMINAL_INFO, (iResult, args) =>
            {
                //StandardSetupDialog
            }, true, false, dataTerminal);
        }

        void ShowPrintHeaderSetup()
        {
            var printerHeaderSetupDlgData = new StandardSetupDialogModel()
            {
                Items = new List<BaseEditModel>()
                {
                    new SwitcherEditModel()
                    {
                        TitleId = StringIds.STRING_ENABLED,
                        FieldTitleId = nameof(MerchantPrintMessages.fPrinterHeaderEnable),
                        Value = true
                    },
                    new InputTextEditModel()
                    {
                        TitleId = StringIds.STRING_MESSAGES_LINE1,
                        HeaderTitleId = StringIds.STRING_PRINT_HEADER,
                        FieldTitleId = StringIds.STRING_MESSAGES_LINE1,
                        Value = "Thank you for shopping"
                    },
                    new InputTextEditModel()
                    {
                        TitleId = StringIds.STRING_MESSAGES_LINE2,
                        HeaderTitleId = StringIds.STRING_PRINT_HEADER,
                        FieldTitleId = StringIds.STRING_MESSAGES_LINE2,
                        Value = "Thank you for shopping"
                    },
                    new InputTextEditModel()
                    {
                        TitleId = StringIds.STRING_MESSAGES_LINE3,
                        HeaderTitleId = StringIds.STRING_PRINT_HEADER,
                        FieldTitleId = StringIds.STRING_MESSAGES_LINE3,
                        Value = "Thank you for shopping"
                    },
                    new InputTextEditModel()
                    {
                        TitleId = StringIds.STRING_MESSAGES_LINE4,
                        HeaderTitleId = StringIds.STRING_PRINT_HEADER,
                        FieldTitleId = StringIds.STRING_MESSAGES_LINE4,
                        Value = "Thank you for shopping"
                    },
                    new InputTextEditModel()
                    {
                        TitleId = StringIds.STRING_MESSAGES_LINE5,
                        HeaderTitleId = StringIds.STRING_PRINT_HEADER,
                        FieldTitleId = StringIds.STRING_MESSAGES_LINE5,
                        Value = "Thank you for shopping"
                    },
                    new InputTextEditModel()
                    {
                        TitleId = StringIds.STRING_MESSAGES_LINE6,
                        HeaderTitleId = StringIds.STRING_PRINT_HEADER,
                        FieldTitleId = StringIds.STRING_MESSAGES_LINE6,
                        Value = "Thank you for shopping"
                    }
                }
            };

            DialogBuilder.Show(IPayDialog.STANDARD_SETUP_DIALOG, StringIds.STRING_PRINT_HEADER, (iResult, args) =>
            {
                //StandardSetupDialog
            }, true, false, printerHeaderSetupDlgData);
        }

        void ShowPullConnections()
        {
            var pullSetupDlgData = new StandardSetupDialogModel()
            {
                OKBtnCommandId = GlobalResource.OK_BUTTON,
                OkBtnTitleId = StringIds.STRING_SAVE
            };

            pullSetupDlgData.Items.Add(new InputIPEditModel()
            {
                TitleId = StringIds.STRING_IPADDRESS,
                HeaderTitleId = StringIds.STRING_IPADDRESS,
                FieldTitleId = StringIds.STRING_IPADDRESS,
                Value = "192.168.0.123",
                PropertyName = null
            });

            pullSetupDlgData.Items.Add(new InputNumberFixedKeyboardEditModel()
            {
                TitleId = StringIds.STRING_PORT,
                HeaderTitleId = StringIds.STRING_PORT,
                FieldTitleId = StringIds.STRING_PORT,
                PropertyName = null,
                Value = "5555"
            });

            pullSetupDlgData.Items.Add(new SwitcherEditModel()
            {
                TitleId = StringIds.HTTPS_CONNECTION,
                FieldTitleId = "IsSSL",
                PropertyName = null,
                Value = true
            });

            DialogBuilder.Show(IShellDialog.STANDARD_SETUP_DIALOG, StringIds.STRING_PULLCONNECTIONS, (iResult, args) =>
            {

            }, true, false, pullSetupDlgData);
        }

        void ShowShiftEnterDateRangeDialog()
        {
            DateTime startDate = DateTime.Now, endDate = DateTime.Now;
            ReportCategory reportCategory = ReportCategory.Sales;

            ShiftEnterDateRangeDlgData dlgData = new ShiftEnterDateRangeDlgData()
            {
                StartDate = startDate != DateTime.MinValue ? startDate : DateTime.Today,
                EndDate = endDate != DateTime.MaxValue ? endDate.AddDays(-1) : DateTime.Today,
                ReportCategory = reportCategory
            };

            DialogBuilder.Show(IPayDialog.SHIFT_ENTER_DATE_RANGE_DIALOG, StringIds.STRING_HISTORY_SALES, (iResult, args) =>
            {
                //ShiftEnterDateRangeDialog
            }, true, false, dlgData);
        }

        void ShowSelectPaymentMethod()
        {
#if true
            var selectFuncDialogDta = new SelFncDlgData()
            {
                iPage = 0,
                iMaxPage = 4,
                iMinPage = 1,
                pIdProcessor = 0,
                fShowLogout = false,
                fGrid = false,
                fModeDisplay = false,
            };

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_EFT_CARDS,
                Title = StringIds.STRING_EFT_CARDS,
                idImage = IconIds.VECTOR_EFT_CARD,
                IdProcessor = 0,
                iCommand = GlobalResource.REPORT_EFT_CARDS_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_ALIPAY,
                Title = StringIds.STRING_ALIPAY,
                idImage = IconIds.VECTOR_ALI_PAY,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_ALIPAY_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_WECHAT,
                Title = StringIds.STRING_WECHAT,
                idImage = IconIds.VECTOR_WECHAT,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_WEPAY_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_OTHERS,
                Title = StringIds.STRING_OTHERS,
                idImage = IconIds.VECTOR_OTHER,
                IdProcessor = 0,
                //iCommand = GlobalResource.OTHER_BUTTON,
            });

            //string tilteId = StringIds.STRING_CURRENT_SALES;
            string tilteId = StringIds.STRING_PAYMENT_METHOD;

            DialogBuilder.Show(IPayDialog.REPORT_SELECT_PAYMENT_METHOD_DIALOG, tilteId, (iResult, args) =>
            {
                //MenuDialog
            }, true, false, selectFuncDialogDta);
#endif
        }

        void SettlementApproval()
        {
            FunctionType IdFunctionButton = FunctionType.SettleInquiry;

            string lpszResult = "TRANS. COMPLETE";

            string lpszSecondaryResult = null;

            SettlementApprovalDlgData DlgData = new SettlementApprovalDlgData();

            DlgData.fApproved = true;

            DlgData.lszMainString = Localize.GetString(StringIds.STRING_EMVSTD_APPROVED);

            DlgData.lpszResult = lpszResult;

            DlgData.lpszSecondaryResult = lpszSecondaryResult;

            DlgData.IdFunctionButton = IdFunctionButton;

            string IdTitleText = string.Empty;

            switch (IdFunctionButton)
            {
                case FunctionType.SettleCutOver:
                    IdTitleText = StringIds.STRING_SETTLEMENT_CUTOVER;
                    break;
                case FunctionType.SettleInquiry:
                    IdTitleText = StringIds.STRING_SETTLEMENT_INQUIRY;
                    break;
                case FunctionType.Purchase:
                    IdTitleText = StringIds.STRING_ADVICE_PROCESS;
                    break;
            }

            DialogBuilder.Show(IShellDialog.SETTLEMENTAPPROVAL_DIALOG, IdTitleText, (iResult, args) =>
            {
                //SettlementApprovalDialog
            }, false, false, DlgData);

        }

        void SelectDCCCurrency(DialogCase caseDialog)
        {
            Currency currency;

            SelectDCCCurrencyData DlgData = new SelectDCCCurrencyData();

            DlgData.lTotal = 13800;

            DlgData.lLocalTotal = 10100;

            DlgData.lCardCurrencyTotal = 6420;

            DlgData.fSmartCard = true;

            DlgData.szConversionRate = "1.08234";

            DlgData.szMarginPercentage = "3.3162";

            DlgData.ReferenceTypeTitleId = StringIds.STRING_INVOICE;
            DlgData.Reference = "1234";
            DlgData.HasNote = true;


            currency = CurrencyRepository.Instance.GetByCurrencyCode(554);

            if (currency != null)
            {
                DlgData.LocalCurrency = currency.wszCurrencyCode;

                DlgData.LocalCountry = "NZD";

                DlgData.LocalImage = currency.iCurrencyCodeFlag;
            }

            currency = CurrencyRepository.Instance.GetByCurrencyCode(840);

            if (currency != null)
            {
                DlgData.HomeCurrency = currency.wszCurrencyCode;
                DlgData.HomeCountry = "USD";
                DlgData.HomeImage = currency.iCurrencyCodeFlag;
            }

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    //DialogBuilder.IsShowHeader = true;
                    break;

                case DialogCase.CASE2:
                    //DialogBuilder.IsShowHeader = false;
                    break;
            }

            DialogBuilder.Show(IShellDialog.SELECT_DCCCURRENCY_DIALOG, StringIds.STRING_CURRENCY, (iResult, args) =>
            {
                //SelectDCCCurrencyDialog
            }, true, false, DlgData);
        }

        void DCCRateApproval()
        {
            long lTotal = 38000;

            DCCRateResponse DCCRateResponse = new DCCRateResponse();

            DCCRateResponse.szLocalCurrency = "AUD";
            DCCRateResponse.szCardCurrency = "NZD";
            DCCRateResponse.szConversionRate = "1.08234";
            DCCRateResponse.szForeignAmount = "12.34";

            DialogBuilder.Show(IShellDialog.DCC_RATEAPPROVAL_DIALOG, StringIds.STRING_FXRATEAPPROVAL, (iResult, args) =>
            {
                //DCCRateApprovalDialog
            }, true, false, DCCRateResponse, lTotal);
        }

        void DCCConfirmation()
        {
#if true
            var currency = CurrencyRepository.Instance.GetByCurrencyCode(840);
            DCCConfirmationData data = new DCCConfirmationData();

            data.szConversionRate = "1.08234";
            data.szMarginPercentage = "3.3162";
            //data.FlagImage = currency.iCurrencyCodeFlag;
            data.iCurrencyCode = 840;
            data.Currency = "USD";
            data.lAmount = 6420;
            data.Content = "I declare i have been given a choice in payment currency and i agree to pay the above amount. ";

            DialogBuilder.Show(IShellDialog.DCC_CONFIRMATION_DIALOG, StringIds.STRING_CONFIRMATION, (iResult, args) =>
            {
                //DCCConfirmationDialog
            }, true, false, data);
#endif
        }

        void ShowConfirmPreauthAutoTopUpDialog()
        {
            ConfirmPreauthAutoTopUpData data = new ConfirmPreauthAutoTopUpData();

            data.TopTitleId = StringIds.STRING_AMOUNT_EXCEEDS;
            data.ResultTitleId = StringIds.STRING_APPROVAL;
            data.MainMessage = StringIds.STRING_DO_YOU_WANT_TO_PERFORM_A_PREAUTH_TOPUP;
            data.BtnRight = StringIds.STRING_YES;
            data.lAmount = 10000;
            data.lTipAmount = 1600;
            data.lAccountSurChargeFee = 116;
            data.lSurChargeFee = 100;
            data.TotalAmount = 11816;
            data.lAuthAmount = 10000;
            data.MainIcon = IconIds.VECTOR_TOP_UP;

            DialogBuilder.Show(IShellDialog.CONFIRM_PREAUTH_AUTO_TOPUP_DIALOG, StringIds.STRING_CONFIRMATION, (iResult, args) =>
            {
                //ConfirmPreauthAutoTopUpDialog
            }, true, false, data);
        }

        void ConfirmTopUpMessageBox(DialogCase caseDialog)
        {
            long lTotalAmount = 40000;
            FunctionType function = FunctionType.Purchase;

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    function = FunctionType.PreAuthPartial;
                    break;
                case DialogCase.CASE2:
                    function = FunctionType.Purchase;
                    break;
            }

            MessageType messageData = new MessageType();
            long lPreviousAmount = 50000;
            FunctionType iFunctionButton = FunctionType.PreAuthPartial;

            string aboveMsg = function == FunctionType.PreAuthPartial ? Localize.GetString(StringIds.STRING_PARTIAL_COMPLETION_COULD_BE_DECLINED)
                              : Localize.GetString(StringIds.STRING_FINAL_COMPLETION_COULD_BE_DECLINED);
            string topMsg = function == FunctionType.PreAuthPartial ? Localize.GetString(StringIds.STRING_PREAUTH_PARTIAL_UPCASE) : Localize.GetString(StringIds.STRING_FINAL_COMPLETION_UPCASE);
            string mainMsg = string.Format(Localize.GetString(StringIds.STRING_AMOUNT_EXCEEDS_THE_APPROVED_PREAUTH_AMOUNT), lTotalAmount.ToFormatLocalCurrencyAmount());
            //string warningMsg = Localize.GetString(StringIds.STRING_YOU_WILL_NEED_TO_PERFORM_A_PREAUTH_TOPUP);
            string warningMsg = "";

            var buttonBottom = GlobalResource.MB_RESUMECANCEL;

            messageData.IsShowCancelBtn = true;
            messageData.IsShowBackBtn = false;
            messageData.IsAboveMsgActualText = false;
            messageData.IsActualText = false;
            messageData.IsSubActualText = false;
            messageData.IsThirdActualText = false;
            messageData.AboveMessage = aboveMsg;
            messageData.IsAboveMsgActualText = false;
            messageData.Message = mainMsg;
            messageData.SubMessage = "";
            messageData.ThirdMessage = "";
            messageData.AboveMessageTop = topMsg;
            messageData.TextRightButton = StringIds.STRING_TOP_UP;
            messageData.TextLeftButton = StringIds.STRING_ENTER_AMOUNT;
            messageData.iType = buttonBottom;
            messageData.idImg = 0;
            messageData.BottomWarningId = warningMsg;

            ApplicationFlow.CustomStringMessageBox(true, StringIds.STRING_DECLINED, mainMsg, false, buttonBottom, ref messageData);
        }

        void ShowDigitalSignatureConfirmDialog()
        {
            string digitalData = "qwkjhjhjhkhkhjhhklkkikk";
            EvtMessage evt = new EvtMessage();

            DialogBuilder.Show(IShellDialog.DIGITAL_SIGNATURE_CONFIRM_DIALOG, StringIds.STRING_CONFIRM_SIGNATURE, (iResult, args) =>
            {
                //DigitalSignatureConfirmDialog
            }, true, false, digitalData, evt);
        }

        void ShowSelectCharityDialog()
        {
#if true
            uint startId = 0;
            var charityItem1 = new CharityItem();
            charityItem1.PortraitPoster = "don_1_port_poster.png";
            charityItem1.Logo = "don_1_logo.png";
            charityItem1.LandcapsetPoster = "don_1_land_poster.png";
            charityItem1.Id = startId++;
            charityItem1.Name = "Stop Violence";
            charityItem1.DonationType = new DonationType();
            charityItem1.DonationType.IsEnabled = true;
            charityItem1.DonationType.FixedAmount = 50;
            charityItem1.DonationType.FixedDonation = false;
            charityItem1.DonationType.FixedAmountStringIcon = "don_1_fixed_poster.png";
            charityItem1.DonationType.DonationPercentAmount = new DonationPercentAmount();
            charityItem1.DonationType.DonationPercentAmount.IsEnabled = true;
            charityItem1.DonationType.DonationPercentAmount.SuggestiveDonations = new SuggestiveDonations();
            charityItem1.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent1 = 5;
            charityItem1.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent2 = 10;
            charityItem1.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent3 = 20;
            charityItem1.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent4 = 30;
            charityItem1.DonationType.DonationPercentAmount.DonationExcludes.IsEnabled = true;

            charityItem1.DonationType.DonationAmounts = new DonationAmounts();
            charityItem1.DonationType.DonationAmounts.IsEnabled = true;
            charityItem1.DonationType.DonationAmounts.AmountOne = 50;
            charityItem1.DonationType.DonationAmounts.AmountTwo = 200;
            charityItem1.DonationType.DonationAmounts.AmountThree = 500;
            charityItem1.DonationType.DonationAmounts.AmountFour = 1000;

            charityItem1.DonationAmount = new DonationAmount();
            charityItem1.DonationAmount.Amount = 0;
            charityItem1.DonationAmount.SelectAmountStringIcon = IconIds.IMG_DON_1_SELECT;

            var charityItem2 = new CharityItem();
            charityItem2.Id = startId++;
            charityItem2.Name = "Australian Red Cross";
            charityItem2.PortraitPoster = "don_2_port_poster.png";
            charityItem2.LandcapsetPoster = "don_2_land_poster.png";
            charityItem2.Logo = "don_2_logo.png";
            charityItem2.DonationType = new DonationType();
            charityItem2.DonationType.IsEnabled = true;
            charityItem2.DonationType.FixedAmount = 70;
            charityItem2.DonationType.FixedDonation = false;

            charityItem2.DonationType.DonationPercentAmount = new DonationPercentAmount();
            charityItem2.DonationType.FixedAmountStringIcon = "don_1_fixed_poster.png";
            charityItem2.DonationType.DonationPercentAmount.IsEnabled = false;
            charityItem2.DonationType.DonationPercentAmount.SuggestiveDonations = new SuggestiveDonations();
            charityItem2.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent1 = 10;
            charityItem2.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent2 = 20;
            charityItem2.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent3 = 30;
            charityItem2.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent4 = 40;
            charityItem2.DonationType.DonationPercentAmount.DonationExcludes.IsEnabled = true;

            charityItem2.DonationType.DonationAmounts = new DonationAmounts();
            charityItem2.DonationType.DonationAmounts.IsEnabled = true;
            charityItem2.DonationType.DonationAmounts.AmountOne = 100;
            charityItem2.DonationType.DonationAmounts.AmountTwo = 500;
            charityItem2.DonationType.DonationAmounts.AmountThree = 1000;
            charityItem2.DonationType.DonationAmounts.AmountFour = 2000;

            charityItem2.DonationAmount = new DonationAmount();
            charityItem2.DonationAmount.Amount = 0;
            charityItem2.DonationAmount.SelectAmountStringIcon = IconIds.IMG_DON_2_SELECT;

            var charityItem3 = new CharityItem();
            charityItem3.Id = startId++;
            charityItem3.Name = "Breast Cancer";
            charityItem3.PortraitPoster = "don_3_port_poster.png";
            charityItem3.LandcapsetPoster = "don_3_land_poster.png";
            charityItem3.Logo = "don_3_logo.png";
            charityItem3.DonationType = new DonationType();
            charityItem3.DonationType.IsEnabled = true;
            charityItem3.DonationType.FixedAmount = 70;
            charityItem3.DonationType.FixedDonation = false;
            charityItem3.DonationType.DonationPercentAmount = new DonationPercentAmount();
            charityItem3.DonationType.FixedAmountStringIcon = "don_1_fixed_poster.png";
            charityItem3.DonationType.DonationPercentAmount.IsEnabled = false;
            charityItem3.DonationType.DonationPercentAmount.SuggestiveDonations = new SuggestiveDonations();
            charityItem3.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent1 = 10;
            charityItem3.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent2 = 20;
            charityItem3.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent3 = 30;
            charityItem3.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent4 = 40;
            charityItem3.DonationType.DonationPercentAmount.DonationExcludes.IsEnabled = true;
            charityItem3.DonationType.DonationAmounts = new DonationAmounts();
            charityItem3.DonationType.DonationAmounts.IsEnabled = true;
            charityItem3.DonationType.DonationAmounts.AmountOne = 200;
            charityItem3.DonationType.DonationAmounts.AmountTwo = 400;
            charityItem3.DonationType.DonationAmounts.AmountThree = 7000;
            charityItem3.DonationType.DonationAmounts.AmountFour = 9000;
            charityItem3.DonationAmount = new DonationAmount();
            charityItem3.DonationAmount.Amount = 0;
            charityItem3.DonationAmount.SelectAmountStringIcon = IconIds.IMG_DON_2_SELECT;

            var charityItem4 = new CharityItem();
            charityItem4.Id = startId++;
            charityItem4.Name = "Qatar Charity";
            charityItem4.PortraitPoster = "don_4_port_poster.png";
            charityItem4.LandcapsetPoster = "don_4_land_poster.png";
            charityItem4.Logo = "don_4_logo.png";
            charityItem4.DonationType = new DonationType();
            charityItem4.DonationType.IsEnabled = true;
            charityItem4.DonationType.FixedAmount = 70;
            charityItem4.DonationType.FixedDonation = false;
            charityItem4.DonationType.DonationPercentAmount = new DonationPercentAmount();
            charityItem4.DonationType.FixedAmountStringIcon = "don_1_fixed_poster.png";
            charityItem4.DonationType.DonationPercentAmount.IsEnabled = false;
            charityItem4.DonationType.DonationPercentAmount.SuggestiveDonations = new SuggestiveDonations();
            charityItem4.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent1 = 10;
            charityItem4.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent2 = 20;
            charityItem4.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent3 = 30;
            charityItem4.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent4 = 40;
            charityItem4.DonationType.DonationPercentAmount.DonationExcludes.IsEnabled = true;
            charityItem4.DonationType.DonationAmounts = new DonationAmounts();
            charityItem4.DonationType.DonationAmounts.IsEnabled = true;
            charityItem4.DonationType.DonationAmounts.AmountOne = 150;
            charityItem4.DonationType.DonationAmounts.AmountTwo = 550;
            charityItem4.DonationType.DonationAmounts.AmountThree = 1350;
            charityItem4.DonationType.DonationAmounts.AmountFour = 2350;
            charityItem4.DonationAmount = new DonationAmount();
            charityItem4.DonationAmount.Amount = 0;
            charityItem4.DonationAmount.SelectAmountStringIcon = IconIds.IMG_DON_2_SELECT;

            ////
            //StandaloneCharity standaloneCharity01 = new StandaloneCharity();
            //standaloneCharity01.Id = startId++;
            //standaloneCharity01.Name = "Qatar Charity";
            //standaloneCharity01.Banner = "don_1_land_poster.png";
            //standaloneCharity01.AdvertisingImage = "don_1_port_poster.png";


            var dlgData = new SelectCharityDlgData()
            {
                Items = new List<CharityItem>() { charityItem1, charityItem2, charityItem3, charityItem4 },
                fHideCancelButton = true,
                //Items = new List<StandaloneCharity>() { standaloneCharity01, standaloneCharity01, standaloneCharity01, standaloneCharity01 }
            };

            DialogBuilder.Show(IPayDialog.DONATION_SELECT_FIRST_CHARITY_DIALOG, StringIds.STRING_DONATION, (iResult, args) =>
            {

            }, true, false, dlgData);
#endif
        }

        void ShowEnterAccesscode()
        {
            ApplicationBaseFlow baseFlow = new ApplicationBaseFlow();
            baseFlow.Notification(StringIds.STRING_NOTIFICATION, IconIds.VECTOR_SECURITY_ACCESS, StringIds.STRING_USER_SECURITY_ACCESS_DENIED, StringIds.STRING_ENTERACCESSCODE, StringIds.STRING_OK);
        }

        void ShowDonationEnterAccessCodeDialog()
        {
#if false

            var dlgData = new DonationEnterAccessCodeDlgData()
            {
                AvatarRes = "dr_madison.png",
                MerchantName = "Dr Madison"
            };

            DialogBuilder.Show(IPayDialog.DONATION_ENTER_ACCESS_CODE_DIALOG, StringIds.STRING_ENTERACCESSCODE, (iResult, args) =>
            {

            }, true, false, dlgData);
#endif
        }

        void ShowDonationAdvertising()
        {
#if false
            var dlgData = new DonationAdvertisingDlgData()
            {
                AdvertisingImgRes = "donation_salvation_ads.png",
                AdvertisingBannerRes = "donation_salvation_banner.png"
            };

            DialogBuilder.Show(IPayDialog.DONATION_ADVERTISING_DIALOG, StringIds.STRING_ENTERACCESSCODE, (iResult, args) =>
            {

            }, true, false, dlgData);
#endif
        }

        void ShowDonationSelectAmountDialog()
        {
            var listValue = new List<long>() { 1, 2, 5, 10, 50 };

            DialogBuilder.Show(IPayDialog.DONATION_SELECT_AMOUNT_DIALOG, StringIds.STRING_DONATION, (iResult, args) =>
            {

            }, true, false, listValue);
        }

        void ShowDonationSelectOptionDialog()
        {
#if false
            var items = new List<SelectOptionItem>()
            {
                new SelectOptionItem()
                {
                    Command = GlobalResource.EXIT_BUTTON,
                    TitleId = StringIds.STRING_EXIT_CHARITY,
                    VectorIconResName = IconIds.VECTOR_USER_LOGOUT,
                },
                new SelectOptionItem()
                {
                    //Command = GlobalResource.ADVERTISING_SCREEN_OFF_BUTTON,
                    TitleId = StringIds.STRING_ADVERTISING_SCREEN_OFF,
                    VectorIconResName = IconIds.VECTOR_SCREEN_GRAY,
                },
                 new SelectOptionItem()
                {
                    Command = GlobalResource.SYNC_BUTTON,
                    TitleId = StringIds.STRING_SYNC_SETTINGS,
                    VectorIconResName = IconIds.VECTOR_SYNC,
                },
            };

            var data = new SelectOptionDlgData();

            data.MenuItems = items;

            DialogBuilder.Show(IPayDialog.ACCESS_MENU_DIALOG, StringIds.STRING_MENU, (iResult, args) =>
            {
                //SelectOptionDialog
            }, true, false, data);
#endif
        }

        void ShowDonationReceiptOptionsDialog()
        {
#if false
            var data = new ReceiptOptionsDlgData();

            data.QRReceiptResult = "ReceiptOptionsDialog";
            data.fShowQrCode = true;

            data.FunctionButtons = new List<SelectButton>();

            data.FunctionButtons.Add(new SelectButton()
            {
                Title = StringIds.STRING_EMAIL_RECEIPT_LOWCASE,
                idImage = IconIds.VECTOR_EMAIL_RECEIPT,
                IdProcessor = 0,
                IsVectorDrawble = true
            });

            data.FunctionButtons.Add(new SelectButton()
            {
                Title = StringIds.STRING_TEXT_RECEIPT,
                idImage = IconIds.VECTOR_TEXT_RECEIPT,
                IdProcessor = 0,
                IsVectorDrawble = true
            });

            data.FunctionButtons.Add(new SelectButton()
            {
                Title = StringIds.STRING_PRINT_CUSTOMER,
                idImage = IconIds.VECTOR_PRINT_RECEIPT,
                IdProcessor = 0,
                IsVectorDrawble = true
            });

            var dialog4 = new DonationReceiptOptionsDialog(StringIds.STRING_RECEIPT_OPTIONS, null, data);
            dialog4.DialogStyle = DialogStyle.FULLSCREEN;
            dialog4.Show(this);
#endif
        }

        private void ShowDonationRequestCardDialog(DialogCase caseDialog)
        {
#if false
            var RequestDlgData = new RequestCardDlgData();
            var pInitProcessData = new ShellInitProcessData()
            {
                lAmount = 10000,
                lDiscount = 0,
                lDiscountPercent = 0,
                PaymentDonations = new PaymentDonations()
                {
                    lTotalDonations = 0,
                },
                lTipAmount = 0,
                lCashOut = 2000,
                lCashOutFee = 0,
                //lSurChargeFee = 0,
                //lSurChargePercent = 0,
                //lAccountSurChargeFee = 0,
                //lAccountSurChargePercent = 0,
                PaymentVouchers = new PaymentVouchers()
                {
                },
            };

            RequestDlgData.fNoPresentCard = false;
            RequestDlgData.pInitProcessData = pInitProcessData;
            //RequestDlgData.fMultiplePayments = false;
            RequestDlgData.fCanCancel = true;
            RequestDlgData.lTotal = pInitProcessData.lAmount
                                    + pInitProcessData.lTipAmount
                                    + pInitProcessData.lCashOut
                                    + (pInitProcessData.PaymentDonations != null ? pInitProcessData.PaymentDonations.lTotalDonations : 0)
                                    + (pInitProcessData.PaymentVouchers != null ? pInitProcessData.PaymentVouchers.lTotalVouchers : 0);

            RequestDlgData.PresentCardTitleId = StringIds.STRING_PRESENTCARD_TITLE;
            RequestDlgData.IsEmulator = true;
            RequestDlgData.fShowMenu = false;
            //RequestDlgData.fMultiTender = false;

            RequestDlgData.fVisa = true;
            RequestDlgData.fMasterCard = true;
            RequestDlgData.fDiners = true;
            RequestDlgData.fAmex = true;
            RequestDlgData.fJBC = true;
            RequestDlgData.fUnionPay = true;
            RequestDlgData.fTroy = true;
            RequestDlgData.fDiscover = true;
            RequestDlgData.lszPreSurcharge = StringIds.STRING_SURCHARGE_CREDIT___DEBIT_FEES_APPLY;
            //RequestDlgData.fAlipayWechatLogo = true;
            //RequestDlgData.PresentCardAnimFileName = GlobalConstants.PRESENT_CARD_LOTTIE_INSERT_SWIPE_TAP;

            switch (caseDialog)
            {
                case DialogCase.CASE1:

                    RequestDlgData.iFunctionButton = FunctionType.Purchase;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;
                    RequestDlgData.ErrorMessageId = StringIds.STRING_CANNOTREADCARD;

                    RequestDlgData.fManualPay = false;
                    RequestDlgData.fOtherPay = false;

                    RequestDlgData.fAliPay = false;
                    RequestDlgData.fWePay = false;

                    RequestDlgData.FirstTenderType = new ButtonData()
                    {
                        Command = TransResponse.APPCOMMAND_ALI_PAY,
                        IconHorizontal = IconIds.ICON_ALIPAY_HORIZONTAL_LOGO,
                        Icon = IconIds.VECTOR_ALI_PAY,
                        Title = StringIds.STRING_ALIPAY
                    };

                    RequestDlgData.SecondTenderType = new ButtonData()
                    {
                        Command = TransResponse.APPCOMMAND_WE_PAY,
                        IconHorizontal = IconIds.ICON_WECHAT_HORIZONTAL_LOGO,
                        Icon = IconIds.VECTOR_WECHAT,
                        Title = StringIds.STRING_WECHAT_PAY
                    };

                    break;

                case DialogCase.CASE2:

                    RequestDlgData.iFunctionButton = FunctionType.PurchaseCash;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.fManualPay = false;
                    RequestDlgData.fOtherPay = false;

                    RequestDlgData.fAliPay = true;
                    RequestDlgData.fWePay = false;

                    RequestDlgData.FirstTenderType = new ButtonData()
                    {
                        Command = GlobalResource.MANUAL_BUTTON,
                        Title = StringIds.STRING_MANUAL_ENTER,
                        CommandLang = StringIds.STRING_MANUAL_ENTER,
                        IconHorizontal = IconIds.ICON_MANUAL_TEXT,
                    };

                    RequestDlgData.SecondTenderType = new ButtonData()
                    {
                        Command = TransResponse.APPCOMMAND_MULTI_TENDER_PAY,
                        IconHorizontal = IconIds.ICON_MULTI_TENDER_TEXT,
                        Icon = IconIds.VECTOR_MENU_MULTI_TENDER,
                        Title = StringIds.STRING_MULTI_TENDER,
                    };

                    break;

                case DialogCase.CASE3:

                    RequestDlgData.iFunctionButton = FunctionType.Cash;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = false;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.ErrorMessageId = StringIds.STRING_CANNOTREADCARD;

                    RequestDlgData.fManualPay = false;
                    RequestDlgData.fOtherPay = false;

                    RequestDlgData.fAliPay = false;
                    RequestDlgData.fWePay = true;

                    break;

                case DialogCase.CASE4:

                    RequestDlgData.iFunctionButton = FunctionType.Refund;
                    RequestDlgData.fMSR = false;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.fManualPay = false;
                    RequestDlgData.fOtherPay = false;

                    RequestDlgData.fAliPay = true;
                    RequestDlgData.fWePay = true;

                    RequestDlgData.FirstTenderType = new ButtonData()
                    {
                        Command = GlobalResource.MSR_READER_ENABLED_BUTTON,
                        Title = true ? StringIds.STRING_SWIPE_OR_MANUAL : StringIds.STRING_SWIPECARD,
                        CommandLang = true ? StringIds.STRING_SWIPE_OR_MANUAL : StringIds.STRING_SWIPECARD,
                        //Icon = IconIds.VECTOR_MANUAL_REFUND,
                        IconHorizontal = true ? IconIds.ICON_SWIPE_OR_MANUAL_TEXT : IconIds.ICON_SWIPE_CARD_TEXT,
                    };

                    RequestDlgData.SecondTenderType = new ButtonData()
                    {
                        Command = GlobalResource.MSR_READER_ENABLED_BUTTON,
                        Title = false ? StringIds.STRING_SWIPE_OR_MANUAL : StringIds.STRING_SWIPECARD,
                        CommandLang = false ? StringIds.STRING_SWIPE_OR_MANUAL : StringIds.STRING_SWIPECARD,
                        //Icon = IconIds.VECTOR_MANUAL_REFUND,
                        IconHorizontal = false ? IconIds.ICON_SWIPE_OR_MANUAL_TEXT : IconIds.ICON_SWIPE_CARD_TEXT,
                    };

                    break;

                case DialogCase.CASE5:

                    RequestDlgData.iFunctionButton = FunctionType.PreAuth;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = false;
                    RequestDlgData.fRfid = false;

                    RequestDlgData.fManualPay = true;
                    RequestDlgData.fOtherPay = true;

                    RequestDlgData.fAliPay = false;
                    RequestDlgData.fWePay = false;

                    RequestDlgData.PresentCardSubTitleId = StringIds.STRING_OPEN_PREAUTH_UPCASE;

                    RequestDlgData.OtherPayment = new ButtonData()
                    {
                        //Icon = IconIds.VECTOR_MANUAL_REFUND,
                        Title = StringIds.STRING_SWIPE_OR_MANUAL,
                    };

                    RequestDlgData.FirstTenderType = new ButtonData()
                    {
                        Command = TransResponse.APPCOMMAND_CENTRA_PAY,
                        IconHorizontal = IconIds.ICON_CENTRALPAY_TEXT,
                        Icon = IconIds.VECTOR_OTHERPAY_CENTRAPAY,
                        Title = StringIds.STRING_CENTRAPAY,
                    };

                    RequestDlgData.SecondTenderType = new ButtonData()
                    {
                        Command = TransResponse.APPCOMMAND_GIFT_CARD_PAY,
                        IconHorizontal = IconIds.ICON_EPAY_TEXT,
                        Icon = IconIds.ICON_EPAY_PRODUCTS,
                        Title = StringIds.STRING_EZIPAY_UPCASE,
                    };

                    break;

                case DialogCase.CASE6:

                    RequestDlgData.iFunctionButton = FunctionType.PurchaseCash;
                    RequestDlgData.fMSR = false;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = false;

                    RequestDlgData.fManualPay = true;
                    RequestDlgData.fOtherPay = true;

                    RequestDlgData.fAliPay = true;
                    RequestDlgData.fWePay = false;

                    break;

                case DialogCase.CASE7:

                    RequestDlgData.iFunctionButton = FunctionType.PurchaseCash;
                    RequestDlgData.fMSR = false;
                    RequestDlgData.fSmart = false;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.fManualPay = true;
                    RequestDlgData.fOtherPay = true;

                    RequestDlgData.fAliPay = false;
                    RequestDlgData.fWePay = true;

                    break;

                case DialogCase.CASE8:

                    RequestDlgData.iFunctionButton = FunctionType.CardStatusCheck;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.fManualPay = true;
                    RequestDlgData.fOtherPay = true;

                    RequestDlgData.fAliPay = true;
                    RequestDlgData.fWePay = true;

                    RequestDlgData.PresentCardSubTitleId = StringIds.STRING_CARD_STATUS_CHECK_UPCASE;

                    break;
            }

            var lszTitle = string.Empty;
            var totalTitleId = string.Empty;
            switch (RequestDlgData.iFunctionButton)
            {
                case FunctionType.Refund: lszTitle = StringIds.STRING_FUNCTIONTYPES_REFUND; totalTitleId = StringIds.STRING_FUNCTIONTYPES_REFUND; break;
                case FunctionType.Purchase: lszTitle = StringIds.STRING_PRESENTCARD_TITLE; totalTitleId = StringIds.STRING_PURCHASE; break;
                case FunctionType.PurchaseCash: lszTitle = StringIds.STRING_PRESENTCARD_TITLE; totalTitleId = StringIds.STRING_PURCHASE_AND_CASH; break;
                case FunctionType.Deposit: lszTitle = StringIds.STRING_FUNCTIONTYPES_DEPOSIT; totalTitleId = StringIds.STRING_DEPOSIT; break;
                case FunctionType.CardAuthentication: lszTitle = StringIds.STRING_FUNCTIONTYPES_CARDAUTHENTICATION; totalTitleId = StringIds.STRING_CARD_AUTH; break;
                case FunctionType.TestComm: lszTitle = StringIds.STRING_FUNCTIONTYPES_TESTCOMM; totalTitleId = StringIds.STRING_TESTCOMM; break;
                case FunctionType.CardStatusCheck: lszTitle = StringIds.STRING_FUNCTIONTYPES_CARDSTATUSCHECK; totalTitleId = StringIds.STRING_CARD_CHECK_OPTIONS; break;
                case FunctionType.PreAuth: lszTitle = StringIds.STRING_FUNCTIONTYPES_PREAUTH; totalTitleId = StringIds.STRING_PRE_AUTH; break;
                case FunctionType.CashOut: lszTitle = StringIds.STRING_CASHOUT; totalTitleId = StringIds.STRING_CASHOUT; break;
                case FunctionType.Void: lszTitle = StringIds.STRING_FUNCTIONTYPES_VOID; totalTitleId = StringIds.STRING_VOID; break;
                case FunctionType.Adjust: lszTitle = StringIds.STRING_FUNCTIONTYPES_ADJUST; totalTitleId = StringIds.STRING_ADJUST; break;
                    //case FunctionType.IncrementalAdjust: lszTitle = StringIds.STRING_FUNCTIONTYPES_INCREMENTALADJUST; totalTitleId = StringIds.STRING_INCREMENTAL_ADJUST; break;
            }

            RequestDlgData.szTotalTitle = totalTitleId;

            if (RequestDlgData.fSmart && RequestDlgData.fMSR && RequestDlgData.fRfid)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_INSERT_SWIPE_TAP_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_PRESENT_INSERT_OR_SWIPE_CARD_UPCASE;
            }
            else if (RequestDlgData.fSmart && RequestDlgData.fRfid)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_INSERT_TAP_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTORTAPCARD;
            }
            else if (RequestDlgData.fSmart && RequestDlgData.fMSR)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_INSERT_SWIPE_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTORSWIPECARD;
            }
            else if (RequestDlgData.fSmart)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_INSERT_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTCARD;
            }
            else if (RequestDlgData.fMSR && RequestDlgData.fRfid)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_SWIPE_TAP_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_TAPORSWIPECARD;
            }
            else if (RequestDlgData.fRfid)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_TAP_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_PLEASE_PRESENT_CARD_UPCASE;
            }
            else
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_SWIPE_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_SWIPECARD;
            }

            //RequestDlgData.RequestCardScreenType = RequestCardScreenType.NoPresentCard;
            RequestDlgData.RequestCardScreenType = RequestCardScreenType.OnlyPresentCard;
            //RequestDlgData.RequestCardScreenType = RequestCardScreenType.Mixture;

            var requestCardDialog = new DonationRequestCardDialog(StringIds.STRING_PAYMENT_METHODS, (iResult, args) =>
            {
            }, RequestDlgData);

            ////comment out
            ////var requestCardDialog = new AnimatedRequestCardDialog(StringIds.STRING_PAYMENT_METHODS, (iResult, args) =>
            ////{
            ////}, RequestDlgData);

            requestCardDialog.DialogStyle = DialogStyle.FULLSCREEN;
            requestCardDialog.Show(this);
#endif
        }

        void ShowStandaloneSelectDonationAmountDialog()
        {
#if false
            CusDisplaySelectDonationDlgData dlgData = new CusDisplaySelectDonationDlgData();

            dlgData.DonationImgName = "donation_salvation_banner.png";
            dlgData.DonationValues = new List<long>() { 200, 500, 1000, 2000, 3000, 5000, 10000 };

            DialogBuilder.Show(IPayDialog.STANDALONE_SELECT_DONATION_AMOUNT_DIALOG, StringIds.STRING_DONATION, (iResult, args) =>
            {
                //StandaloneSelectDonationAmountDialog
            }, true, false, dlgData);
#endif
        }

        void ShowQrCodeReceiptClaimDialog()
        {
#if true
            //QrCodeReceiptClaimDlgData data = new QrCodeReceiptClaimDlgData();
            //data.ReceiptQrCode = "wrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioo";
            //data.Amount = 10500;

            string data = "wrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioo";

            DialogBuilder.Show(IPayDialog.RECEIPT_QR_CODE_DIALOG, StringIds.STRING_RECEIPT_CLAIM, (iResult, args) =>
            {

            }, true, false, data);
#endif
        }

        void ShowHelpDialog()
        {
            //HelpDlgData helpDlgData = new HelpDlgData();

            //helpDlgData.Title = StringIds.STRING_PURCHASE;

            //helpDlgData.SettingUrl = "wrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioo";

            //DialogBuilder.Show(IPayDialog.HELP_DIALOG, StringIds.STRING_HELP_AND_TRAINING, (iResult, args) =>
            //{
            //}, true, false, helpDlgData);
        }

        void ShowHelpQRDialog()
        {
            //khong co cho D8
            //HelpQRDialog helpQRDialog = null;

            //HelpDlgData _data = new HelpDlgData();

            //_data.SettingUrl = "wrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioowrtyuioo";

            //helpQRDialog = new HelpQRDialog(StringIds.STRING_HELP_QRCODE, (iResult3, args3) =>
            //{
            //    helpQRDialog.Dismiss();
            //    helpQRDialog = null;

            //}, _data);

            //helpQRDialog.Show(this);
        }

        void ShowSelectFunctionDialog()
        {
#if true
            var selectFuncDialogDta = new SelFncDlgData()
            {
                iPage = 1,
                iMaxPage = 4,
                iMinPage = 1,
                pIdProcessor = 0,
                fShowLogout = false,
                fGrid = true,
                pIdSecurityUser = 1,
                strListTitle = StringIds.STRING_SELECT_TRANSACTION_TYPE,
            };

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_PURCHASE,
                Title = StringIds.STRING_PURCHASE,
                idImage = IconIds.VECTOR_PURCHASE,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_PURCHASE_AND_CASH,
                Title = StringIds.STRING_PURCHASE_AND_CASH,
                idImage = IconIds.VECTOR_PURCHASE_CASH,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_CASH_ONLY,
                Title = StringIds.STRING_CASH_ONLY,
                idImage = IconIds.VECTOR_CASH_ONLY,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_MOTO_OPTIONS,
                Title = StringIds.STRING_MOTO_OPTIONS,
                idImage = IconIds.VECTOR_MOTO,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_FUNCTIONTYPES_REFUND,
                Title = StringIds.STRING_FUNCTIONTYPES_REFUND,
                idImage = IconIds.VECTOR_REFUND,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_FUNCTIONTYPES_PREAUTH,
                Title = StringIds.STRING_FUNCTIONTYPES_PREAUTH,
                idImage = IconIds.VECTOR_PRE_AUTH_RED,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_OPEN_TAB,
                Title = StringIds.STRING_OPEN_TAB,
                idImage = IconIds.VECTOR_OPEN_TAB,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_REPRINT,
                Title = StringIds.STRING_REPRINT,
                idImage = IconIds.VECTOR_REPRINT_RECEIPT,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_LOGON,
                Title = StringIds.STRING_LOGON,
                idImage = IconIds.VECTOR_LOGON,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_FUNCTIONTYPES_SETTLE,
                Title = StringIds.STRING_FUNCTIONTYPES_SETTLE,
                idImage = IconIds.VECTOR_SETTLEMENT,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_FUNCTIONTYPES_PREAUTH,
                Title = StringIds.STRING_FUNCTIONTYPES_PREAUTH,
                idImage = IconIds.VECTOR_PRE_AUTH_RED,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_FINAL_COMPLETION,
                Title = StringIds.STRING_FINAL_COMPLETION,
                idImage = IconIds.VECTOR_PRE_AUTH_COMPLETE,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_PARTIAL_COMPLETION,
                Title = StringIds.STRING_PARTIAL_COMPLETION,
                idImage = IconIds.VECTOR_PRE_AUTH_PARTIAL,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_DELAYED_COMPLETION,
                Title = StringIds.STRING_DELAYED_COMPLETION,
                idImage = IconIds.VECTOR_PRE_AUTH_DELAYED_COMPLETION,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_CANCEL_PRE_AUTH,
                Title = StringIds.STRING_CANCEL_PRE_AUTH,
                idImage = IconIds.VECTOR_CANCEL_PRE_AUTH,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_PRINT_PENDING_HOSPITALITY,
                Title = StringIds.STRING_PRINT_PENDING_HOSPITALITY,
                idImage = IconIds.VECTOR_PRINT_PENDING,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            //selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            //{
            //    iCommandLang = StringIds.STRING_VOID_TRANSACTION,
            //    idImage = IconIds.ICON_VOID_TRANSACTION,
            //    iCommand = GlobalResource.SELECT_BUTTON,
            //});

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_CARD_STATUS_CHECK,
                Title = StringIds.STRING_CARD_STATUS_CHECK,
                idImage = IconIds.VECTOR_TAB_CARD_STATUS,
                IdProcessor = 0,
                iCommand = GlobalResource.FNC_SALE_BUTTON,
            });

            //selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            //{
            //    iCommandLang = StringIds.STRING_OTHER_PRE_AUTHS,
            //    Title = StringIds.STRING_OTHER_PRE_AUTHS,
            //    idImage = IconIds.VECTOR_OTHER,
            //    IdProcessor = 0,
            //});

            selectFuncDialogDta.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_REPRINT_PREAUTH,
                Title = StringIds.STRING_REPRINT_PREAUTH,
                idImage = IconIds.VECTOR_REPRINT_RECEIPT,
                IdProcessor = 0,
            });

            DialogBuilder.Show(IPayDialog.SELECT_FUNCTION_DIALOG, StringIds.STRING_TRANSACTION, (iResult, args) =>
            {
                //SelectFunctionDialog
            }, true, false, selectFuncDialogDta);
#endif
        }

        void ShowAttendedMenu()
        {
            //var generalType = new List<GenericType>()
            //{
            //    new GenericType()
            //    {
            //        Icon = IconIds.VECTOR_UNATTENDED_USER,
            //        lszText =  StringIds.STRING_MANAGER,
            //        Id = GlobalResource.MANAGER_FUNCTION_BUTTON,
            //    },
            //    new GenericType()
            //    {
            //        Icon = IconIds.VECTOR_UNATTENDED_USER_NO_TIE,
            //        lszText =  StringIds.STRING_UNATTENDED,
            //        Id = GlobalResource.UNATTENDED_BUTTON,
            //    },
            //};

            ////var dialog3 = new UI.UnattendedDynamicOptionDialog(string.Empty, null, generalType, string.Empty, GlobalResource.CANCEL_BUTTON, StringIds.STRING_CANCEL);
            ////dialog3.DialogStyle = DialogStyle.FULLSCREEN;
            ////dialog3.Show(this);

            //DialogBuilder.Show(IPayDialog.UNATTENDED_DYNAMIC_OPTION_DIALOG, string.Empty, (iResult, args) =>
            //{

            //}, true, false, generalType, string.Empty, GlobalResource.CANCEL_BUTTON, StringIds.STRING_CANCEL);
        }

        void ShowSelectUnattendedMode()
        {
            //var generalType = new List<GenericType>()
            //{
            //    new GenericType()
            //    {
            //        Icon = IconIds.VECTOR_FUEL,
            //        lszText =  StringIds.STRING_FUEL,
            //        Id = GlobalResource.OK_BUTTON,
            //    },
            //    new GenericType()
            //    {
            //        Icon = IconIds.VECTOR_VENDING,
            //        lszText =  StringIds.STRING_VENDING,
            //        Id = GlobalResource.OK_BUTTON + 1000,
            //    },
            //    new GenericType()
            //    {
            //        Icon = IconIds.VECTOR_EV,
            //        lszText =  StringIds.STRING_EV,
            //        Id = GlobalResource.OK_BUTTON + 2000,
            //    },
            //    new GenericType()
            //    {
            //        Icon = IconIds.VECTOR_STANDALONE_NO_BACKGROUND,
            //        lszText =  StringIds.STRING_STANDALONE,
            //        Id = GlobalResource.OK_BUTTON + 3000,
            //    },
            //};

            //DialogBuilder.Show(IPayDialog.UNATTENDED_DYNAMIC_OPTION_DIALOG, string.Empty, (iResult, args) =>
            //{

            //}, true, false, generalType, string.Empty, GlobalResource.CANCEL_BUTTON, StringIds.STRING_CANCEL);
        }

        void ShowUnattendedSingleUserLoginDialog()
        {
            var userId = string.Empty;
            var passcode = string.Empty;
            var pLogonData = new LogonDlgData()
            {
                InitData = new InitLogonModel()
                {
                    fLogonPasscode = true,
                    fAutoLogin = false,
                }
            };

            DialogBuilder.Show(IPayDialog.SINGLE_USER_LOGIN_DIALOG, StringIds.STRING_LOGON, (iResult, args) =>
            {

            }, true, false, pLogonData, false);
        }

        void ShowSelectManagerMenu()
        {
            //var generalType = new List<GenericType>()
            //{
            //    new GenericType()
            //    {
            //        Icon = IconIds.VECTOR_UNATTENDED_SETUP,
            //        lszText =  StringIds.STRING_SETUP,
            //        Id = GlobalResource.SETUP_BUTTON,
            //    },
            //    new GenericType()
            //    {
            //        Icon = IconIds.VECTOR_UNATTENDED_TRANSACTION,
            //        lszText =  StringIds.STRING_TRANSACTIONS_TITLE,
            //        Id = GlobalResource.SELECT_FUNCTION_BUTTON,
            //    }
            //};

            //DialogBuilder.Show(IPayDialog.UNATTENDED_DYNAMIC_OPTION_DIALOG, string.Empty, (iResult, args) =>
            //{

            //}, true, false, generalType, string.Empty, GlobalResource.CANCEL_BUTTON, StringIds.STRING_CANCEL);
        }

        void ShowUnattendedGetAmountDialog(DialogCase caseDialog)
        {
#if false
            var data = new GetAmountDlgData();

            data.lszPayButtonText = StringIds.STRING_OK_UPCASE;
            data.EntryAmountTitleId = StringIds.STRING_AMOUNT_PREAPPROVED;
            data.plszReference = "123456";
            data.ReferenceTypeTitleId = DataHelper.GetRefName(ReferenceType.Invoice);
            //data.isEnabledEntryAmount = false;

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    data.fShowReference = false;
                    //data.isEnabledEntryAmount = true;

                    break;
                case DialogCase.CASE2:
                    data.fShowReference = true;
                    //data.isEnabledEntryAmount = false;
                    break;

                default:
                    data.fShowReference = true;
                    //data.isEnabledEntryAmount = true;
                    break;
            }

            var dialog = new UnattendedGetAmountDialog(StringIds.STRING_PURCHASE_UPCASE, null, data);
            dialog.DialogStyle = DialogStyle.FULLSCREEN;
            dialog.Show(this);
#endif
        }

        private void ShowUnattendedRequestCardDialog(DialogCase caseDialog)
        {
#if false
            var RequestDlgData = new RequestCardDlgData();
            var pInitProcessData = new ShellInitProcessData()
            {
                lAmount = 10000,
                lDiscount = 0,
                lDiscountPercent = 0,
                PaymentDonations = new PaymentDonations()
                {
                    lTotalDonations = 0,
                },
                lTipAmount = 0,
                lCashOut = 2000,
                lCashOutFee = 0,
                //lSurChargeFee = 0,
                //lSurChargePercent = 0,
                //lAccountSurChargeFee = 0,
                //lAccountSurChargePercent = 0,
                PaymentVouchers = new PaymentVouchers()
                {
                },
            };

            RequestDlgData.fNoPresentCard = false;
            RequestDlgData.pInitProcessData = pInitProcessData;
            RequestDlgData.fMultiplePayments = false;
            RequestDlgData.fCanCancel = true;
            RequestDlgData.lTotal = pInitProcessData.lAmount
                                    + pInitProcessData.lTipAmount
                                    + pInitProcessData.lCashOut
                                    + (pInitProcessData.PaymentDonations != null ? pInitProcessData.PaymentDonations.lTotalDonations : 0)
                                    + (pInitProcessData.PaymentVouchers != null ? pInitProcessData.PaymentVouchers.lTotalVouchers : 0);

            RequestDlgData.PresentCardTitleId = StringIds.STRING_PRESENTCARD_TITLE;
            RequestDlgData.IsEmulator = true;
            RequestDlgData.fShowMenu = false;
            RequestDlgData.fMultiTender = false;

            RequestDlgData.fVisa = true;
            RequestDlgData.fMasterCard = true;
            RequestDlgData.fDiners = true;
            RequestDlgData.fAmex = true;
            RequestDlgData.fJBC = true;
            RequestDlgData.fUnionPay = true;
            RequestDlgData.fTroy = true;
            RequestDlgData.fDiscover = true;
            RequestDlgData.lszPreSurcharge = StringIds.STRING_SURCHARGE_CREDIT___DEBIT_FEES_APPLY;
            //RequestDlgData.fAlipayWechatLogo = true;
            //RequestDlgData.PresentCardAnimFileName = GlobalConstants.PRESENT_CARD_LOTTIE_INSERT_SWIPE_TAP;

            switch (caseDialog)
            {
                case DialogCase.CASE1:

                    RequestDlgData.iFunctionButton = FunctionType.Purchase;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;
                    RequestDlgData.ErrorMessageId = StringIds.STRING_CANNOTREADCARD;

                    RequestDlgData.fManualPay = false;
                    RequestDlgData.fOtherPay = false;

                    RequestDlgData.fAliPay = false;
                    RequestDlgData.fWePay = false;

                    break;

                case DialogCase.CASE2:

                    RequestDlgData.iFunctionButton = FunctionType.PurchaseCash;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.fManualPay = false;
                    RequestDlgData.fOtherPay = false;

                    RequestDlgData.fAliPay = true;
                    RequestDlgData.fWePay = false;

                    break;

                case DialogCase.CASE3:

                    RequestDlgData.iFunctionButton = FunctionType.Cash;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = false;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.ErrorMessageId = StringIds.STRING_CANNOTREADCARD;

                    RequestDlgData.fManualPay = false;
                    RequestDlgData.fOtherPay = false;

                    RequestDlgData.fAliPay = false;
                    RequestDlgData.fWePay = true;

                    break;

                case DialogCase.CASE4:

                    RequestDlgData.iFunctionButton = FunctionType.Refund;
                    RequestDlgData.fMSR = false;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.fManualPay = false;
                    RequestDlgData.fOtherPay = false;

                    RequestDlgData.fAliPay = true;
                    RequestDlgData.fWePay = true;

                    break;

                case DialogCase.CASE5:

                    RequestDlgData.iFunctionButton = FunctionType.PreAuth;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = false;
                    RequestDlgData.fRfid = false;

                    RequestDlgData.fManualPay = true;
                    RequestDlgData.fOtherPay = true;

                    RequestDlgData.fAliPay = false;
                    RequestDlgData.fWePay = false;

                    RequestDlgData.PresentCardSubTitleId = StringIds.STRING_OPEN_PREAUTH_UPCASE;

                    break;

                case DialogCase.CASE6:

                    RequestDlgData.iFunctionButton = FunctionType.PurchaseCash;
                    RequestDlgData.fMSR = false;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = false;

                    RequestDlgData.fManualPay = true;
                    RequestDlgData.fOtherPay = true;

                    RequestDlgData.fAliPay = true;
                    RequestDlgData.fWePay = false;

                    break;

                case DialogCase.CASE7:

                    RequestDlgData.iFunctionButton = FunctionType.PurchaseCash;
                    RequestDlgData.fMSR = false;
                    RequestDlgData.fSmart = false;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.fManualPay = true;
                    RequestDlgData.fOtherPay = true;

                    RequestDlgData.fAliPay = false;
                    RequestDlgData.fWePay = true;

                    break;

                case DialogCase.CASE8:

                    RequestDlgData.iFunctionButton = FunctionType.CardStatusCheck;
                    RequestDlgData.fMSR = true;
                    RequestDlgData.fSmart = true;
                    RequestDlgData.fRfid = true;

                    RequestDlgData.fManualPay = true;
                    RequestDlgData.fOtherPay = true;

                    RequestDlgData.fAliPay = true;
                    RequestDlgData.fWePay = true;

                    RequestDlgData.PresentCardSubTitleId = StringIds.STRING_CARD_STATUS_CHECK_UPCASE;

                    break;
            }

            var lszTitle = string.Empty;
            var totalTitleId = string.Empty;
            switch (RequestDlgData.iFunctionButton)
            {
                case FunctionType.Refund: lszTitle = StringIds.STRING_FUNCTIONTYPES_REFUND; totalTitleId = StringIds.STRING_FUNCTIONTYPES_REFUND; break;
                case FunctionType.Purchase: lszTitle = StringIds.STRING_PRESENTCARD_TITLE; totalTitleId = StringIds.STRING_PURCHASE; break;
                case FunctionType.PurchaseCash: lszTitle = StringIds.STRING_PRESENTCARD_TITLE; totalTitleId = StringIds.STRING_PURCHASE_AND_CASH; break;
                case FunctionType.Deposit: lszTitle = StringIds.STRING_FUNCTIONTYPES_DEPOSIT; totalTitleId = StringIds.STRING_DEPOSIT; break;
                case FunctionType.CardAuthentication: lszTitle = StringIds.STRING_FUNCTIONTYPES_CARDAUTHENTICATION; totalTitleId = StringIds.STRING_CARD_AUTH; break;
                case FunctionType.TestComm: lszTitle = StringIds.STRING_FUNCTIONTYPES_TESTCOMM; totalTitleId = StringIds.STRING_TESTCOMM; break;
                case FunctionType.CardStatusCheck: lszTitle = StringIds.STRING_FUNCTIONTYPES_CARDSTATUSCHECK; totalTitleId = StringIds.STRING_CARD_CHECK_OPTIONS; break;
                case FunctionType.PreAuth: lszTitle = StringIds.STRING_FUNCTIONTYPES_PREAUTH; totalTitleId = StringIds.STRING_PRE_AUTH; break;
                case FunctionType.CashOut: lszTitle = StringIds.STRING_CASHOUT; totalTitleId = StringIds.STRING_CASHOUT; break;
                case FunctionType.Void: lszTitle = StringIds.STRING_FUNCTIONTYPES_VOID; totalTitleId = StringIds.STRING_VOID; break;
                case FunctionType.Adjust: lszTitle = StringIds.STRING_FUNCTIONTYPES_ADJUST; totalTitleId = StringIds.STRING_ADJUST; break;
                    //case FunctionType.IncrementalAdjust: lszTitle = StringIds.STRING_FUNCTIONTYPES_INCREMENTALADJUST; totalTitleId = StringIds.STRING_INCREMENTAL_ADJUST; break;
            }

            RequestDlgData.szTotalTitle = totalTitleId;

            if (RequestDlgData.fSmart && RequestDlgData.fMSR && RequestDlgData.fRfid)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_INSERT_SWIPE_TAP_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_PRESENT_INSERT_OR_SWIPE_CARD_UPCASE;
            }
            else if (RequestDlgData.fSmart && RequestDlgData.fRfid)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_INSERT_TAP_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTORTAPCARD;
            }
            else if (RequestDlgData.fSmart && RequestDlgData.fMSR)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_INSERT_SWIPE_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTORSWIPECARD;
            }
            else if (RequestDlgData.fSmart)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_INSERT_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTCARD;
            }
            else if (RequestDlgData.fMSR && RequestDlgData.fRfid)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_SWIPE_TAP_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_TAPORSWIPECARD;
            }
            else if (RequestDlgData.fRfid)
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_TAP_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_PLEASE_PRESENT_CARD_UPCASE;
            }
            else
            {
                RequestDlgData.CardIconResId = IconIds.VECTOR_SWIPE_CARD;

                RequestDlgData.PresentCardTitleId = StringIds.STRING_SWIPECARD;
            }

            //var requestCardDialog = new UnattendedRequestCardDialog(StringIds.STRING_PAYMENT_METHODS, (iResult, args) =>
            //{
            //}, RequestDlgData);

            ////comment out
            ////var requestCardDialog = new AnimatedRequestCardDialog(StringIds.STRING_PAYMENT_METHODS, (iResult, args) =>
            ////{
            ////}, RequestDlgData);

            //requestCardDialog.DialogStyle = DialogStyle.FULLSCREEN;
            //requestCardDialog.Show(this);
#endif
        }

        private void ShowUnattendedProcessMessageDialog(DialogCase caseDialog)
        {
            var pProcessingData = new ProcessingData();

            pProcessingData.fAutoClose = true;
            string cancelBtnTitleId = "";

            switch (caseDialog)
            {
                case DialogCase.CASE1:

                    pProcessingData.hTextTitle = "";
                    pProcessingData.hTextOne = Localize.GetString(StringIds.STRING_EMV_PROCESSINGNOW);
                    pProcessingData.hTextTwo = "";
                    pProcessingData.hTextThree = "";
                    break;

                case DialogCase.CASE2:

                    pProcessingData.hTextTitle = Localize.GetString(StringIds.STRING_EMAIL_RECEIPT);
                    pProcessingData.hTextOne = Localize.GetString(StringIds.STRING_EMV_PROCESSINGNOW);
                    pProcessingData.hTextTwo = "";
                    pProcessingData.hTextThree = Localize.GetString(StringIds.STRING_EMV_LEAVECARDINSERTED);
                    break;

                case DialogCase.CASE3:

                    pProcessingData.hTextTitle = Localize.GetString(StringIds.STRING_EMAIL_RECEIPT);
                    pProcessingData.hTextOne = Localize.GetString(StringIds.STRING_EMV_PROCESSINGNOW);
                    pProcessingData.hTextTwo = Localize.GetString(StringIds.STRING_EMV_TERMINALACTIONANALYSIS);
                    pProcessingData.hTextThree = Localize.GetString(StringIds.STRING_EMV_LEAVECARDINSERTED);
                    break;

                case DialogCase.CASE4:

                    pProcessingData.hTextTitle = Localize.GetString(StringIds.STRING_EMAIL_RECEIPT);
                    pProcessingData.hTextOne = Localize.GetString(StringIds.STRING_EMV_PROCESSINGNOW);
                    pProcessingData.hTextTwo = Localize.GetString(StringIds.STRING_EMV_TERMINALACTIONANALYSIS);
                    pProcessingData.hTextThree = Localize.GetString(StringIds.STRING_EMV_LEAVECARDINSERTED);
                    cancelBtnTitleId = StringIds.STRING_TEMPORARILY_HALT_TRANSMISSION;
                    break;
            }

            //var enterPinDialog = new UnattendedProcessMessageDialog(StringIds.STRING_PROCESSING_TITLE, null, pProcessingData, cancelBtnTitleId);
            //enterPinDialog.DialogStyle = DialogStyle.FULLSCREEN;
            //enterPinDialog.Show(this);
        }

        void ShowUnattendedSelectDCCCurrency()
        {
            Currency currency;

            SelectDCCCurrencyData DlgData = new SelectDCCCurrencyData();

            DlgData.lTotal = 13800;

            DlgData.lLocalTotal = 10100;

            DlgData.lCardCurrencyTotal = 6420;

            DlgData.fSmartCard = true;

            DlgData.szConversionRate = "1.08234";

            DlgData.szMarginPercentage = "3.3162";

            currency = CurrencyRepository.Instance.GetByCurrencyCode(554);

            if (currency != null)
            {
                DlgData.LocalCurrency = currency.wszCurrencyCode;

                DlgData.LocalCountry = "NZD";

                DlgData.LocalImage = currency.iCurrencyCodeFlag;
            }

            currency = CurrencyRepository.Instance.GetByCurrencyCode(840);

            if (currency != null)
            {
                DlgData.HomeCurrency = currency.wszCurrencyCode;
                DlgData.HomeCountry = "USD";
                DlgData.HomeImage = currency.iCurrencyCodeFlag;
            }

            //DialogBuilder.Show(IShellDialog.UNATTENDED_SELECT_DCCCURRENCY_DIALOG, StringIds.STRING_CURRENCY, (iResult, args) =>
            //{
            //    //SelectDCCCurrencyDialog
            //}, true, false, DlgData);
        }

        void ShowUnattendedDCCConfirmation()
        {
#if false
            var currency = CurrencyRepository.Instance.GetByCurrencyCode(840);
            DCCConfimationData data = new DCCConfimationData();

            data.FlagImage = currency.iCurrencyCodeFlag;
            data.Currency = currency.wszCurrencyCode;
            data.lAmount = 6420;
            data.Content = "I declare i have been given a choice in payment currency and i agree to pay the above amount. ";

            //DialogBuilder.Show(IShellDialog.UNATTENDED_DCC_CONFIRMATION_DIALOG, StringIds.STRING_CONFIRMATION, (iResult, args) =>
            //{
            //    //UnattendedDCCConfirmation
            //}, true, false, data);
#endif
        }

        private void ShowUnattendedApprovalDialog()
        {
            ApprovalDlgData data = new ApprovalDlgData();
            data.lPurchaseApproval = 12000;
            data.PrintStage = PrintStage.PrintComplete;
            data.lszMainString = Localize.GetString(StringIds.STRING_EMVSTD_APPROVED);
            data.fApproved = true;
            data.lpszThirdResult = Localize.GetString(StringIds.STRING_PRINT_MERCHANT_COPY).ToUpper();
            data.fCustomerDisplay = false;
            data.IdBitmap = GlobalResource.MB_ICONAPPROVAL_BMP;
            data.FunctionType = FunctionType.Purchase;
            data.TransactionTypeStringId = GetStringId(data.FunctionType);

            //var approvalDialog = new ShellUI.UnattendedApprovalDialog(StringIds.STRING_TRANSACTION, null, data);
            //approvalDialog.OnResult += (iResult, args) =>
            //{
            //    approvalDialog.Dismiss();
            //};
            //approvalDialog.DialogStyle = DialogStyle.FULLSCREEN;
            //approvalDialog.Show(this);

        }

        void ShowUnattendedReceiptOptionDialog()
        {
            var data = new ReceiptOptionsDlgData();

            data.QRReceiptResult = "ReceiptOptionsDialog";
            data.fShowQrCode = true;

            data.FunctionButtons = new List<SelectButton>();

            data.FunctionButtons.Add(new SelectButton()
            {
                Title = StringIds.STRING_EMAIL_RECEIPT_LOWCASE,
                idImage = IconIds.VECTOR_EMAIL_RECEIPT,
                IdProcessor = 0,
                iCommand = GlobalResource.BUTTON_EMAIL_RECEIPT,
            });

            data.FunctionButtons.Add(new SelectButton()
            {
                Title = StringIds.STRING_TEXT_RECEIPT,
                idImage = IconIds.VECTOR_TEXT_RECEIPT,
                IdProcessor = 0,
                iCommand = GlobalResource.BUTTON_TEXT_RECEIPT,
            });

            data.FunctionButtons.Add(new SelectButton()
            {
                Title = StringIds.STRING_PRINT_CUSTOMER,
                idImage = IconIds.VECTOR_PRINT_RECEIPT,
                IdProcessor = 0,
                iCommand = GlobalResource.BUTTON_PRINT_RECEIPT,
            });

            //DialogBuilder.Show(IPayDialog.UNATTENDED_RECEIPT_OPTIONS_DIALOG, StringIds.STRING_REVIEW, null, true, false, data);
        }

        void ShowUnattendedReviewTransDialog(DialogCase caseDialog)
        {
#if false
            string chargeTime = "02:00:00 HR";
            string remainingTime = "00:30:00 HR";
            float cost = 13.8f;
            long lPreApproved = 10000;
            string Curccency = "ZD";
            float fFuelLitre = 48.2f;
            long lLittreCost = 197;
            string strFuelType = "95RON";
            UnattendedReviewDlgData dlgDataReview = new UnattendedReviewDlgData();

            switch (caseDialog)
            {
                case DialogCase.CASE1://fuel

                    dlgDataReview = new UnattendedReviewDlgData()
                    {
                        lTotalAmount = 38000,
                        TitleId = StringIds.STRING_TOTAL_PAYABLE,
                        strIconResId = IconIds.VECTOR_FUEL
                    };

                    dlgDataReview.listData.Add(new ResultViewModel()
                    {
                        Title = StringIds.STRING_FUEL_LITRES,
                        Value = $"{fFuelLitre}L",
                        IsRightTextBold = true,
                    });

                    dlgDataReview.listData.Add(new ResultViewModel()
                    {
                        Title = StringIds.STRING_LITRE_COST,
                        Value = lLittreCost.ToFormatLocalCurrencyAmount(),
                        IsRightTextBold = true,

                    });

                    dlgDataReview.listData.Add(new ResultViewModel()
                    {
                        Title = StringIds.STRING_FUEL_TYPE,
                        Value = strFuelType,
                        IsRightTextBold = true,

                    });

                    dlgDataReview.listData.Add(new ResultViewModel()
                    {
                        Title = StringIds.STRING_PRE_APPROVED,
                        Value = lPreApproved.ToFormatLocalCurrencyAmount(),
                        IsRightTextBold = true,

                    });

                    dlgDataReview.listData.Add(new ResultViewModel()
                    {
                        Value = Curccency + Localize.GetString(StringIds.STRING_CURRENCY),
                        IsSpecial = true
                    });
                    break;

                case DialogCase.CASE2://hardcode vending electric

                    dlgDataReview = new UnattendedReviewDlgData()
                    {
                        lTotalAmount = 38000,
                        TitleId = StringIds.STRING_TOTAL_PAYABLE,
                        strIconResId = IconIds.VECTOR_EV
                    };

                    dlgDataReview.listData.Add(new ResultViewModel()
                    {
                        Title = StringIds.STRING_CHARGE_TIME,
                        Value = chargeTime,
                        IsRightTextBold = true,

                    });

                    dlgDataReview.listData.Add(new ResultViewModel()
                    {
                        Title = StringIds.STRING_REMAINING_TIME,
                        Value = remainingTime,
                        IsRightTextBold = true,

                    });

                    dlgDataReview.listData.Add(new ResultViewModel()
                    {
                        Title = StringIds.STRING_COST_PER_KWH,
                        Value = $"{cost} CENT",
                        IsRightTextBold = true,

                    });

                    dlgDataReview.listData.Add(new ResultViewModel()
                    {
                        Title = StringIds.STRING_PRE_APPROVED,
                        Value = lPreApproved.ToFormatLocalCurrencyAmount(),
                        IsRightTextBold = true,

                    });

                    dlgDataReview.listData.Add(new ResultViewModel()
                    {
                        Value = Curccency + Localize.GetString(StringIds.STRING_CURRENCY),
                        IsSpecial = true
                    });

                    break;
            }

            DialogBuilder.Show(IPayDialog.UNATTENDED_REVIEW_TRANS_DIALOG, StringIds.STRING_REVIEW, null, true, false, dlgDataReview);
#endif
        }

        void ShowUnattendedVendingStoreDialog()
        {
#if false
            List<UnattendedVendingProductViewModel> listProductModel = new List<UnattendedVendingProductViewModel>();

            listProductModel.Add(new UnattendedVendingProductViewModel() { ProductImg = IconIds.IMG_UNATTENDED_AMERICANO, ProductName = "Americano", Price = 440 });
            listProductModel.Add(new UnattendedVendingProductViewModel() { ProductImg = IconIds.IMG_UNATTENDED_BREWED_COFFEE, ProductName = "Brewed Coffee", Price = 480 });
            listProductModel.Add(new UnattendedVendingProductViewModel() { ProductImg = IconIds.IMG_UNATTENDED_CAFFE_LATTE, ProductName = "Caffe Latte", Price = 500 });
            listProductModel.Add(new UnattendedVendingProductViewModel() { ProductImg = IconIds.IMG_UNATTENDED_CAFFE_MOCHA, ProductName = "Caffe Mocha", Price = 550 });
            listProductModel.Add(new UnattendedVendingProductViewModel() { ProductImg = IconIds.IMG_UNATTENDED_CAPPUCCINO, ProductName = "Cappuccino", Price = 500 });
            listProductModel.Add(new UnattendedVendingProductViewModel() { ProductImg = IconIds.IMG_UNATTENDED_ESPRESSO, ProductName = "Flat White", Price = 500 });
            listProductModel.Add(new UnattendedVendingProductViewModel() { ProductImg = IconIds.IMG_UNATTENDED_FLAT_WHITE, ProductName = "Oleato Latte", Price = 550 });
            listProductModel.Add(new UnattendedVendingProductViewModel() { ProductImg = IconIds.IMG_UNATTENDED_OLEATO_LATTE, ProductName = "Espresso", Price = 400 });


            DialogBuilder.Show(IPayDialog.UNATTENDED_VENDING_STORE_DIALOG, string.Empty, (iResult, args) =>
            {

                //UnattendedVendingStoreDialog
            }, true, false, listProductModel);
#endif
        }

        void ShowUnattendAdvertisingDialog()
        {

            //string imagePath = IconIds.IMG_UNATTENDED_FUEL;
            ////imagePaths = IconIds.IMG_UNATTENDED_FUEL;
            ////imagePaths = IconIds.IMG_UNATTENDED_VENDING;
            ////imagePaths = IconIds.IMG_UNATTENDED_EV;


            //DialogBuilder.Show(IPayDialog.UNATTENDED_ADVERTISING_DIALOG, string.Empty, (Result, args) =>
            //{

            //}, true, false, imagePath);
        }

        void ShowSelectApplicationTypeDialog()
        {
#if true
            List<CandidateAid> adis = new List<CandidateAid>();

            adis.Add(new CandidateAid() { szAid = "123GJJK", szAppLabel = "Visa Credit", szAppPreName = "BCONS" });
            adis.Add(new CandidateAid() { szAid = "123GJJK", szAppLabel = "Visa Debit", szAppPreName = "BCONS" });
            adis.Add(new CandidateAid() { szAid = "123GJJK", szAppLabel = "Master Card Credit", szAppPreName = "BCONS" });
            adis.Add(new CandidateAid() { szAid = "123GJJK", szAppLabel = "Master Card Debit", szAppPreName = "BCONS" });
            adis.Add(new CandidateAid() { szAid = "123GJJK", szAppLabel = "Amex Credit", szAppPreName = "BCONS" });
            adis.Add(new CandidateAid() { szAid = "123GJJK", szAppLabel = "Amex Debit", szAppPreName = "BCONS" });

            //DialogBuilder.IsShowHeader = false;

            DialogBuilder.Show(IShellDialog.SELECT_APPLICATIONTYPE_DIALOG, StringIds.STRING_EMV_SELECTAPPLICATION, (iResult, args) =>
            {
                //SelectApplicationTypeDialog
            }, true, false, adis);
#endif
        }

        void ShowNotificationDialog()
        {
            string strHeaderTitlteId = StringIds.STRING_NOTIFICATION;
            string strImageVector = IconIds.VECTOR_USER_ID_PASSCODE_INCORRECT;
            string strMainResultId = StringIds.STRING_USER_IS_NOT_ALLOW;
            //string strLeftButtonTextId = StringIds.STRING_CANCEL_UPCASE;
            string strLeftButtonTextId = null;
            string strRightButtonTextId = StringIds.STRING_OK_UPCASE;

            DialogBuilder.Show(IPayDialog.NOTIFICATION_DIALOG, strHeaderTitlteId, (iResult, args) =>
            {
                //NotificationDialog
            }, true, true, strMainResultId, strImageVector, strLeftButtonTextId, strRightButtonTextId);
        }

        void ShowSalesShiftDialog()
        {
            SaleShiftDlgData data = new SaleShiftDlgData();
            data.ReportCategory = ReportCategory.Sales;
            //data.IsShowBottomButton = true;
            data.RightButtonTitleId = StringIds.STRING_DELETE_ALL;

            data.Items.Add(new SaleShiftTitleModel()
            {
                Date = DateTime.Now,
                IdList = new List<uint> { 1, 2, 3, 4, 5, 6 },
                IsShowLine = true
            });

            data.Items.Add(new SaleShiftTitleModel()
            {
                Date = DateTime.Now,
                IdList = new List<uint> { 1, 2, 3, 4, 5, 6 }
            });

            data.Items.Add(new SaleShiftTitleModel()
            {
                Date = DateTime.Now,
                IdList = new List<uint> { 1, 2, 3, 4, 5, 6 }
            });

            data.Items.Add(new SaleShiftTitleModel()
            {
                Date = DateTime.Now,
                IdList = new List<uint> { 1, 2, 3, 4, 5, 6 }
            });

            DialogBuilder.Show(IPayDialog.SELECT_SALE_SHIFT_DIALOG, StringIds.STRING_SHIFT_LIST, (result, args) =>
            {
                //SalesShiftDialog
            }, true, false, data);
        }

        void ShowShellStandardSetupDialog()
        {
            var noCVVStatusDlgData = new StandardSetupDialogModel()
            {
                //IsHasListDivider = false,
                OkBtnTitleId = StringIds.STRING_SELECT,
                OKBtnCommandId = GlobalResource.OK_BUTTON,
                Items = new List<BaseEditModel>()
                {
                    new RadioEditModel()
                    {
                        GroupName = "NoCVV",
                        TitleId = StringIds.STRING_CVV_NOT_PRESENT,
                        Identifier = GlobalResource.NOT_PRESENT,
                        Value =true,
                        //IsHasEndLine = true
                    },
                    new RadioEditModel()
                    {
                        GroupName = "NoCVV",
                        TitleId = StringIds.STRING_CVV_UNREADABLE,
                        Identifier = GlobalResource.CVV_UNREADABLE,
                        Value = false,
                        //IsHasEndLine = true
                    },
                    new RadioEditModel()
                    {
                        GroupName = "NoCVV",
                        TitleId = StringIds.STRING_NO_CVV_ON_CARD,
                        Identifier = GlobalResource.NO_CVV_ON_CARD,
                        Value = false,
                        //IsHasEndLine = false
                    }
                }
            };

            DialogBuilder.Show(IShellDialog.STANDARD_SETUP_DIALOG, StringIds.STRING_NO_CVV, (result, args) =>
            {
            }, true, false, noCVVStatusDlgData);
        }

        void ShowSelectOtherCharityDialog()
        {
#if true
            List<CharityItem> MultipleItemsList = new List<CharityItem>();
            long lTotalDonations = 13800;
            uint startId = 1;
            var charityItem1 = new CharityItem();
            charityItem1.PortraitPoster = "don_1_port_poster.png";
            charityItem1.Logo = "don_1_logo.png";
            charityItem1.LandcapsetPoster = "don_1_land_poster.png";
            charityItem1.Id = startId++;
            charityItem1.Name = "Stop Violence";
            charityItem1.DonationType = new DonationType();
            charityItem1.DonationType.IsEnabled = true;
            charityItem1.DonationType.FixedAmount = 50;
            charityItem1.DonationType.FixedDonation = false;
            charityItem1.DonationType.FixedAmountStringIcon = "don_1_fixed_poster.png";
            charityItem1.DonationType.DonationPercentAmount = new DonationPercentAmount();
            charityItem1.DonationType.DonationPercentAmount.IsEnabled = true;
            charityItem1.DonationType.DonationPercentAmount.SuggestiveDonations = new SuggestiveDonations();
            charityItem1.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent1 = 5;
            charityItem1.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent2 = 10;
            charityItem1.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent3 = 20;
            charityItem1.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent4 = 30;
            charityItem1.DonationType.DonationPercentAmount.DonationExcludes.IsEnabled = true;

            charityItem1.DonationType.DonationAmounts = new DonationAmounts();
            charityItem1.DonationType.DonationAmounts.IsEnabled = true;
            charityItem1.DonationType.DonationAmounts.AmountOne = 50;
            charityItem1.DonationType.DonationAmounts.AmountTwo = 200;
            charityItem1.DonationType.DonationAmounts.AmountThree = 500;
            charityItem1.DonationType.DonationAmounts.AmountFour = 1000;

            charityItem1.DonationAmount = new DonationAmount();
            charityItem1.DonationAmount.Amount = 0;
            charityItem1.DonationAmount.SelectAmountStringIcon = IconIds.IMG_DON_1_SELECT;

            var charityItem2 = new CharityItem();
            charityItem2.Id = startId++;
            charityItem2.Name = "Australian Red Cross";
            charityItem2.PortraitPoster = "don_2_port_poster.png";
            charityItem2.LandcapsetPoster = "don_2_land_poster.png";
            charityItem2.Logo = "don_2_logo.png";
            charityItem2.DonationType = new DonationType();
            charityItem2.DonationType.IsEnabled = true;
            charityItem2.DonationType.FixedAmount = 70;
            charityItem2.DonationType.FixedDonation = false;

            charityItem2.DonationType.DonationPercentAmount = new DonationPercentAmount();
            charityItem2.DonationType.FixedAmountStringIcon = "don_1_fixed_poster.png";
            charityItem2.DonationType.DonationPercentAmount.IsEnabled = false;
            charityItem2.DonationType.DonationPercentAmount.SuggestiveDonations = new SuggestiveDonations();
            charityItem2.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent1 = 10;
            charityItem2.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent2 = 20;
            charityItem2.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent3 = 30;
            charityItem2.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent4 = 40;
            charityItem2.DonationType.DonationPercentAmount.DonationExcludes.IsEnabled = true;

            charityItem2.DonationType.DonationAmounts = new DonationAmounts();
            charityItem2.DonationType.DonationAmounts.IsEnabled = true;
            charityItem2.DonationType.DonationAmounts.AmountOne = 100;
            charityItem2.DonationType.DonationAmounts.AmountTwo = 500;
            charityItem2.DonationType.DonationAmounts.AmountThree = 1000;
            charityItem2.DonationType.DonationAmounts.AmountFour = 2000;

            charityItem2.DonationAmount = new DonationAmount();
            charityItem2.DonationAmount.Amount = 0;
            charityItem2.DonationAmount.SelectAmountStringIcon = IconIds.IMG_DON_2_SELECT;

            var charityItem3 = new CharityItem();
            charityItem3.Id = startId++;
            charityItem3.Name = "Breast Cancer";
            charityItem3.PortraitPoster = "don_3_port_poster.png";
            charityItem3.LandcapsetPoster = "don_3_land_poster.png";
            charityItem3.Logo = "don_3_logo.png";
            charityItem3.DonationType = new DonationType();
            charityItem3.DonationType.IsEnabled = true;
            charityItem3.DonationType.FixedAmount = 70;
            charityItem3.DonationType.FixedDonation = false;
            charityItem3.DonationType.DonationPercentAmount = new DonationPercentAmount();
            charityItem3.DonationType.FixedAmountStringIcon = "don_1_fixed_poster.png";
            charityItem3.DonationType.DonationPercentAmount.IsEnabled = false;
            charityItem3.DonationType.DonationPercentAmount.SuggestiveDonations = new SuggestiveDonations();
            charityItem3.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent1 = 10;
            charityItem3.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent2 = 20;
            charityItem3.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent3 = 30;
            charityItem3.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent4 = 40;
            charityItem3.DonationType.DonationPercentAmount.DonationExcludes.IsEnabled = true;
            charityItem3.DonationType.DonationAmounts = new DonationAmounts();
            charityItem3.DonationType.DonationAmounts.IsEnabled = true;
            charityItem3.DonationType.DonationAmounts.AmountOne = 200;
            charityItem3.DonationType.DonationAmounts.AmountTwo = 400;
            charityItem3.DonationType.DonationAmounts.AmountThree = 7000;
            charityItem3.DonationType.DonationAmounts.AmountFour = 9000;
            charityItem3.DonationAmount = new DonationAmount();
            charityItem3.DonationAmount.Amount = 0;
            charityItem3.DonationAmount.SelectAmountStringIcon = IconIds.IMG_DON_2_SELECT;

            var charityItem4 = new CharityItem();
            charityItem4.Id = startId++;
            charityItem4.Name = "Qatar Charity";
            charityItem4.PortraitPoster = "don_4_port_poster.png";
            charityItem4.LandcapsetPoster = "don_4_land_poster.png";
            charityItem4.Logo = "don_4_logo.png";
            charityItem4.DonationType = new DonationType();
            charityItem4.DonationType.IsEnabled = true;
            charityItem4.DonationType.FixedAmount = 70;
            charityItem4.DonationType.FixedDonation = false;
            charityItem4.DonationType.DonationPercentAmount = new DonationPercentAmount();
            charityItem4.DonationType.FixedAmountStringIcon = "don_1_fixed_poster.png";
            charityItem4.DonationType.DonationPercentAmount.IsEnabled = false;
            charityItem4.DonationType.DonationPercentAmount.SuggestiveDonations = new SuggestiveDonations();
            charityItem4.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent1 = 10;
            charityItem4.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent2 = 20;
            charityItem4.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent3 = 30;
            charityItem4.DonationType.DonationPercentAmount.SuggestiveDonations.DonationPercent4 = 40;
            charityItem4.DonationType.DonationPercentAmount.DonationExcludes.IsEnabled = true;
            charityItem4.DonationType.DonationAmounts = new DonationAmounts();
            charityItem4.DonationType.DonationAmounts.IsEnabled = true;
            charityItem4.DonationType.DonationAmounts.AmountOne = 150;
            charityItem4.DonationType.DonationAmounts.AmountTwo = 550;
            charityItem4.DonationType.DonationAmounts.AmountThree = 1350;
            charityItem4.DonationType.DonationAmounts.AmountFour = 2350;
            charityItem4.DonationAmount = new DonationAmount();
            charityItem4.DonationAmount.Amount = 0;
            charityItem4.DonationAmount.SelectAmountStringIcon = IconIds.IMG_DON_2_SELECT;

            MultipleItemsList.Add(charityItem1);
            MultipleItemsList.Add(charityItem2);
            MultipleItemsList.Add(charityItem3);
            MultipleItemsList.Add(charityItem4);

            //StandaloneCharity standaloneCharity01 = new StandaloneCharity();
            //standaloneCharity01.Id = startId++;
            //standaloneCharity01.Name = "Qatar Charity";
            //standaloneCharity01.Banner = "don_1_land_poster.png";
            //standaloneCharity01.AdvertisingImage = "don_1_port_poster.png";


            //var listStandaloneCharity = new List<StandaloneCharity>() { standaloneCharity01, standaloneCharity01, standaloneCharity01, standaloneCharity01 };

            DialogBuilder.Show(IPayDialog.DONATION_SELECT_ANOTHER_CHARITY_DIALOG, StringIds.STRING_DONATION, (iResult, args) =>
            {
                //SelectOtherCharityDialog

            }, true, false, MultipleItemsList, lTotalDonations);
#endif
        }

        void ShowPaymenDonationsDialog()
        {
            long lTotalDonations = 13800;
            var paymentDonations = new List<DonationCharityItem>();

            paymentDonations.Add(new DonationCharityItem()
            {
                Amount = 1800,
                ImgName = IconIds.VECTOR_DONATIONS,
                IsVectorImg = true,
                Name = "Charity 1",
                Index = 1
            });

            paymentDonations.Add(new DonationCharityItem()
            {
                Amount = 1800,
                ImgName = IconIds.VECTOR_DONATIONS,
                IsVectorImg = true,
                Name = "Charity 2",
                Index = 2,
                //HasBottomLine = false
            });

            DialogBuilder.Show(IPayDialog.DONATION_PAYMENTDONATIONS_DIALOG, StringIds.STRING_DONATION, (iResult, args) =>
            {


            }, true, false, paymentDonations, lTotalDonations);
        }

        void ShowDonationAmountEnterDialog()
        {
            long enteredAmount = 0;

            DialogBuilder.Show(IPayDialog.DONATION_AMOUNT_ENTER_DIALOG, StringIds.STRING_DONATION_AMOUNT, (iResult, args) =>
            {
                //DonationAmountEnterDialog
            }, true, false, enteredAmount, true, StringIds.STRING_DONATION, StringIds.STRING_CANCEL, StringIds.STRING_DONATION_OK, false);
        }

        void ShowSetupMerchantAccessDialog()
        {
            var merchantAccessDlgData = new StandardSetupDialogModel()
            {
                CancelTitleId = StringIds.STRING_CANCEL,
                CancelBtnCommandId = GlobalResource.CANCEL_BUTTON,
                OkBtnTitleId = StringIds.STRING_SAVE,
                OKBtnCommandId = GlobalResource.SAVE_BUTTON,
                Items = new List<BaseEditModel>()
                {
                    new OnlyTitleModel()
                    {
                        TitleId = StringIds.STRING_MERCHANT_SETUP,
                        SpanSize = 2
                    },
                    new SwitcherEditModel()
                    {
                        TitleId = StringIds.STRING_ENABLED,
                        Value = true,
                        PropertyName = "merchant_setup_enabled",
                        SpanSize = 1
                    },
                    new InputNumberFixedKeyboardEditModel()
                    {
                        TitleId = StringIds.STRING_PASSCODE,
                        PropertyName = "merchant_setup_passcode",
                        Value = 193217,
                        SpanSize = 1
                    },
                    new OnlyTitleModel()
                    {
                        TitleId = StringIds.STRING_STANDARD_PAYMENT_APP,
                        SpanSize = 2
                    },
                    new SwitcherEditModel()
                    {
                        TitleId = StringIds.STRING_ENABLED,
                        Value = true,
                        PropertyName = "payment_app_enabled",
                        SpanSize = 1

                    },
                    new InputNumberFixedKeyboardEditModel()
                    {
                        TitleId = StringIds.STRING_PASSCODE,
                        PropertyName = "payment_app_passcode",
                        Value = 193217,
                        SpanSize = 1
                    },
                    // new AvatarImageModel()
                    //{
                    //    AvatarTitleId = StringIds.STRING_MERCHANT_IMAGE,
                    //    QrCodeTitleId = StringIds.STRING_MERCHANT_QR,
                    //    AvatarImageName = "dr_michael_patterson",
                    //    SpanSize = 2,
                    //    QrCodeContent = "abcdefdakjkadkahhhh"
                    //},
                }
            };

            DialogBuilder.Show(IShellDialog.STANDARD_SETUP_DIALOG, StringIds.STRING_PASSCODE, (result, args) =>
            {
                //StandardSetupDialog
            }, true, false, merchantAccessDlgData);
        }

        void ShowEpayReviewPaymentDialog()
        {
            //long purchase = 10000;
            //var data = new EpayReviewPaymentDlgData()
            //{
            //    TotalBalance = 23750,
            //    SubHeaderTitle = StringIds.STRING_PURCHASE_AND_FEES
            //};

            //data.PaymentItems.Add(new ResultViewModel()
            //{
            //    Title = StringIds.STRING_FUNCTIONTYPES_SALE,
            //    Value = purchase.ToFormatLocalCurrencyAmount(),
            //    IsRightTextBold = true
            //});

            //data.PaymentItems.Add(new ResultViewModel()
            //{
            //    Title = StringIds.STRING_CASHOUT,
            //    Value = purchase.ToFormatLocalCurrencyAmount(),
            //    IsRightTextBold = true
            //});

            //data.PaymentItems.Add(new ResultViewModel()
            //{
            //    Title = StringIds.STRING_CASHOUTFEE,
            //    Value = purchase.ToFormatLocalCurrencyAmount(),
            //    IsRightTextBold = true
            //});

            //data.PaymentItems.Add(new ResultViewModel()
            //{
            //    Title = StringIds.STRING_2_DEGREES_FORTNIGHTLY,
            //    Value = purchase.ToFormatLocalCurrencyAmount(),
            //    IsRightTextBold = true
            //});

            //data.PaymentItems.Add(new ResultViewModel()
            //{
            //    Title = StringIds.STRING_RESERVE_FUNDS,
            //    Value = purchase.ToFormatLocalCurrencyAmount(),
            //    IsRightTextBold = true
            //});

            //data.PaymentItems.Add(new ResultViewModel()
            //{
            //    Title = StringIds.STRING_GIFT_CARD_SALE,
            //    Value = purchase.ToFormatLocalCurrencyAmount(),
            //    IsRightTextBold = true
            //});

            //data.PaymentItems.Add(new ResultViewModel()
            //{
            //    Title = StringIds.STRING_GIFT_CARD_SALE,
            //    Value = purchase.ToFormatLocalCurrencyAmount(),
            //    IsRightTextBold = true
            //});

            //data.PaymentItems.Add(new ResultViewModel()
            //{
            //    Id = StringIds.STRING_CURRENCY,
            //    Value = "NZ Currency",
            //    IsSpecial = true,
            //    IsRightTextBold = true
            //});

            //DialogBuilder.Show(IPayDialog.EPAY_REVIEW_PAYMENT_DIALOG, StringIds.STRING_CONFIRMATION, (iResult, args) =>
            //{
            //    //EpayReviewPaymentDialog
            //}, true, false, data);
        }

        void ShowEpayConfirmationDialog()
        {
            //EpayConfirmationDlgData dlgData = new EpayConfirmationDlgData()
            //{
            //    TotalBalance = 10000,
            //    MainTitleId = StringIds.STRING_FUNCTIONTYPES_SALE,
            //    MessageId = StringIds.STRING_DELETE_THIS_TRANSACTION_
            //};

            //DialogBuilder.Show(IPayDialog.EPAY_CONFIRMATION_DIALOG, StringIds.STRING_DELETE_TRANSACTION, (iResult, args) =>
            //{
            //    //EpayConfirmationDialog
            //}, true, false, dlgData);
        }

        void ShowCheckIdScanQRCodeDialog()
        {

            //CheckIdScanQRCodeDlgData data = new CheckIdScanQRCodeDlgData()
            //{
            //    TopIconResId = IconIds.VECTOR_TWENTY_FIVE_PLUS_GREEN,
            //    MainTitleId = StringIds.STRING_ALCOHOL,
            //    BottomButtonTextId = StringIds.STRING_CANCEL,
            //    BottomButtonCommand = GlobalResource.BACK_BUTTON,
            //    ReceiptQrCode = "siopv2://authorize?response_type=id_token&scope=openid,IdentityOver18Credential&id_token_type=subject_signed&client_id=https%3A%2F%2Frvp9pgvdv6.execute-api.ap-southeast-2.amazonaws.com%2Fpoc%2Fv1%2Foidc4vc%2Fdia%2Fvp-tokens&response_mode=post&redirect_uri=https%3A%2F%2Frvp9pgvdv6.execute-api.ap-southeast-2.amazonaws.com%2Fpoc%2Fv1%2Foidc4vc%2Fdia%2Fvp-tokens%2FRU5USVRZI2NjNjUwY2FiLTY3OGMtNDI2Yy1hNjc2LWJjYmQyNDBmNTk4NX5ESUdJVEFMX0lEX1RSQU5TQUNUSU9OI2VlM2ExNDZhLTM1MmUtNGQzNy04NWUyLTYxNGYzYjNlOGYyYn4yZjA5Y2UzYi1jODE3LTRiNGItOWU4Ni1kZDA4OWQyMTRjNGU%3D&nonce=RU5USVRZI2NjNjUwY2FiLTY3OGMtNDI2Yy1hNjc2LWJjYmQyNDBmNTk4NX5ESUdJVEFMX0lEX1RSQU5TQUNUSU9OI2VlM2ExNDZhLTM1MmUtNGQzNy04NWUyLTYxNGYzYjNlOGYyYn4yZjA5Y2UzYi1jODE3LTRiNGItOWU4Ni1kZDA4OWQyMTRjNGU%3D&client_metadata=%7B%22subject_syntax_types_supported%22%3A%5Bdid%3Ajwk22%5D%2C%22id_token_signed_response_alg%22%3A%22ES256%22%7D",

            //};

            //DialogBuilder.Show(IPayDialog.CHECK_ID_SCAN_QR_CODE_DIALOG, StringIds.STRING_ID_CHECK, (iResult, args) =>
            //{

            //}, true, false, data);
        }

        void ShowCheckIdResultDialog(DialogCase caseDialog)
        {
            //CheckIdResultDlgData data = new CheckIdResultDlgData();

            //switch (caseDialog)
            //{
            //    case DialogCase.CASE1://Acolhol_18
            //        data.CheckIdAge = CheckIdAge.Eighteen;
            //        data.MainTitleId = StringIds.STRING_ALCOHOL;
            //        data.IsSuccess = true;
            //        break;
            //    case DialogCase.CASE2://Acolhol_18
            //        data.CheckIdAge = CheckIdAge.Eighteen;
            //        data.MainTitleId = StringIds.STRING_ALCOHOL;
            //        data.IsSuccess = false;
            //        break;
            //    case DialogCase.CASE3://EnergyDrinks_16
            //        data.CheckIdAge = CheckIdAge.Sixteen;
            //        data.MainTitleId = StringIds.STRING_ENERGY_DRINKS;
            //        data.IsSuccess = true;
            //        break;
            //    case DialogCase.CASE4://EnergyDrinks_16
            //        data.MainTitleId = StringIds.STRING_ENERGY_DRINKS;
            //        data.CheckIdAge = CheckIdAge.Sixteen;
            //        data.IsSuccess = false;
            //        break;
            //    case DialogCase.CASE5://EntryRestriction_25
            //        data.CheckIdAge = CheckIdAge.TwentyFive;
            //        data.MainTitleId = StringIds.STRING_ENTRY_RESTRICTION;
            //        data.IsSuccess = true;
            //        break;
            //    case DialogCase.CASE6://EntryRestriction_25
            //        data.CheckIdAge = CheckIdAge.TwentyFive;
            //        data.MainTitleId = StringIds.STRING_ENTRY_RESTRICTION;
            //        data.IsSuccess = false;
            //        break;
            //    case DialogCase.CASE7://SmokingBan_2008
            //        data.CheckIdAge = CheckIdAge.TwoThousandAndEight;
            //        data.MainTitleId = StringIds.STRING_SMOKING_BAN;
            //        data.IsSuccess = true;
            //        break;
            //    case DialogCase.CASE8://SmokingBan_2008
            //        data.CheckIdAge = CheckIdAge.TwoThousandAndEight;
            //        data.MainTitleId = StringIds.STRING_SMOKING_BAN;
            //        data.IsSuccess = false;
            //        break;
            //    case DialogCase.CASE9://Cigarettes_18
            //        data.CheckIdAge = CheckIdAge.Eighteen;
            //        data.MainTitleId = StringIds.STRING_CIGARETTES;
            //        data.IsSuccess = true;
            //        break;
            //    case DialogCase.CASE10://Cigarettes_18
            //        data.CheckIdAge = CheckIdAge.Eighteen;
            //        data.MainTitleId = StringIds.STRING_CIGARETTES;
            //        data.IsSuccess = false;
            //        break;
            //    default:
            //        break;
            //}

            //DialogBuilder.Show(IPayDialog.CHECK_ID_RESULT_DIALOG, StringIds.STRING_ID_CHECK_TITLE, (iResult, args) =>
            //{

            //}, true, false, data);
        }

        void ShowCheckIdNotificationDialog(DialogCase caseDialog)
        {
            //var data = new CheckIdNotificationDlgData();

            //switch(caseDialog)
            //{
            //    case DialogCase.CASE1:
            //        data.TopTitleId = StringIds.STRING_DECLINED_BEEFEATERS_GIN;
            //        data.BottomTitleId = StringIds.STRING_AGE_18_RESTRICTIONS;
            //        data.MainIconResId = Resource.Drawable.vector_eighteen_plus_red_no_bg;
            //        break;
            //    case DialogCase.CASE2:
            //        data.TopTitleId = StringIds.STRING_DECLINED_BORN_AFTER_2008;
            //        data.BottomTitleId = StringIds.STRING_MARLBORO_CIGARETTES;
            //        data.MainIconResId = Resource.Drawable.vector_2008_red_no_bg;
            //        break;
            //}

            //DialogBuilder.Show(IPayDialog.CHECK_ID_NOTIFICATION_DIALOG, StringIds.STRING_ID_CHECK_TITLE, (iResult, args) =>
            //{
            //    //CheckIdNotificationDialog
            //}, true, false, data);
        }

        void ShowUnattendedRequestAliPayWeChatDialog(string szQRCode, bool fAliPay = true, bool blockUI = false, ResultStatus status = ResultStatus.None)
        {
            //QrCodeAlipayWeChatDlgData dlgData = new QrCodeAlipayWeChatDlgData();

            //FunctionType iFunctionButton;

            //iFunctionButton = FunctionType.Purchase;

            //var titleId = string.Empty;

            //dlgData.lAmount = 13800;

            //dlgData.fAliPay = fAliPay;

            //dlgData.szQRCode = szQRCode;

            //dlgData.status = status;

            //dlgData.lSurcharge = 8000;

            //switch (iFunctionButton)
            //{
            //    case FunctionType.Refund: titleId = StringIds.STRING_FUNCTIONTYPES_REFUND; break;
            //    case FunctionType.Purchase: titleId = StringIds.STRING_PURCHASE; break;
            //    case FunctionType.PurchaseCash: titleId = StringIds.STRING_PURCHASE_AND_CASH; break;
            //    case FunctionType.Deposit: titleId = StringIds.STRING_DEPOSIT; break;
            //    case FunctionType.CardAuthentication: titleId = StringIds.STRING_CARD_AUTH; break;
            //    case FunctionType.TestComm: titleId = StringIds.STRING_TESTCOMM; break;
            //    case FunctionType.CardStatusCheck: titleId = StringIds.STRING_CARD_CHECK_OPTIONS; break;
            //    case FunctionType.PreAuth: titleId = StringIds.STRING_PRE_AUTH; break;
            //    case FunctionType.CashOut: titleId = StringIds.STRING_CASHOUT; break;
            //    case FunctionType.Void: titleId = StringIds.STRING_VOID; break;
            //    case FunctionType.Adjust: titleId = StringIds.STRING_ADJUST; break;
            //        //case FunctionType.IncrementalAdjust: titleId = StringIds.STRING_INCREMENTAL_ADJUST; break;
            //}
            //dlgData.szTotalTitle = titleId;

            //dlgData.CurrencySymbol = "$";
            //dlgData.szContent = StringIds.STRING_TRANSMISSIONERROR;

            //DialogBuilder.Show(IPayDialog.UNATTENDED_REQUEST_ALIPAY_WECHAT_DIALOG, StringIds.STRING_QR_PAYMENTS, (iResult, args) =>
            //{
            //    //UnattendedRequestAliPayWeChatDialog
            //}, blockUI, false, dlgData);

            ////hardcode in dialog to show all case
            ////_data_PropertyChanged(this, new System.ComponentModel.PropertyChangedEventArgs(nameof(_data.status)));
        }

        void ShowMiniDonationSelectAmountDialog()
        {
#if false

            var listValue = new List<long>() { 200, 300, 1000, 2000, 2500, 3000 };
            MiniDonationSelectAmountDlgData dlgData = new MiniDonationSelectAmountDlgData()
            {
                Amounts = listValue,
                AcceptedCards = new AcceptedCardModel()
                {
                    fAmex = true,
                    fDiners = true,
                    fDiscover = true,
                    fJBC = true,
                    fMasterCard = true,
                    fTroy = true,
                    fUnionPay = true,
                    fVisa = true,
                }

            };

            DialogBuilder.Show(IPayDialog.MINI_DONATION_SELECT_AMOUNT_DIALOG, StringIds.STRING_DONATION, (iResult, args) =>
            {

            }, true, false, dlgData);
#endif
        }

        private void ShowMiniRequestCardDialog(DialogCase caseDialog)
        {
#if false

            var RequestDlgData = new RequestCardDlgData();
            var pInitProcessData = new ShellInitProcessData()
            {
                lAmount = 10000,
                lDiscount = 0,
                lDiscountPercent = 0,
                PaymentDonations = new PaymentDonations()
                {
                    lTotalDonations = 0,
                },
                lTipAmount = 0,
                lCashOut = 2000,
                lCashOutFee = 0,
                lSurChargeFee = 0,
                lSurChargePercent = 0,
                lAccountSurChargeFee = 0,
                lAccountSurChargePercent = 0,
                PaymentVouchers = new PaymentVouchers()
                {
                },
            };

            RequestDlgData.fNoPresentCard = false;
            RequestDlgData.pInitProcessData = pInitProcessData;
            //RequestDlgData.fMultiplePayments = false;
            RequestDlgData.fCanCancel = true;
            RequestDlgData.lTotal = pInitProcessData.lAmount
                                    + pInitProcessData.lTipAmount
                                    + pInitProcessData.lCashOut
                                    + (pInitProcessData.PaymentDonations != null ? pInitProcessData.PaymentDonations.lTotalDonations : 0)
                                    + (pInitProcessData.PaymentVouchers != null ? pInitProcessData.PaymentVouchers.lTotalVouchers : 0);

            RequestDlgData.PresentCardTitleId = StringIds.STRING_PRESENTCARD_TITLE;
            RequestDlgData.IsEmulator = true;
            RequestDlgData.fVisa = true;
            RequestDlgData.fMasterCard = true;
            RequestDlgData.fDiners = true;
            RequestDlgData.fAmex = true;
            RequestDlgData.fJBC = true;
            RequestDlgData.fUnionPay = true;
            RequestDlgData.fTroy = true;
            RequestDlgData.fDiscover = true;

            //RequestDlgData.CardIconResId = IconIds.VECTOR_MINI_TAP_INSERT_CARD;

            switch(caseDialog)
            {
                case DialogCase.CASE1:
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTORTAPCARD;
                    break; 

                case DialogCase.CASE2:
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_PRESENT_INSERT_OR_SWIPE_CARD_UPCASE;

                    break;   
                case DialogCase.CASE3:
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTORSWIPECARD;
                    break;   

                case DialogCase.CASE4:
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_INSERTCARD;
                    break;   

                case DialogCase.CASE5:
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_TAPORSWIPECARD;
                    break;   

                case DialogCase.CASE6:
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_PLEASE_PRESENT_CARD_UPCASE;
                    break; 

                case DialogCase.CASE7:
                    RequestDlgData.PresentCardTitleId = StringIds.STRING_SWIPECARD;
                    break;   
            }
           

            var requestCardDialog = new RequestCardDialog(StringIds.STRING_CANCEL_LOWER, (iResult, args) =>
            {
            }, RequestDlgData);

            requestCardDialog.DialogStyle = DialogStyle.FULLSCREEN;
            requestCardDialog.Show(this);
#endif
        }

        private void ShowMiniDynamicOptionDialog(DialogCase caseDialog)
        {
#if false

            var generalType = new List<GenericType>();

            var item1 = new GenericType();
            var item2 = new GenericType();
            var item3 = new GenericType();

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    item1.Id = AccountType.ACCOUNT_TYPE_CHEQUE;
                    item1.Icon = IconIds.VECTOR_CHEQUE;
                    item1.lszText = StringIds.STRING_ACCOUNTTYPECHEQUE;
                    generalType.Add(item1);

                    item2.Id = AccountType.ACCOUNT_TYPE_SAVINGS;
                    item2.Icon = IconIds.VECTOR_SAVINGS;
                    item2.lszText = StringIds.STRING_ACCOUNTTYPESAVINGS;
                    generalType.Add(item2);

                    item3.Id = AccountType.ACCOUNT_TYPE_CREDIT;
                    item3.Icon = IconIds.VECTOR_CREDIT;
                    item3.lszText = StringIds.STRING_ACCOUNTTYPECREDITCARD;
                    generalType.Add(item3);
                    break;
                case DialogCase.CASE2:

                    item1.Id = AccountType.ACCOUNT_TYPE_CHEQUE;
                    item1.Icon = IconIds.VECTOR_CHEQUE;
                    item1.lszText = StringIds.STRING_ACCOUNTTYPECHEQUE;
                    generalType.Add(item1);

                    item2.Id = AccountType.ACCOUNT_TYPE_SAVINGS;
                    item2.Icon = IconIds.VECTOR_SAVINGS;
                    item2.lszText = StringIds.STRING_ACCOUNTTYPESAVINGS;
                    generalType.Add(item2);
                    break;

                case DialogCase.CASE3:

                    item1.Id = AccountType.ACCOUNT_TYPE_CHEQUE;
                    item1.Icon = IconIds.VECTOR_CHEQUE;
                    item1.lszText = StringIds.STRING_ACCOUNTTYPECHEQUE;
                    generalType.Add(item1);
                    break;

                default:
                    break;
            }

            //ACCOUNT SELECTION CHQ / SAV / CRD is the normal account selection order in NZ
            var sortedGeneralType = generalType.OrderBy(p => p.Id == AccountType.ACCOUNT_TYPE_CHEQUE ? 0 : p.Id == AccountType.ACCOUNT_TYPE_SAVINGS ? 1 : 2).ToList();

            AccountType temp = null;

            var dynamicOptionDialog = new DynamicOptionDialog(StringIds.STRING_CANCEL_LOWER, null, sortedGeneralType, string.Empty);
            dynamicOptionDialog.DialogStyle = DialogStyle.FULLSCREEN;
            dynamicOptionDialog.Show(this);
#endif
        }

        private void ShowMiniEnterPinDialog(DialogCase caseDialog)
        {
#if true
            GetPinNumberDlgData data = new GetPinNumberDlgData();

            long lTotal = 12000;

            data.lAmount = lTotal;

            data.fShowBackButton = true;

            switch (caseDialog)
            {
                case DialogCase.CASE1:

                    data.AccountType = AccountType.ACCOUNT_TYPE_CREDIT;
                    data.IsEmulator = false;
                    data.fPinByPass = false;
                    break;

                case DialogCase.CASE2:

                    data.AccountType = AccountType.ACCOUNT_TYPE_SAVINGS;
                    data.IsEmulator = false;
                    data.fPinByPass = true;
                    break;

                case DialogCase.CASE3:

                    data.AccountType = 0;
                    data.IsEmulator = true;
                    data.fPinByPass = false;
                    break;

                case DialogCase.CASE4:

                    data.AccountType = 0;
                    data.IsEmulator = true;
                    data.fPinByPass = true;
                    break;
            }

            var enterPinDialog = new EnterPinDialog(StringIds.STRING_CANCEL_LOWER, null, data);
            enterPinDialog.DialogStyle = DialogStyle.FULLSCREEN;
            enterPinDialog.Show(this);
#endif
        }

        private void ShowMiniProcessMessageDialog(DialogCase caseDialog)
        {
#if true
            var pProcessingData = new ProcessingData();

            pProcessingData.fAutoClose = true;
            string cancelBtnTitleId = "";

            long amount = 30;

            switch (caseDialog)
            {
                case DialogCase.CASE1:

                    pProcessingData.hTextTitle = $"{Localize.GetString(StringIds.STRING_DONATION).ToUpperInvariant()} {amount.ToFormatLocalCurrencyAmount()}";
                    pProcessingData.hTextOne = Localize.GetString(StringIds.STRING_EMV_PROCESSINGNOW);
                    pProcessingData.hTextTwo = "";
                    pProcessingData.hTextThree = "";
                    break;

                case DialogCase.CASE2:

                    pProcessingData.hTextTitle = Localize.GetString(StringIds.STRING_EMAIL_RECEIPT);
                    pProcessingData.hTextOne = Localize.GetString(StringIds.STRING_EMV_PROCESSINGNOW);
                    pProcessingData.hTextTwo = "";
                    pProcessingData.hTextThree = Localize.GetString(StringIds.STRING_EMV_LEAVECARDINSERTED);
                    break;

                case DialogCase.CASE3:

                    pProcessingData.hTextTitle = Localize.GetString(StringIds.STRING_EMAIL_RECEIPT);
                    pProcessingData.hTextOne = Localize.GetString(StringIds.STRING_EMV_PROCESSINGNOW);
                    pProcessingData.hTextTwo = Localize.GetString(StringIds.STRING_EMV_TERMINALACTIONANALYSIS);
                    pProcessingData.hTextThree = Localize.GetString(StringIds.STRING_EMV_LEAVECARDINSERTED);
                    break;

                case DialogCase.CASE4:

                    pProcessingData.hTextTitle = Localize.GetString(StringIds.STRING_EMAIL_RECEIPT);
                    pProcessingData.hTextOne = Localize.GetString(StringIds.STRING_EMV_PROCESSINGNOW);
                    pProcessingData.hTextTwo = Localize.GetString(StringIds.STRING_EMV_TERMINALACTIONANALYSIS);
                    pProcessingData.hTextThree = Localize.GetString(StringIds.STRING_EMV_LEAVECARDINSERTED);
                    cancelBtnTitleId = StringIds.STRING_TEMPORARILY_HALT_TRANSMISSION;
                    break;
            }

            var enterPinDialog = new ProcessMessageDialog(StringIds.STRING_PROCESSING_TITLE, null, pProcessingData, cancelBtnTitleId);
            enterPinDialog.DialogStyle = DialogStyle.FULLSCREEN;
            enterPinDialog.Show(this);
#endif
        }

        private void ShowMiniApprovalDialog()
        {
#if false

            ApprovalDlgData DlgData = new ApprovalDlgData();

            DlgData.lBalance = 3000;

            DlgData.iEntryMode = ENTRYMODE.EM_MOTO;

            DlgData.fApproved = true;
            DlgData.lpszAboveMainString = $"{Localize.GetString(StringIds.STRING_DONATION).ToUpper()} {DlgData.lBalance.ToFormatLocalCurrencyAmount()}";
            DlgData.lszMainString = Localize.GetString(StringIds.STRING_APPROVED).ToUpper();

            var approvalDialog = new ApprovalDialog(StringIds.STRING_TRANSACTION, null, DlgData);
            approvalDialog.OnResult += (iResult, args) =>
            {
                approvalDialog.Dismiss();
            };
            approvalDialog.DialogStyle = DialogStyle.FULLSCREEN;
            approvalDialog.Show(this);
#endif
        }

        private void ShowMiniEnterAccessCodeDialog()
        {
#if false

            DialogBuilder.Show(IPayDialog.MINI_ENTER_ACCESS_CODE_DIALOG, StringIds.STRING_DONATION_APP, (iResult, args) =>
            {
                //MiniEnterAccessCodeDialog
            }, true, false);
#endif
        }

        private void ShowMiniDonationSetupMenuDialog()
        {
#if true

            var menuItems = new SelFncDlgData()
            {
                iPage = 0,
                iMaxPage = 4,
                iMinPage = 1,
                pIdProcessor = 0,
                fShowLogout = false,
                fGrid = false,
                fModeDisplay = false,
                pIdSecurityUser = 0,
            };

            menuItems.FunctionButtons = new List<SelectButton>();

            menuItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_DONATION_AMOUNTS,
                Title = StringIds.STRING_DONATION_AMOUNTS,
                idImage = IconIds.VECTOR_DONATION_PAYMENTS,
                IdProcessor = 0,
                iCommand = GlobalResource.OK_BUTTON
            });

            menuItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_ADMIN_SETUP,
                Title = StringIds.STRING_ADMIN_SETUP,
                idImage = IconIds.VECTOR_SETUP,
                IdProcessor = 0,
                iCommand = GlobalResource.SETUP_BUTTON
            });

            DialogBuilder.Show(IPayDialog.MENU_DIALOG, StringIds.STRING_MENU, (iResult, args) =>
            {

            }, true, false, menuItems);
#endif
        }

        private void ShowMiniFixedKeyboardInputDialog()
        {
#if true

            var inputNumber = new InputNumberFixedKeyboardEditModel()
            {
                HeaderTitleId = StringIds.STRING_ACCESSCODE,
                TitleId = StringIds.STRING_ACCESSCODE,
                Value = "876543",
                MaxLength = 8,
                MinLength = 1,
                LeftTitleId = StringIds.STRING_CANCEL,
                AboveHeaderAmount = 6000,
                AboveHeaderTitleId = StringIds.STRING_ACCESSCODE,
            };

            var dialogNumber = new FixedKeyboardInputDialog(inputNumber, (obj) =>
            {

            });

            IDialogEvent releaseDelegate = null;
            releaseDelegate = () =>
            {

            };

            dialogNumber.OnLoadedEvt += releaseDelegate;

            dialogNumber.Show(CrossCurrentActivity.Current.Activity);
#endif
        }

        private void ShowMiniDonationEditAmountMenuDialog()
        {
#if true

            var donationAmountsDlgData = new StandardSetupDialogModel();

            int index = 0;

            IList<long> listAmount = new List<long>() { 200, 300, 1000, 2000, 3000, 5000 };

            foreach (long amount in listAmount)
            {
                string propertyName = $"{Localize.GetString(StringIds.STRING_AMOUNT)} {index + 1}";

                donationAmountsDlgData.Items.Add(new InputAmountEditModel()
                {
                    PropertyName = propertyName,
                    TitleId = propertyName,
                    Value = amount,
                    HeaderTitleId = StringIds.STRING_DONATION_AMOUNT
                });

                index++;
            }

            DialogBuilder.Show(IPayDialog.STANDARD_SETUP_DIALOG, StringIds.STRING_DONATION_AMOUNTS, (iResult, args) =>
            {
                //StandardSetupDialog
            }, true, false, donationAmountsDlgData);
#endif
        }

        private void ShowPrintPreviewDialog()
        {
#if true
            var printPreviewDlgData = new PrintPreviewDlgData();

            //printPreviewDlgData. = "GetHtmlReviewReceipt(pPrintJobRec, fCustomer)";
            printPreviewDlgData.fAutoRun = false;
            printPreviewDlgData.fRunPrintingAnimation = false;
            printPreviewDlgData.fWaitFinishAnimation = true;

            DialogBuilder.Show(IShellDialog.PRINT_PREVIEW_DIALOG, false, StringIds.STRING_REVIEW_RECEIPT, null, false, false, printPreviewDlgData);
#endif
        }

        private void ShowEpayProducts()
        {
#if false
            var selectFuncDialogDta = new SelFncDlgData()
            {
                iPage = 0,
                iMaxPage = 4,
                iMinPage = 1,
                pIdProcessor = 0,
                fShowLogout = false,
                fGrid = false,
                fModeDisplay = true,
                strListTitle = GlobalConstants.EZIPAY_PROCESSOR_NAME,
                FunctionButtons = new List<SelectButton>()
                            {
                                new SelectButton()
                                {
                                    iCommandLang = StringIds.STRING_GIFT_CARD_SALE,
                                    idImage = IconIds.VECTOR_GIFT_CARD,
                                    iCommand = GlobalResource.SELECT_BUTTON,
                                },
                                new SelectButton()
                                {
                                    iCommandLang = StringIds.STRING_VOUCHER_SALE,
                                    idImage = IconIds.VECTOR_GIFT_CARD,
                                    iCommand = GlobalResource.SELECT_BUTTON,
                                },
                                new SelectButton()
                                {
                                    iCommandLang = StringIds.STRING_GIFT_CARD_BALANCE_ENQUIRY,
                                    idImage = IconIds.VECTOR_GIFT_CARD,
                                    iCommand = GlobalResource.SELECT_BUTTON,
                                },
                                new SelectButton()
                                {
                                    iCommandLang =   StringIds.STRING_GS_WALLET_DIGITAL_PURCHASE,
                                    iCommand = GlobalResource.SELECT_BUTTON,
                                    idImage = IconIds.VECTOR_GIFT_CARD,
                                },
                                new SelectButton()
                                {
                                    iCommandLang = StringIds.STRING_RESERVE_FUNDS,
                                    iCommand = GlobalResource.SELECT_BUTTON,
                                    idImage = IconIds.ICON_RESERVE_FUNDS,
                                },
                                new SelectButton()
                                {
                                    iCommandLang = StringIds.STRING_REDEEM_FUNDS,
                                    iCommand = GlobalResource.SELECT_BUTTON,
                                    idImage = IconIds.ICON_REDEEM_FUNDS,
                                },
                                new SelectButton()
                                {
                                    iCommandLang = StringIds.STRING_MANAGER,
                                    iCommand = GlobalResource.SELECT_BUTTON,
                                    idImage = IconIds.ICON_EPAY_MANAGER,
                                },
                            }
            };


            DialogBuilder.Show(IPayDialog.MENU_DIALOG, StringIds.STRING_TRANSACTION, (iResult, args) =>
            {


            }, true, false, selectFuncDialogDta);
#endif
        }

        private void ShowCheckItemsDialog()
        {
#if false
            CheckItemsDlgData dlgData;
            dlgData = new CheckItemsDlgData()
            {
                RefNumber = "876345",
                RefTypeStringIds = StringIds.STRING_TABLE,
                GuestName = "David",
                TotalAmount = 13800
            };

            dlgData.SaleItems.Add(new SaleItemViewModel()
            {
                Name = "Misc",
                ItemType = SaleItemViewModel.ViewType.Category
            });

            dlgData.SaleItems.Add(new SaleItemViewModel()
            {
                Name = $"1 Instant Kiwi 16 None",
                Quantity = 1,
                Amount = 1320,
                Id = "1",
                IsRejected = false,
                RejectedReason = String.Empty,
                ItemType = SaleItemViewModel.ViewType.Item
            });

            dlgData.SaleItems.Add(new SaleItemViewModel()
            {
                Name = $"1 Cigarettes 18 None",
                Quantity = 1,
                Amount = 1440,
                Id = "2",
                IsRejected = false,
                RejectedReason = String.Empty,
                ItemType = SaleItemViewModel.ViewType.Item
            });

            dlgData.SaleItems.Add(new SaleItemViewModel()
            {
                Name = "Drinks",
                ItemType = SaleItemViewModel.ViewType.Category
            });

            dlgData.SaleItems.Add(new SaleItemViewModel()
            {
                Name = $"1 Energy Drinks 16 None",
                Quantity = 1,
                Amount = 1440,
                Id = "3",
                IsRejected = false,
                RejectedReason = String.Empty,
                ItemType = SaleItemViewModel.ViewType.Item
            });


            DialogBuilder.Show(IPayDialog.CHECK_ITEMS_DIALOG, StringIds.STRING_CHECK_ITEMS, (iResult, args) =>
            {
                //CheckItemsDialog
            }, true, false, dlgData);
#endif
        }

        private void ShowVoucherOptions()
        {
#if false
            string menuTitleId = StringIds.STRING_VOUCHER_SALE;

            var menuViewItems = new SelFncDlgData()
            {
                iPage = 0,
                iMaxPage = 4,
                iMinPage = 1,
                pIdProcessor = 0,
                fShowLogout = false,
                fGrid = true,
                fModeDisplay = true,
                strListTitle = StringIds.STRING_VOUCHER_OPTIONS.GetString(),
                pIdSecurityUser = 0,
                FunctionButtons = new List<SelectButton>()
            };
            var icon = IconIds.VECTOR_GIFT_CARD;

            icon = IconIds.ICON_EPAY_MOBILE;
            menuViewItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = "Mobile",
                Title = "Mobile",
                IsVectorDrawble = true,
                idImage = icon,
                Value = 1,
                iCommand = GlobalResource.SELECT_BUTTON
            });

            icon = IconIds.ICON_EPAY_ONLINE_CASH;
            menuViewItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = "Online Cash",
                Title = "Online Cash",
                IsVectorDrawble = true,
                idImage = icon,
                Value = 2,
                iCommand = GlobalResource.SELECT_BUTTON
            });

            icon = IconIds.ICON_EPAY_GAMING;
            menuViewItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = "Gaming",
                Title = "Gaming",
                IsVectorDrawble = true,
                idImage = icon,
                Value = 3,
                iCommand = GlobalResource.SELECT_BUTTON
            });

            icon = IconIds.ICON_EPAY_SOFTWARE;
            menuViewItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = "Software",
                Title = "Software",
                IsVectorDrawble = true,
                idImage = icon,
                Value = 4,
                iCommand = GlobalResource.SELECT_BUTTON
            });

            icon = IconIds.ICON_EPAY_STREAMING;
            menuViewItems.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = "TV Entertainment",
                Title = "TV Entertainment",
                IsVectorDrawble = true,
                idImage = icon,
                Value = 5,
                iCommand = GlobalResource.SELECT_BUTTON
            });

            DialogBuilder.Show(IPayDialog.MENU_DIALOG, menuTitleId, (iResult, args) =>
            {

            }, true, false, menuViewItems);
#endif
        }

        private void ShowTMSResultDialog()
        {
            var logonResults = new List<TMSResult>();

            logonResults.Add(new TMSResult() { iStatus = ResultStatus.Declined, MerchantName = "Loi", Message = StringIds.STRING_UPDATE_FAILED.GetString() });
            logonResults.Add(new TMSResult() { iStatus = ResultStatus.Approval, MerchantName = "Kha", Message = StringIds.STRING_UPDATED_SUCCESSFULLY.GetString() });

            DialogBuilder.Show(IShellDialog.TMS_RESULT_DIALOG, true, StringIds.STRING_NOTIFICATION, null, true, false, logonResults);
        }

        private void ShowSinatureApproval()
        {
#if true
            ApprovalDlgData hwndApprovalDlg = new ApprovalDlgData();
            hwndApprovalDlg.PrintStage = PrintStage.Printing;
            hwndApprovalDlg.lpszThirdResult = Localize.GetString(true ? StringIds.STRING_PRINTING_CUSTOMER_COPY : StringIds.STRING_PRINTING_MERCHANT_COPY).ToUpperInvariant();
            hwndApprovalDlg.lszMainString = Localize.GetString(StringIds.STRING_SIGNATURE_REQUIRED).ToUpperInvariant();
            hwndApprovalDlg.IdBitmap = GlobalResource.MB_ICON_SIGNATURE_RESULT;

            var approvalDialog = new ShellUI.ApprovalDialog(StringIds.STRING_CONFIRM_SIGNATURE, null, hwndApprovalDlg);
            //approvalDialog.OnResult += (iResult, args) =>
            //{
            //    approvalDialog.Dismiss();
            //};
            approvalDialog.DialogStyle = DialogStyle.FULLSCREEN;
            approvalDialog.Show(this);
#endif
        }

        private void ShowConfirmSignature()
        {
            MessageType dialog = null;

            ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_CONFIRM_SIGNATURE, StringIds.STRING_CONFIRM_SIGNATURE_IS_CORRECT_UPCASE, false, GlobalResource.MB_YESNO, ref dialog, GlobalResource.MB_ICON_SIGNATURE_RESULT, aboveMsg: StringIds.STRING_SIGNATURE_REQUIRED, fAboveMsgActualText: false);
        }

        private void ShowUserLoggedInDialog()
        {
#if true
            var items = new List<SelectOptionItem>()
            {
                new SelectOptionItem()
                {
                    Command = GlobalResource.CHANGE_BUTTON,
                    TitleId = StringIds.CHANGE_MERCHANT,
                    VectorIconResName = IconIds.VECTOR_CHANGE_MERCHANT
                },
                new SelectOptionItem()
                {
                    Command = GlobalResource.MENU_ITEM_MERCHANT_SHIFTS,
                    TitleId = StringIds.STRING_MERCHANT_SHIFTS,
                    VectorIconResName = IconIds.VECTOR_MERCHANT_SHIFT_GRAY
                },
                new SelectOptionItem()
                {
                    Command = GlobalResource.MENU_ITEM_HELP,
                    TitleId = StringIds.STRING_HELP,
                    VectorIconResName = IconIds.VECTOR_HELP_GRAY
                },
                new SelectOptionItem()
                {
                    Command = GlobalResource.MENU_ITEM_USER_LOGOUT,
                    TitleId = StringIds.STRING_EMPLOYEE_LOGOUT,
                    VectorIconResName = IconIds.VECTOR_USER_LOGOUT
                },
            };

            UserLoggedInDlgData data = new UserLoggedInDlgData()
            {
                MenuItems = items,
                IsShowChangeMerchant = true,
                MerchantIcon = "dr_michael_patterson",
                MerchantName = "Madison",
                TitleId = StringIds.CHANGE_MERCHANT,
                UserPasscode = "123"
            };
            string title = StringIds.STRING_USER_LOGGED_IN;

            DialogBuilder.Show(IPayDialog.USER_LOGGED_IN_DIALOG, title, (iResult, args) =>
            {

            }, true, true, data);
#endif
        }

        void ShowIShellDialog_ReviewTransDialog()
        {
#if true
            ReviewDlgData dlgDataReview = new ReviewDlgData()
            {
                lTotal = 13800,
                pInitProcessData = new ShellInitProcessData()
                {
                    //lAccountSurChargeFee = 1000,
                    //lAccountSurChargePercent = 10,
                    lAmount = 3800,
                    lCashOut = 1800,
                    lCashOutFee = 1700,
                    lTipAmount = 1800,
                    //lSurChargeFee = 1200
                },
                TitleId = StringIds.STRING_PURCHASE_FEES
            };

            //ReviewTransDialog
            DialogBuilder.Show(IShellDialog.TRANS_REVIEW_DIALOG, StringIds.STRING_PURCHASE, null, true, false, dlgDataReview);
#endif

        }

        void ShowPaymentEntryListDialog(DialogCase caseDialog)
        {
#if false
            PaymentEntryListDlgData data = new PaymentEntryListDlgData();
            data.SubHeaderTitleId = StringIds.STRING_BALANCE;
            data.BalanceAmount = 5300;
            string headerTitleId = string.Empty;

            data.PaymentEntryItems.Add(new PaymentEntryItemViewModel()
            {
                ImageResId = Resource.Drawable.vector_visa_bg,
                //ImageResId = IconIds.VECTOR_VISA_BG,
                CustomerName = "",
                Amount = 500,
                IsPaid = true,
                ItemName = "Tender 1"
            });

            data.PaymentEntryItems.Add(new PaymentEntryItemViewModel()
            {
                ImageResId = Resource.Drawable.vector_eft_pos_bg,
                //ImageResId = IconIds.VECTOR_EFT_POS_BG,
                CustomerName = "",
                Amount = 1000,
                IsPaid = true,
                ItemName = "Tender 2"
            });

            data.PaymentEntryItems.Add(new PaymentEntryItemViewModel()
            {
                ImageResId = Resource.Drawable.vector_cash_only,
                //ImageResId = IconIds.VECTOR_CASH_ONLY,
                CustomerName = "",
                Amount = 1500,
                IsPaid = true,
                ItemName = "Tender 3"
            });

            data.PaymentEntryItems.Add(new PaymentEntryItemViewModel()
            {
                ImageResId = Resource.Drawable.vector_american_express_bg,
                //ImageResId = IconIds.VECTOR_AMERICAN_EXPRESS_BG,
                CustomerName = "",
                Amount = 2000,
                IsPaid = true,
                ItemName = "Tender 4"
            });

            data.PaymentEntryItems.Add(new PaymentEntryItemViewModel()
            {
                ImageResId = Resource.Drawable.vector_no_payment_type_bg,
                //ImageResId = IconIds.VECTOR_NO_PAYMENT_TYPE_BG,
                CustomerName = "",
                Amount = 2500,
                IsPaid = false,
                ItemName = "Tender 5"
            });

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    data.IsShowReducePurchaseAmountButton = false;
                    headerTitleId = StringIds.STRING_SPLIT_PAY;
                    break;

                case DialogCase.CASE2:
                    data.IsShowReducePurchaseAmountButton = true;
                    headerTitleId = StringIds.STRING_MULTI_TENDER;
                    break;
            }

            DialogBuilder.Show(IPayDialog.PAYMENT_ENTRY_LIST_DIALOG, headerTitleId, (iResult, args) =>
            {

                //PaymentEntryListDialog
            }, true, false, data);
#endif
        }

        void ShowCommonReviewDialog(DialogCase caseDialog)
        {
#if false

            CommonReviewDlgData dlgData = new CommonReviewDlgData();
            dlgData.TotalAmount = 10000;
            string headerTitleId = string.Empty;

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    dlgData.SubHeaderTitleId = StringIds.STRING_PURCHASE_FEES;
                    headerTitleId = StringIds.STRING_SPLIT_REVIEW;
                    dlgData.BalanceAmount = 5300;
                    dlgData.ReviewType = ReviewType.SPLIT_PAY;
                    dlgData.IsShowButtonAmount = false;
                    dlgData.RightButtonTextId = StringIds.STRING_DONE;
                    dlgData.IsShowLeftButton = false;
                    break;

                case DialogCase.CASE2:
                    dlgData.SubHeaderTitleId = StringIds.STRING_PURCHASE_FEES;
                    headerTitleId = StringIds.STRING_TENDER_REVIEW;
                    dlgData.TotalAmount = 5200;
                    dlgData.ReviewType = ReviewType.TENDER;

                    dlgData.TenderItems.Add(new TenderModel() { NumOrder = "T1", TenderName = Localize.GetString(StringIds.STRING_VISA_CREDIT), Amount = 1500, IsValuePrimaryColor = false });
                    dlgData.TenderItems.Add(new TenderModel() { NumOrder = "T2", TenderName = Localize.GetString(StringIds.STRING_EFT_POS), Amount = 1500, IsValuePrimaryColor = false });
                    dlgData.TenderItems.Add(new TenderModel() { NumOrder = "T3", TenderName = Localize.GetString(StringIds.STRING_CASH), Amount = 1500, IsValuePrimaryColor = false });
                    dlgData.TenderItems.Add(new TenderModel() { NumOrder = "T4", TenderName = Localize.GetString(StringIds.STRING_AMEX), Amount = 1500, IsValuePrimaryColor = false });
                    dlgData.TenderItems.Add(new TenderModel() { NumOrder = "T5", TenderName = Localize.GetString(StringIds.STRING_VOUCHER), Amount = 1500, IsValuePrimaryColor = false });
                    dlgData.TenderItems.Add(new TenderModel() { NumOrder = "", TenderName = Localize.GetString(StringIds.STRING_BALANCE), Amount = 500, IsValuePrimaryColor = true });
                    dlgData.IsShowButtonAmount = false;
                    dlgData.RightButtonTextId = StringIds.STRING_DONE;
                    dlgData.IsShowLeftButton = false;

                    break;

                case DialogCase.CASE3:
                    dlgData.SubHeaderTitleId = string.Format("{0} {1}", StringIds.STRING_TENDER.GetString(), 5);
                    headerTitleId = StringIds.STRING_CONFIRMATION;
                    dlgData.TotalAmount = 2250;
                    dlgData.ReviewType = ReviewType.TENDER;

                    dlgData.TenderItems.Add(new TenderModel() { NumOrder = "", TenderName = Localize.GetString(StringIds.STRING_PURCHASE), Amount = 1500, IsValuePrimaryColor = false });
                    dlgData.TenderItems.Add(new TenderModel() { NumOrder = "", TenderName = $"{Localize.GetString(StringIds.STRING_DONATION)} ({Localize.GetString(StringIds.STRING_CHARITY)} 1)", Amount = 1500, IsValuePrimaryColor = false });
                    dlgData.TenderItems.Add(new TenderModel() { NumOrder = "", TenderName = $"{Localize.GetString(StringIds.STRING_DONATION)} ({Localize.GetString(StringIds.STRING_CHARITY)} 2)", Amount = 1500, IsValuePrimaryColor = false });
                    dlgData.TenderItems.Add(new TenderModel() { NumOrder = "", TenderName = Localize.GetString(StringIds.STRING_TIP), Amount = 1500, IsValuePrimaryColor = false });
                    dlgData.IsShowButtonAmount = true;
                    dlgData.RightButtonTextId = StringIds.STRING_OK;
                    dlgData.IsShowLeftButton = true;

                    break;
            }

            dlgData.PaymentEntryItems.Add(new PaymentEntryItemViewModel()
            {
                //ImageResId = Resource.Drawable.vector_visa_bg,
                ImageResId = IconIds.VECTOR_VISA_BG,
                CustomerName = "David Smith",
                Amount = 500,
                IsPaid = true,
                ItemName = "SP 1",
                IsShowInfoBtn = true
            });

            dlgData.PaymentEntryItems.Add(new PaymentEntryItemViewModel()
            {
                //ImageResId = Resource.Drawable.vector_eft_pos_bg,
                ImageResId = IconIds.VECTOR_EFT_POS_BG,
                CustomerName = "",
                Amount = 1000,
                IsPaid = true,
                ItemName = "SP 2",
                IsShowInfoBtn = true

            });

            dlgData.PaymentEntryItems.Add(new PaymentEntryItemViewModel()
            {
                //ImageResId = Resource.Drawable.vector_cash_only,
                ImageResId = IconIds.VECTOR_CASH_ONLY,
                CustomerName = "Sandra Davis",
                Amount = 1500,
                IsPaid = true,
                ItemName = "SP 3",
                IsShowInfoBtn = true

            });

            dlgData.PaymentEntryItems.Add(new PaymentEntryItemViewModel()
            {
                //ImageResId = Resource.Drawable.vector_american_express_bg,
                ImageResId = IconIds.VECTOR_AMERICAN_EXPRESS_BG,
                CustomerName = "",
                Amount = 2000,
                IsPaid = true,
                ItemName = "SP 4",
                IsShowInfoBtn = true

            });

            dlgData.PaymentEntryItems.Add(new PaymentEntryItemViewModel()
            {
                //ImageResId = Resource.Drawable.vector_no_payment_type_bg,
                ImageResId = IconIds.VECTOR_NO_PAYMENT_TYPE_BG,
                CustomerName = "",
                Amount = 2500,
                IsPaid = true,
                ItemName = "SP 5",
                IsShowInfoBtn = true

            });

            //
            

            DialogBuilder.Show(IPayDialog.COMMON_REVIEW_DIALOG, headerTitleId, (iResult, args) =>
            {

                //CommonReviewDialog
            }, true, false, dlgData);
#endif
        }

        void ShowIPayDialog_ReviewTransDialog()
        {
#if true
            string dlgTitleId = StringIds.STRING_CONFIRMATION;
            InitProcessData pInitProcessData = new InitProcessData();

            ReviewTransDlgData dlgData = new ReviewTransDlgData();
            dlgData.TotalAmount = 13800;
            dlgData.IsShowEditButton = false;
            dlgData.IsShowCurrencyBottomButton = true;
            dlgData.LeftButtonTitleId = StringIds.STRING_USERS_CANCELTRANS;

            switch (pInitProcessData.iFunctionButton)
            {
                case GlobalResource.FNC_BANKCASHADVANCE_BUTTON:

                    dlgData.TitleId = StringIds.STRING_CASHOUT_AND_FEES;

                    break;

                case GlobalResource.FNC_REFUND_ONLY:
                case GlobalResource.FNC_REFUND_BUTTON:
                case GlobalResource.FNC_REFUND_PURCHASE:

                    dlgData.TitleId = StringIds.STRING_REFUND_AND_FEES;

                    break;

                default:

                    dlgData.TitleId = StringIds.STRING_PURCHASE_AND_EXTRAS;

                    break;
            }

            pInitProcessData.lAmount = 10000;
            if (pInitProcessData.lAmount > 0)
            {
                dlgData.ListResult.Add(new ResultViewModel()
                {
                    Title = StringIds.STRING_PURCHASE,
                    Value = pInitProcessData.lAmount.ToFormatLocalCurrencyAmount(),
                    IsRightTextBold = true
                });
            }

            pInitProcessData.PaymentVouchers.Vouchers.Add(new PaymentVoucher() { lVoucher = 100, Name = "Voucher01" });
            pInitProcessData.PaymentVouchers.Vouchers.Add(new PaymentVoucher() { lVoucher = 200, Name = "Voucher02" });
            if (pInitProcessData.PaymentVouchers != null && pInitProcessData.PaymentVouchers.Vouchers != null && pInitProcessData.PaymentVouchers.Vouchers.Any())
            {
                foreach (var item in pInitProcessData.PaymentVouchers.Vouchers)
                {
                    dlgData.ListResult.Add(new ResultViewModel()
                    {
                        Title = $"{StringIds.STRING_VOUCHER.GetString()} {item.Name}",
                        Value = item.lVoucher.ToFormatLocalCurrencyAmount(),
                        IsRightTextBold = true
                    });
                }
            }

            pInitProcessData.lCashOut = 500;
            if (pInitProcessData.lCashOut > 0)
            {
                dlgData.ListResult.Add(new ResultViewModel()
                {
                    Title = StringIds.STRING_CASH_OUT,
                    Value = pInitProcessData.lCashOut.ToFormatLocalCurrencyAmount(),
                    IsRightTextBold = true
                });
            }

            pInitProcessData.lCashOutFee = 600;
            if (pInitProcessData.lCashOutFee > 0)
            {
                dlgData.ListResult.Add(new ResultViewModel()
                {
                    Title = StringIds.STRING_CASHOUTFEE,
                    Value = pInitProcessData.lCashOutFee.ToFormatLocalCurrencyAmount(),
                    IsRightTextBold = true
                });
            }

            pInitProcessData.Donations = new PaymentDonations()
            {
                lTotalDonations = 500
            };

            pInitProcessData.Donations.Donations.Add(new PaymentDonation() { Name = "Donation 1", lDonation = 100 });
            pInitProcessData.Donations.Donations.Add(new PaymentDonation() { Name = "Donation 2", lDonation = 200 });

            if (pInitProcessData.Donations?.lTotalDonations > 0)
            {
                foreach (var item in pInitProcessData.Donations.Donations)
                {
                    dlgData.ListResult.Add(new ResultViewModel()
                    {
                        Id = StringIds.STRING_DONATION,
                        Title = StringIds.STRING_DONATION,
                        DataValueString = item.Name,
                        Value = item.lDonation.ToFormatLocalCurrencyAmount(),
                        IsActualTitle = true,
                        IsRightTextBold = true
                    });
                }
            }

            pInitProcessData.lTipAmount = 200;
            if (pInitProcessData.lTipAmount > 0)
            {
                dlgData.ListResult.Add(new ResultViewModel()
                {
                    Title = StringIds.STRING_TIP,
                    Value = pInitProcessData.lTipAmount.ToFormatLocalCurrencyAmount(),
                    IsRightTextBold = true
                });
            }

            pInitProcessData.dPreCashOutSurchargePercent = 2;
            if (pInitProcessData.dPreCashOutSurchargePercent > 0)
            {
                dlgData.ListResult.Add(new ResultViewModel()
                {
                    Id = StringIds.STRING_PRE_CASHOUT_SURCHARGE,
                    Title = StringIds.STRING_SERVICE_FEE,
                    Value = ((long)((((double)pInitProcessData.lCashOut) / 100) * pInitProcessData.dPreCashOutSurchargePercent)).ToFormatLocalCurrencyAmount(),
                    DataValueString = pInitProcessData.dPreCashOutSurchargePercent.ToString(),
                    IsActualTitle = true,
                    IsRightTextBold = true
                });
            }

            pInitProcessData.lPreCashOutSurcharge = 100;
            if (pInitProcessData.lPreCashOutSurcharge > 0)
            {
                dlgData.ListResult.Add(new ResultViewModel()
                {
                    Title = StringIds.STRING_SERVICE_FEE,
                    Value = pInitProcessData.lPreCashOutSurcharge.ToFormatLocalCurrencyAmount(),
                    IsRightTextBold = true
                });
            }

            var tax = 100;

            if (tax > 0)
            {
                dlgData.ListResult.Add(new ResultViewModel()
                {
                    Title = StringIds.STRING_TAX,
                    Value = tax.ToFormatLocalCurrencyAmount(),
                    IsRightTextBold = true
                });
            }

            var surcharge = 100;

            if (surcharge > 0)
            {
                dlgData.ListResult.Add(new ResultViewModel()
                {
                    Title = StringIds.STRING_SURCHARGE,
                    Value = surcharge.ToFormatLocalCurrencyAmount(),
                    IsRightTextBold = true
                });
            }

            dlgData.ListResult.Add(new ResultViewModel()
            {
                Id = StringIds.STRING_CURRENCY,
                DataValueString = "$",
                IsSpecial = true,
                IsRightTextBold = true,
                //IsTitlePrimaryColor = true
            });

            DialogBuilder.Show(IPayDialog.REVIEW_TRANS_DIALOG, dlgTitleId, (iResult, args) =>
            {
            }, true, false, dlgData, GlobalResource.CANCEL_TRANS);
#endif
        }

        void ShowCustomerDetailsDialog()
        {
            var dlgData = new CustomerDetailsDlgData()
            {
                Name = "Split 1 Payment",
                CellNumber = "099356876",
                AreaCode = "+64",
                Email = "davidsmith@gmail.com",
                LeftBtnStringId = StringIds.STRING_PRINT_UPCASE,
                LeftBtnCommand = GlobalResource.CANCEL_BUTTON,
                IsReadOnly = true,
                IsShowCustomerIdButton = true,
            };

            DialogBuilder.Show(IPayDialog.VIEW_CUSTOMER_DETAILS_DIALOG, StringIds.STRING_CUSTOMER_DETAILS, (iResult, args) =>
            {
                //CustomerDetailsDialog
            }, true, false, dlgData);
        }

        void ShowCustomerDetailsMenuDialog(DialogCase caseDialog)
        {
#if false
            var dlgData = new CustomerDetailsMenuDlgData()
            {
                AmountTitleId = StringIds.STRING_PURCHASE.GetString(),
                Amount = 2000,
                CustomerName = "David Smith",
            };

            bool isShowRefundReasonButton = false;

            switch (caseDialog)
            {
                case DialogCase.CASE1:
                    dlgData.AmountTitleId = string.Format(Localize.GetString(StringIds.STRING_SPLIT_PAYMENT), "1");
                    dlgData.IsShowCustomerName = true;
                    dlgData.IsShowAdjustAmount = true;
                    break;
                case DialogCase.CASE2:
                    dlgData.AmountTitleId = Localize.GetString(StringIds.STRING_PRE_AUTH_AMOUNT);
                    dlgData.IsShowCustomerName = false;
                    dlgData.IsShowAdjustAmount = false;
                    break;
                case DialogCase.CASE3:
                    dlgData.AmountTitleId = Localize.GetString(StringIds.STRING_VISA_DEBIT);
                    dlgData.IsShowCustomerName = false;
                    dlgData.IsShowAdjustAmount = false;
                    isShowRefundReasonButton = true;
                    break;
                case DialogCase.CASE4: break;
            }

            dlgData.FunctionButtons = new List<SelectButton>();

            dlgData.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_NOTES,
                Title = StringIds.STRING_NOTES,
                idImage = IconIds.VECTOR_NOTE,
                IdProcessor = 0,
                iCommand = GlobalResource.NOTE_BUTTON,
                IsVectorDrawble = true
            });

            dlgData.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_CUSTOMER_ID,
                Title = StringIds.STRING_CUSTOMER_ID,
                idImage = IconIds.VECTOR_CUSTOMER_DETAILS_GRAY_BG,
                IdProcessor = 0,
                iCommand = GlobalResource.ICUSTOMER_ID_BUTTON,
                IsVectorDrawble = true

            });

            dlgData.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_REFERENCE_DETAILS,
                Title = StringIds.STRING_REFERENCE_DETAILS,
                idImage = IconIds.VECTOR_DIAGNOSTIC_ENQUIRY,
                IdProcessor = 0,
                iCommand = GlobalResource.REFERENCE_BUTTON,
                IsVectorDrawble = true

            });

            if (isShowRefundReasonButton)
            {
                dlgData.FunctionButtons.Add(new SelectButton()
                {
                    iCommandLang = StringIds.STRING_REFUND_REASON,
                    Title = StringIds.STRING_REFUND_REASON,
                    idImage = IconIds.VECTOR_REFUND_REASON,
                    IdProcessor = 0,
                    iCommand = GlobalResource.REFERENCE_BUTTON,
                    IsVectorDrawble = true

                });
            }

            DialogBuilder.Show(IPayDialog.CUSTOMER_DETAILS_MENU_DIALOG, StringIds.STRING_CUSTOMER_DETAILS, (iResult, args) =>
            {
                //CustomerDetailsMenuDialog
            }, true, false, dlgData);
#endif
        }

        void ShowCommonCustomerDetailsMenu()
        {
#if false
            CustomerDetailsContext context = new CustomerDetailsContext();

            context.Amount = 2000;
            context.AmountTitleId = string.Format(Localize.GetString(StringIds.STRING_SPLIT_PAYMENT), "1");
            context.TransactionTypeTitleId = StringIds.STRING_PURCHASE;
            context.ReferenceType = 1;
            context.FunctionType = FunctionType.Refund;

            var dlgData = new CustomerDetailsMenuDlgData()
            {
                Amount = context.Amount,
                AmountTitleId = context.AmountTitleId,
                TransactionTypeTitleId = context.TransactionTypeTitleId,
                ReferenceNumber = context.ReferenceNumber ?? string.Empty,
                ReferenceType = context.ReferenceType,
                ReferenceVMs = DataHelper.GetReferenceVMs(),
                IsShowAdjustAmount = true,
                IsShowCustomerName = true,
                CustomerName = "David",
                FunctionButtons = new List<SelectButton>()
                {
                    new SelectButton()
                    {
                        Title = StringIds.STRING_NOTES_DETAILS,
                        idImage = IconIds.VECTOR_NOTE,
                        iCommand = GlobalResource.NOTE_BUTTON
                    },
                    new SelectButton()
                    {
                        Title = StringIds.STRING_CUSTOMER_ID,
                        idImage = IconIds.VECTOR_CUSTOMER_DETAILS_GRAY_BG,
                        iCommand = GlobalResource.PREAUTH_ID_PHOTO_BUTTON
                    },
                    new SelectButton()
                    {
                        Title = StringIds.STRING_REFERENCE_DETAILS,
                        idImage = IconIds.VECTOR_PRE_AUTH_REFERENCES,
                        iCommand = GlobalResource.REFERENCE_BUTTON
                    }
                }
            };

            if (context.FunctionType == FunctionType.Refund)
            {
                dlgData.FunctionButtons.Add(new SelectButton()
                {
                    Title = StringIds.STRING_REFUND_REASON,
                    idImage = IconIds.VECTOR_REFUND_REASON,
                    iCommand = GlobalResource.REFUND_REASON_BUTTON
                });
            }

            DialogBuilder.Show(IPayDialog.CUSTOMER_DETAILS_MENU_DIALOG, StringIds.STRING_CUSTOMER_DETAILS, (iResult, args) =>
            {
                //CustomerDetailsMenuDialog
            }, true, false, dlgData);
#endif
        }

        void ShowTenderOptionsDialog()
        {
#if false
            TenderOptionsDlgData dlgData = new TenderOptionsDlgData();
            dlgData.TopTitleId = StringIds.STRING_TENDER_OPTIONS;
            //row1
            dlgData.TenderOptionsItems.Add(new TenderOptionsViewModel()
            {
                TypeImageResId = IconIds.VECTOR_VISA_BG,
                ItemName = StringIds.STRING_CARDTYPE_VISA,
                FeeNotification = Localize.GetString(StringIds.STRING_NO_FEE),
                IsShowEyeBtn = false,
                CommandId = GlobalResource.VISA_BUTTON
            });

            dlgData.TenderOptionsItems.Add(new TenderOptionsViewModel()
            {
                TypeImageResId = IconIds.VECTOR_MASTER_CARD_BG_WITH_TEXT,
                ItemName = StringIds.STRING_CARDTYPE_MASTERCARD,
                FeeNotification = Localize.GetString(StringIds.STRING_NO_FEE),
                IsShowEyeBtn = false,
                CommandId = GlobalResource.MASTER_CARD_BUTTON
            });

            //row2
            dlgData.TenderOptionsItems.Add(new TenderOptionsViewModel()
            {
                TypeImageResId = IconIds.VECTOR_AMERICAN_EXPRESS_BG,
                ItemName = StringIds.STRING_AMERICAN,
                FeeNotification = "1.85%",
                IsShowEyeBtn = false,
                CommandId = GlobalResource.AMERICAN_BUTTON
            });


            dlgData.TenderOptionsItems.Add(new TenderOptionsViewModel()
            {
                TypeImageResId = IconIds.VECTOR_JBC_SQUARE_BACKGROUND,
                ItemName = StringIds.STRING_CARDTYPE_JCB,
                FeeNotification = "1.75%",
                IsShowEyeBtn = false,
                CommandId = GlobalResource.JCB_BUTTON
            });

            //row3
            dlgData.TenderOptionsItems.Add(new TenderOptionsViewModel()
            {
                TypeImageResId = IconIds.VECTOR_DINERS_SQUARE_BG,
                ItemName = StringIds.STRING_CARDTYPE_DINERS,
                FeeNotification = Localize.GetString(StringIds.STRING_VIEW_FEES),
                IsShowEyeBtn = true,
                CommandId = GlobalResource.DINERS_BUTTON
            });


            dlgData.TenderOptionsItems.Add(new TenderOptionsViewModel()
            {
                TypeImageResId = IconIds.VECTOR_EFT_POS_BG,
                ItemName = StringIds.STRING_EFTPOS,
                FeeNotification = Localize.GetString(StringIds.STRING_VIEW_FEES),
                IsShowEyeBtn = true,
                CommandId = GlobalResource.EFTPOS_BUTTON
            });

            //row4
            dlgData.TenderOptionsItems.Add(new TenderOptionsViewModel()
            {
                TypeImageResId = IconIds.VECTOR_WECHAT_ICON_TEXT_BG,
                ItemName = StringIds.STRING_WECHAT,
                FeeNotification = Localize.GetString(StringIds.STRING_NO_FEE),
                IsShowEyeBtn = true,
                CommandId = GlobalResource.WECHAT_BUTTON
            });

            dlgData.TenderOptionsItems.Add(new TenderOptionsViewModel()
            {
                TypeImageResId = IconIds.VECTOR_ALIPAY_ICON_TEXT_BG,
                ItemName = StringIds.STRING_ALIPAY,
                FeeNotification = Localize.GetString(StringIds.STRING_NO_FEE),
                IsShowEyeBtn = true,
                CommandId = GlobalResource.ALIPAY_BUTTON
            });

            //row5
            dlgData.TenderOptionsItems.Add(new TenderOptionsViewModel()
            {
                TypeImageResId = IconIds.VECTOR_REWARDS,
                ItemName = StringIds.STRING_REWARDS,
                FeeNotification = Localize.GetString(StringIds.STRING_VIEW_FEES),
                IsShowEyeBtn = true,
                CommandId = GlobalResource.REWARDS_BUTTON
            });

            dlgData.TenderOptionsItems.Add(new TenderOptionsViewModel()
            {
                TypeImageResId = IconIds.VECTOR_CENTRA_PAY_ICON_TEXT_BG,
                ItemName = StringIds.STRING_CENTRAPAY,
                FeeNotification = Localize.GetString(StringIds.STRING_VIEW_FEES),
                IsShowEyeBtn = true,
                CommandId = GlobalResource.CENTRAL_PAY_BUTTON
            });

            //row6
            dlgData.TenderOptionsItems.Add(new TenderOptionsViewModel()
            {
                TypeImageResId = IconIds.VECTOR_BNPL_BG,
                ItemName = StringIds.STRING_BNPL,
                FeeNotification = Localize.GetString(StringIds.STRING_VIEW_FEES),
                IsShowEyeBtn = true,
                CommandId = GlobalResource.BNPL_BUTTON
            });

            dlgData.TenderOptionsItems.Add(new TenderOptionsViewModel()
            {
                TypeImageResId = IconIds.VECTOR_CRYPTO_BG,
                ItemName = StringIds.STRING_CRYPTO,
                FeeNotification = Localize.GetString(StringIds.STRING_VIEW_FEES),
                IsShowEyeBtn = true,
                CommandId = GlobalResource.CRYPTO_BUTTON
            });

            string headerTitle = string.Format(StringIds.STRING_TENDER_NUMBER_OPTION.GetString(), 5);

            DialogBuilder.Show(IPayDialog.TENDER_OPTIONS_DIALOG, headerTitle, (iResult, args) =>
            {
                //TenderOptionsDialog
            }, true, false, dlgData);
#endif
        }

        void ShowEnterUserPasscodeDialog()
        {
#if true
            DialogBuilder.Show(IPayDialog.ENTER_ACCESS_CODE_TO_PROCESS_DIALOG, StringIds.STRING_ACCESSCODE, (iResult, args) =>
            {
                //if (iResult == GlobalResource.DONE_BUTTON)
                //{
                //    enteredPassCode = args?.GetDataOfIndex<string>(0);
                //}

            }, true, false, new UserDlgData()
            {
                GuestIcon = "trisha_barnett.png",
                GuestName = "Trisha Barnett",
                InputTitle = StringIds.STRING_ENTER_ACCESS_PASSCODE,
            });
#endif
        }

        void ShowLogonDialog(DialogCase dialogCase)
        {
#if true
            var pLogonData = new LogonDlgData()
            {
                InitData = new InitLogonModel()
                {
                    fLogonPasscode = true,
                    fAutoLogin = false,
                    User = new User() { lszPicture = "trisha_barnett.png" }
                },
                IsShowIDField = false,
                IsShowLoginModeButtons = false,
                UserNameLabel = StringIds.STRING_ADMINISTRATOR,
                PasswordLabel = StringIds.STRING_ADMINISTRATOR_CODE,
                CorrectPasscode = "1234"
            };

            switch(dialogCase)
            {
                case DialogCase.CASE1:
                    pLogonData.IsShowLoginModeButtons = true;
                    break;
                case DialogCase.CASE2:
                    pLogonData.IsShowLoginModeButtons = false;
                    break;
                case DialogCase.CASE3:
                    pLogonData.IsShowLoginModeButtons = false;
                    break;

            }

            DialogBuilder.Show(IPayDialog.LOGON_DIALOG, StringIds.STRING_ACCESSCODE, null, true, false, pLogonData, false);
#endif
        }

        private SelFncDlgData CreatePaymentMethodOptions()
        {
            return null;
#if false
            return new SelFncDlgData()
            {
                iPage = 0,
                iMaxPage = 4,
                iMinPage = 1,
                pIdProcessor = 0,
                fShowLogout = false,
                fGrid = false,
                fModeDisplay = false,
                pIdSecurityUser = 0,
                FunctionButtons = new List<SelectButton>()
                {
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_SPLIT_PAY,
                        Title = StringIds.STRING_SPLIT_PAY,
                        idImage = IconIds.VECTOR_MENU_SPLIT_PAY,
                        IdProcessor = 0,
                        iCommand = GlobalResource.SPLIT_PAY_BUTTON
                    },
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_SHARE_PAY,
                        Title = StringIds.STRING_SHARE_PAY,
                        idImage = IconIds.VECTOR_MENU_MY_SHARE,
                        IdProcessor = 0,
                        iCommand = GlobalResource.MY_SHARE_BUTTON
                    },
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_MULTI_TENDER,
                        Title = StringIds.STRING_MULTI_TENDER,
                        idImage = IconIds.VECTOR_MENU_MULTI_TENDER,
                        IdProcessor = 0,
                        iCommand = GlobalResource.MULTI_TENDER_BUTTON
                    },
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_CARD_MANUAL_ENTRY,
                        Title = StringIds.STRING_CARD_MANUAL_ENTRY,
                        idImage = IconIds.VECTOR_MANUAL_CARD,
                        IdProcessor = 0,
                        iCommand = GlobalResource.MANUAL_BUTTON
                    },
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_SOFTPOS,
                        Title = StringIds.STRING_SOFTPOS,
                        idImage = IconIds.VECTOR_MOBILE,
                        IdProcessor = 0,
                        iCommand = GlobalResource.SOFTPOS_BUTTON
                    },
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_ECOMMERCE,
                        Title = StringIds.STRING_ECOMMERCE,
                        idImage = IconIds.VECTOR_ECOMMERCE_PAYMENTS,
                        IdProcessor = 0,
                        iCommand = GlobalResource.ECOMMERCE_BUTTON
                    }
                }
            };
#endif
        }

        void ShowPaymentOptions()
        {

            var paymentMethodOptions = CreatePaymentMethodOptions();

            DialogBuilder.Show(IShellDialog.MENU_DIALOG, StringIds.STRING_PAYMENT_OPTIONS, (iResult, args) =>
            {

            }, true, false, paymentMethodOptions);
        }

        void ShowGiftMessage(DialogCase dialogCase)
        {
#if true
            var titleId = StringIds.STRING_GIFT_CARD;
            long lBalance = 13800;

            switch (dialogCase)
            {
                case DialogCase.CASE1:
                    bool hasGatewayMessage = true;
                    string unknownMessage = Localize.GetString(StringIds.STRING_GATEWAY_ERR_GETTINGRESPONSE);
                    ApplicationBaseFlow.CustomStringMessageBox(true, titleId, unknownMessage, hasGatewayMessage, GlobalResource.MB_OK, GlobalResource.MB_ICONWARNING, isShowBackBtn: false);
                    break;
                case DialogCase.CASE2:
                    string declinedMessage = Localize.GetString(StringIds.STRING_DECLINED);
                    ApplicationBaseFlow.CustomStringMessageBox(true, titleId, declinedMessage, true, GlobalResource.MB_OK, GlobalResource.MB_ICONDECLINED_BMP, isShowBackBtn: false);
                    break;

                case DialogCase.CASE3:
                    ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_TRANSACTION, StringIds.STRING_PROCESSORNOTFOUND, false, GlobalResource.MB_OK, GlobalResource.MB_ICONDECLINED_BMP);
                    break;
                case DialogCase.CASE4:
                    ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_GIFT_CARD_BALANCE, StringIds.STRING_APPROVED, false,
                     GlobalResource.MB_OK, GlobalResource.MB_ICONAPPROVAL_BMP, subMsg: lBalance.ToFormatLocalCurrencyAmount(),
                     fSubActualText: true, aboveMsg: StringIds.STRING_GIFT_CARD_BALANCE);
                    break;
            }
#endif
        }

        //end function
    }
}