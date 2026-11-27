using CloudBanking.BaseControl;
using CloudBanking.Common;
using CloudBanking.Entities;
using CloudBanking.Flow.Base;
using CloudBanking.Language;
using CloudBanking.ShellContainers;
using CloudBanking.ShellModels;
using CloudBanking.Utilities;
using Java.Util;
using Org.BouncyCastle.Asn1.X500;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Text;
using static CloudBanking.Utilities.UtilEnum;
using Command = CloudBanking.Flow.Base.Command;

namespace CloudBanking.UITestApp
{
    public partial class TestActivity : BaseActivity
    {
        void ShowMessageDialogInvalidAmount(DialogCase caseDialog)
        {
            //MessageDialog
#if false
            var lMinAmount = 2000;
            var lMaxAmount = 100000;
            var msg = $"{Localize.GetString(StringIds.STRING_REQUIRED_AMOUNT_RANGE_COLON).ToUpperInvariant()}\n {lMinAmount.ToFormatLocalCurrencyAmount()} - {lMaxAmount.ToFormatLocalCurrencyAmount()}";

            ApplicationBaseFlow applicationBaseFlow = new ApplicationBaseFlow();

            switch (caseDialog)
            {
                case CaseDialog.CASE1:
                    applicationBaseFlow.ErrorMessage(StringIds.STRING_ERROR, Localize.GetString(StringIds.STRING_INVALID_AMOUNT), msg, GlobalResource.MB_RETRYCANCEL);
                    break;
            }
#endif
        }

        void ShowMessageDialogVoidTransaction()
        {
#if true
            var mainResult = StringIds.STRING_APPROVED.GetString();
            var fCustomerPrint = true;
            long lamount = 15000;

            var secondaryRes = Localize.GetString(fCustomerPrint ? StringIds.STRING_PRINTCUSTOMERRECEIPT : StringIds.STRING_PRINTMERCHANTRECEIPT);

            ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_VOID_TITLE, mainResult, false,
                GlobalResource.MB_OKCANCEL, GlobalResource.MB_ICONAPPROVAL_BMP,
                subMsg: secondaryRes,
                strSubMessageColor: GlobalConstants.STRING_PRIMARY_COLOR,
                aboveMsg: StringIds.STRING_VOIDTRANSACTION,
                isShowBackBtn: false,
                //subMsg: lamount > 0 ? lamount.ToFormatLocalCurrencyAmount() : string.Empty,
                textLeftButton: StringIds.STRING_NO_RECEIPT,
                textRightButton: StringIds.STRING_PRINT_RECEIPT);
#endif
        }

        void ShowMessageDialogGiftCardBalance()
        {
#if false

            var mainTitle = StringIds.STRING_BALANCE_ENQUIRY;
            var mainResult = string.Empty;
            mainResult = StringIds.STRING_APPROVED.GetUpperCaseString();
            var lBalance = 38000;
            var fCustomerPrint = true;

            var secondaryRes = fCustomerPrint ? StringIds.STRING_PRINTCUSTOMERRECEIPT : StringIds.STRING_PRINTMERCHANTRECEIPT;

            ApplicationBaseFlow.CustomStringMessageBox(true, mainTitle, mainResult, false,
                GlobalResource.MB_OKCANCEL, GlobalResource.MB_ICONAPPROVAL_BMP,
                aboveMsg: mainTitle,
                subMsg: Localize.GetString(secondaryRes).ToUpperInvariant(), fSubActualText: false,
                strSubMessageColor: GlobalConstants.STRING_APPROVAL_COLOR,
                thirdbMsg: lBalance > 0 ? lBalance.ToFormatLocalCurrencyAmount() : string.Empty, fThirdActualText: false,
                thirdbMsgColor: GlobalConstants.STRING_APPROVAL_COLOR,
                iThirdMessageTextSize: 100,
                textLeftButton: StringIds.STRING_NO_RECEIPT,
                textRightButton: StringIds.STRING_PRINT_RECEIPT);
#endif
        }

        void ShowMessageDialogGiftCardSale()
        {
#if false

            var mainResult = StringIds.STRING_APPROVED.GetUpperCaseString();
            var fCustomerPrint = true;
            var mainTitle = StringIds.STRING_GIFT_CARD_SALE;
            var lamount = 38000;

            var secondaryRes = fCustomerPrint ? StringIds.STRING_PRINTCUSTOMERRECEIPT : StringIds.STRING_PRINTMERCHANTRECEIPT;

            ApplicationBaseFlow.CustomStringMessageBox(true, mainTitle, mainResult, false,
                GlobalResource.MB_OKCANCEL, GlobalResource.MB_ICONAPPROVAL_BMP,
                aboveMsg: mainTitle,
                subMsg: Localize.GetString(secondaryRes).ToUpperInvariant(), fSubActualText: false,
                strSubMessageColor: GlobalConstants.STRING_APPROVAL_COLOR,
                thirdbMsg: lamount > 0 ? lamount.ToFormatLocalCurrencyAmount() : string.Empty, fThirdActualText: false,
                thirdbMsgColor: GlobalConstants.STRING_APPROVAL_COLOR,
                iThirdMessageTextSize: 100,
                isShowBackBtn: false,
                textLeftButton: StringIds.STRING_NO_RECEIPT,
                textRightButton: StringIds.STRING_PRINT_RECEIPT);
#endif
        }

        void ShowMessageDialogGiftRedeem()
        {
#if false

            var lTotalAmount = 38000;
            var fCustomerPrint = true;
            var mainResult = StringIds.STRING_APPROVED.GetUpperCaseString();

            var secondaryRes = fCustomerPrint ? StringIds.STRING_PRINTCUSTOMERRECEIPT : StringIds.STRING_PRINTMERCHANTRECEIPT;

            ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_GIFT_REDEEM, mainResult, false,
                GlobalResource.MB_OKCANCEL, GlobalResource.MB_ICONAPPROVAL_BMP,
                aboveMsg: StringIds.STRING_GIFT_REDEEM,
                subMsg: Localize.GetString(secondaryRes).ToUpperInvariant(), fSubActualText: false,
                strSubMessageColor: GlobalConstants.STRING_APPROVAL_COLOR,
                thirdbMsg: lTotalAmount > 0 ? lTotalAmount.ToFormatLocalCurrencyAmount() : string.Empty, fThirdActualText: false,
                thirdbMsgColor: GlobalConstants.STRING_APPROVAL_COLOR,
                iThirdMessageTextSize: 100,
                isShowBackBtn: false,
                textLeftButton: StringIds.STRING_NO_RECEIPT,
                textRightButton: StringIds.STRING_PRINT_RECEIPT);
#endif
        }

        void ShowMiniDonationEnterAmountDialog()
        {
#if false
            DialogBuilder.Show(IPayDialog.MINI_DONATION_ENTER_AMOUNT_DIALOG, null, (iDialogResult, args) =>
            {
                
            }, true, false,  null);
#endif
        }

        void ShowEnterPlainTextPinDialog()
        {
#if true
            EnterPlainTextPinDlgData dlgData = new EnterPlainTextPinDlgData();
            TrasactionCase trasactionCase = TrasactionCase.GiftCard;

            dlgData.Amount = 13800;

            switch (trasactionCase)
            {
                case TrasactionCase.GiftCard:
                    dlgData.SubHeaderTitleId = StringIds.STRING_AMOUNT;
                    dlgData.EntryPinTitleId = StringIds.STRING_ENTER_PIN;
                    dlgData.RightButtonTextId = StringIds.STRING_ENTER;
                    break;
            }


            DialogBuilder.Show(IPayDialog.PLAIN_TEXT_ENTER_PIN_DIALOG, StringIds.STRING_ENTER_PIN, (result, args) =>
            {
                //EnterPlainTextPinDialog
            }, true, false, dlgData);
#endif
        }

        void ShowSoftKeyboardInputDialog()
        {
#if false
            DialogBuilder.Show(IPayDialog.SOFT_KEYBOARD_INPUT_DIALOG, StringIds.STRING_WALLETID, (result, args) =>
            {
                //SoftKeyboardInputDialog
            }, true, false, StringIds.STRING_CARD_DATA);
#endif
        }

        void ShowManualEntryCardNumberDialog()
        {
#if false
            var entryDlgData = new EntryCardNumberDlgData();

            entryDlgData.fShowExpiry = true;

            entryDlgData.fNonCreditCards = false;

            entryDlgData.fOffline = false;

            entryDlgData.fShowTokenFlag = false;

            entryDlgData.szPAN = "1234";

            entryDlgData.fShowBackButton = true;

            entryDlgData.fAnyProcessorsUsingTokens = false;

            entryDlgData.fAlphaNumKeyboard = false;

            entryDlgData.fValidating = false;

            entryDlgData.iMinLength = 11;

            DialogBuilder.Show(IPayDialog.MANUAL_PAY_ENTRY_CARD_NUMBER_DIALOG, StringIds.STRING_CARD_MANUAL_ENTRY, (iResult, args) =>
            {
                //EntryCardNumberDialog
            }, true, false, entryDlgData);
#endif
        }

        void ShowEzipayTransactions()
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
                        Value = Command.FLOWCOMMAND_GIFT_CARD_SALE,
                    },
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_VOUCHER_SALE,
                        idImage = IconIds.VECTOR_GIFT_CARD,
                        iCommand = GlobalResource.SELECT_BUTTON,
                        Value = Command.FLOWCOMMAND_GIFT_VOUCHER_SALE,
                    },
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_GIFT_CARD_BALANCE_ENQUIRY,
                        idImage = IconIds.VECTOR_GIFT_CARD,
                        iCommand = GlobalResource.SELECT_BUTTON,
                        Value = Command.FLOWCOMMAND_GIFT_CARD_BALANCE_ENQUIRY,
                    },
                    new SelectButton()
                    {
                        iCommandLang =   StringIds.STRING_GS_WALLET_DIGITAL_PURCHASE,
                        iCommand = GlobalResource.SELECT_BUTTON,
                        idImage = IconIds.VECTOR_GIFT_CARD,
                        Value = Command.FLOWCOMMAND_GIFT_DIGITAL_PURCHASE,
                    },
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_RESERVE_FUNDS,
                        iCommand = GlobalResource.SELECT_BUTTON,
                        idImage = IconIds.ICON_RESERVE_FUNDS,
                        Value = Command.FLOWCOMMAND_GIFT_PREAUTH,
                    },
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_REDEEM_FUNDS,
                        iCommand = GlobalResource.SELECT_BUTTON,
                        idImage = IconIds.ICON_REDEEM_FUNDS,
                        Value = Command.FLOWCOMMAND_EZIPAY_PREAUTH_COMPLETE,
                    },
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_MANAGER,
                        iCommand = GlobalResource.SELECT_BUTTON,
                        idImage = IconIds.ICON_EPAY_MANAGER,
                        Value = Command.FLOWCOMMAND_EZIPAY_MANAGER,
                    },
                }
            };

            DialogBuilder.Show(IPayDialog.MENU_DIALOG, StringIds.STRING_TRANSACTION, (iResult, args) =>
            {


            }, true, false, selectFuncDialogDta);
#endif
        }

        void ShowEzipayManagers()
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
                strListTitle = StringIds.STRING_MANAGER_OPTIONS,
                FunctionButtons = new List<SelectButton>()
                {
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_LOGON_RESET,
                        idImage = IconIds.VECTOR_LOGON,
                        iCommand = GlobalResource.SELECT_BUTTON,
                        Value = Command.FLOWCOMMAND_GIFT_LOGON,
                    },
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_SETTLEMENT_INQUIRY,
                        idImage = IconIds.VECTOR_SETTLEMENT,
                        iCommand = GlobalResource.SELECT_BUTTON,
                        Value = Command.FLOWCOMMAND_GIFT_SETTLEMENT,
                    },
                    new SelectButton()
                    {
                        iCommandLang = StringIds.STRING_VOID_TRANSACTION,
                        idImage = IconIds.ICON_VOID_TRANSACTION,
                        iCommand = GlobalResource.SELECT_BUTTON,
                        Value = Command.FLOWCOMMAND_GIFT_MANUAL_CANCEL,
                    },
                    new SelectButton()
                    {
                        iCommandLang =   StringIds.STRING_SETUP,
                        iCommand = GlobalResource.SELECT_BUTTON,
                        idImage = IconIds.VECTOR_SETUP,
                        Value = Command.FLOWCOMMAND_GIFT_ADMIN_SETUP,
                    }
                }
            };

            DialogBuilder.Show(IPayDialog.MENU_DIALOG, StringIds.STRING_TRANSACTION, (iResult, args) =>
            {
              

            }, true, false, selectFuncDialogDta);
#endif
        }

        void ShowSelectProcessorDialog()
        {
#if true
            List<GenericType> _processorIdList = new List<GenericType>();

            _processorIdList.Add(new GenericType
            {
                Id = 1,
                iType = 1,
                lszText = "Payplus Processor",
                Icon = IconIds.VECTOR_PROCESSOR
            });

            _processorIdList.Add(new GenericType
            {
                Id = 1,
                iType = 1,
                lszText = "Payplus Processor",
                Icon = IconIds.VECTOR_PROCESSOR
            });

            _processorIdList.Add(new GenericType
            {
                Id = 1,
                iType = 1,
                lszText = "Payplus Processor",
                Icon = IconIds.VECTOR_PROCESSOR
            });

            _processorIdList.Add(new GenericType
            {
                Id = 1,
                iType = 1,
                lszText = "Payplus Processor",
                Icon = IconIds.VECTOR_PROCESSOR
            });

            var result = DialogBuilder.Show(IShellDialog.SELECT_PROCESSOR_DIALOG, StringIds.STRING_SELECTPROCESSOR, (iResult, args) =>
            {

                //SelectProcessorDialog
            }, true, false, _processorIdList);
#endif
        }

        void ShowRemoveSurchargeDialog()
        {
#if true
            SurchargeConfirmationDlgData dlgSurchargeConfirmData = new SurchargeConfirmationDlgData();

            dlgSurchargeConfirmData.pInitProcessData = new ShellInitProcessData() 
            { 
                lPurchaseSurchargeFee = 6800,
                lCashOutSurchargeFee = 3000,
                lCashOutFee = 7800
            };

            dlgSurchargeConfirmData.iCardType = CARDTYPE.CARD_AMEX;

            dlgSurchargeConfirmData.wszCurrencyCode = "USD";

            dlgSurchargeConfirmData.iAccountTypeCode = AccountType.ACCOUNT_TYPE_UNKNOWN;

            dlgSurchargeConfirmData.szCardHolderName = "Mr. Smith";

            dlgSurchargeConfirmData.szCardNumber = "*****8765";

            dlgSurchargeConfirmData.fCTLS = false;

            var ret = DialogBuilder.Show(IShellDialog.REMOVE_SURCHARGE_DIALOG, StringIds.STRING_REMOVE_SURCHARGE, (iResult, args) =>
            {
              
            }, true, false, dlgSurchargeConfirmData);
#endif
        }

        void ShowAddCustomerDialog()
        {
#if false
            DialogBuilder.ShowSubFlowDialog(IPayDialog.ADD_CUSTOMER_DIALOG,
                                StringIds.STRING_NEW_CUSTOMER,
                                (result, args) =>
                                {

                                });
#endif
        }

        void ShowSelectCustomerDialog()
        {
#if false

            List<Customer> customerList = new List<Customer>();

            customerList.Add(new Customer()
            {
                FirstName = "Bob",
                LastName = "Smith"
            });

            customerList.Add(new Customer()
            {
                FirstName = "Bob",
                LastName = "Smith"
            });

            customerList.Add(new Customer()
            {
                FirstName = "Bob",
                LastName = "Smith"
            });

            customerList.Add(new Customer()
            {
                FirstName = "Bob",
                LastName = "Smith"
            });


            var dlgData = new SelectCustomerDlgData()
            {
                ListCustomers = customerList,
                strListTitle = StringIds.STRING_RECENTLY_ADDED
            };

            DialogBuilder.ShowSubFlowDialog(IPayDialog.SELECT_CUSTOMER_DIALOG,
                StringIds.STRING_CUSTOMER,
                (result, args) =>
                {

                }, dlgData);
#endif

        }

        void ShowReviewCustomerDialog()
        {
#if false
            var customer = new Customer();
            customer.FirstName = "Bob";
            customer.LastName = "Smith";
            customer.Email = "bob@gmail.com";
            customer.PhoneNumber = "1234567890";
            customer.Address = "456 Landy street";
            customer.Birthday = DateTime.Now;
            customer.CreatedAt = DateTime.Now;

            DialogBuilder.ShowSubFlowDialog(IPayDialog.REVIEW_CUSTOMER_DIALOG,
                                    StringIds.STRING_CUSTOMER,
                                    (result, args) =>
                                    {

                                    }, customer);
#endif
        }

        void ShowAddNoteDialog()
        {
#if false

            var addNoteDlgData = new AddNoteDlgData()
            {
                CurrentNote = "Please note here!",
                Amount = 13800
            };

            DialogBuilder.ShowSubFlowDialog(IPayDialog.ADD_NOTE_DIALOG,
                StringIds.STRING_ADD_NOTE,
                (result, args) =>
                {

                }, addNoteDlgData);
#endif
        }

        void ShowSendReceiptCustomerDialog()
        {
#if false
            var customer = new Customer();
            customer.FirstName = "Bob";
            customer.LastName = "Smith";
            customer.Email = "bob@gmail.com";
            customer.PhoneNumber = "1234567890";
            customer.Address = "456 Landy street";
            customer.Birthday = DateTime.Now;
            customer.CreatedAt = DateTime.Now;

            DialogBuilder.Show(IPayDialog.SEND_RECEIPT_CUSTOMER_DIALOG, StringIds.STRING_RECEIPT, (iResult, args) =>
            {
               
            }, true, false, customer);
#endif
        }

        void ShowReprintMessageBox01()
        {
            ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_REPRINT_TITLE, (false) ? StringIds.STRING_REPRINTED_SUCCESSFULLY_UPCASE : StringIds.STRING_REPORT_PRINTED_FAILED, false, GlobalResource.MB_OK, (false) ? GlobalResource.MB_ICONAPPROVAL_BMP : GlobalResource.MB_ICONDECLINED_BMP, aboveMsg: StringIds.STRING_REPRINT_RECEIPT);
        }

        void ShowReprintMessageBox02()
        {
            ApplicationBaseFlow.CustomStringMessageBox(true, StringIds.STRING_REPRINT_TITLE, (true) ? StringIds.STRING_REPRINTED_SUCCESSFULLY_UPCASE : StringIds.STRING_REPORT_PRINTED_FAILED, false, GlobalResource.MB_OK, (true) ? GlobalResource.MB_ICONAPPROVAL_BMP : GlobalResource.MB_ICONDECLINED_BMP, aboveMsg: StringIds.STRING_REPRINT_RECEIPT);
        }

        void ShowCommonSplitPayDialog()
        {
#if false
            ApplicationBaseFlow.GlobalInitProcessData = new InitProcessData();

            ApplicationBaseFlow.GlobalInitProcessData.iFunctionButton = GlobalResource.FNC_SALE_BUTTON;

            ApplicationBaseFlow.GlobalInitProcessData.SplitPayModel = new SplitModel()
            {
                TotalAmount = 10000,
            };
            ApplicationBaseFlow.GlobalInitProcessData.SplitPayModel.Items = new List<SplitItem>();
            ApplicationBaseFlow.GlobalInitProcessData.SplitPayModel.Items.Add(new SplitItem() 
            { 
                Id=1, 
                Amount=3000, 
                SplitId="1", 
                CardType = "Visa", 
                CustomerDetailsData = new CustomerDetailsData(),
                GuestName="David",
                GuestNumber=4,
                IsAdjusted=false,
                IsCustomerDetailsInitialized=false,
                IsMultipleTender=false,
                IsPaid=false,
                PosTicketId="1",
                Reference="4324",
                ReferenceType=3,
                TransactionNote="no action",
                PayItems=new List<PayItem>()
                {
                    new PayItem(){Amount = 1000, AuthCode="1234", CardHolderName="David Smith", CardNumber="1234"}
                }
            });

            GlobalData.CurrentNote = "Please turn on the app";

            DialogBuilder.Show(IPayDialog.COMMON_SPLIT_PAY_DIALOG, StringIds.STRING_SPLIT_PAY, (iResult, args) =>
            {
                if (iResult == GlobalResource.OK_BUTTON || iResult == GlobalResource.SELECT_BUTTON || iResult == GlobalResource.ADJUST_BUTTON || iResult == GlobalResource.MENU_BUTTON || iResult == GlobalResource.INFO_BUTTON)
                {
                }
            }, true, false, ApplicationBaseFlow.GlobalInitProcessData, SubFlow.Standalone);
#endif
        }

        void ShowSelectPaymentModeDialog()
        {
            string paymentModeName = "";
            uint paymentModeId = 0;
            uint merchantId = 1;

            List<PaymentMode> paymentModes = new List<PaymentMode>();

            PaymentMode standalone = new PaymentMode();
            standalone.IdParent = 0;
            standalone.Id = paymentModeId++;
            standalone.fPreCashOutFee = true;
            standalone.lszIcon = IconIds.VECTOR_STANDALONE_PAY;
            standalone.Title = "Standalone Payments";
            standalone.Sort = 0;
            standalone.Level = 0;
            standalone.MerchantId = merchantId;
            standalone.Enable = true;
            standalone.SubLevel = true;
            standalone.Security = false;
            standalone.Default = true;
            standalone.ModeOptions = new PaymentModeOption();
            standalone.FNCFlows = FNCFlows.StandalonePay;
            paymentModes.Add(standalone);

            PaymentMode posintegration = new PaymentMode();
            posintegration.IdParent = 0;
            posintegration.Id = paymentModeId++;
            posintegration.fPreCashOutFee = true;
            posintegration.lszIcon = IconIds.VECTOR_INTERGRATED_PAYMENTS;
            posintegration.Title = "Integrated Payments";
            posintegration.Sort = 0;
            posintegration.Level = 0;
            posintegration.MerchantId = merchantId;
            posintegration.Enable = true;
            posintegration.SubLevel = true;
            posintegration.Security = false;
            posintegration.Default = false;
            posintegration.ModeOptions = new PaymentModeOption();
            posintegration.FNCFlows = FNCFlows.ECRPay;
            paymentModes.Add(posintegration);

            PaymentMode ticketPay = new PaymentMode();
            ticketPay.IdParent = 0;
            ticketPay.Id = paymentModeId++;
            ticketPay.lszIcon = IconIds.VECTOR_TICKET_PAY;
            ticketPay.Title = "Ticket Pay";
            ticketPay.Sort = 0;
            ticketPay.Level = 0;
            ticketPay.MerchantId = merchantId;
            ticketPay.Enable = true;
            ticketPay.SubLevel = true;
            ticketPay.Security = false;
            ticketPay.Default = false;
            paymentModes.Add(ticketPay);

            PaymentMode tablePay = new PaymentMode();
            tablePay.IdParent = ticketPay.Id;
            tablePay.Id = paymentModeId++;
            tablePay.fPreCashOutFee = true;
            tablePay.lszIcon = IconIds.VECTOR_TABLE_PAY;
            tablePay.Title = "Table Pay";
            tablePay.Sort = 0;
            tablePay.Level = 0;
            tablePay.MerchantId = merchantId;
            tablePay.Enable = true;
            tablePay.SubLevel = true;
            tablePay.Security = false;
            tablePay.Default = false;
            tablePay.ModeOptions = new PaymentModeOption();
            tablePay.FNCFlows = FNCFlows.PayAtTable;
            paymentModes.Add(tablePay);

            PaymentMode openTab = new PaymentMode();
            openTab.IdParent = ticketPay.Id;
            openTab.Id = paymentModeId++;
            openTab.fPreCashOutFee = true;
            openTab.lszIcon = IconIds.VECTOR_OPEN_TAB;
            openTab.Title = "Open Tab";
            openTab.Sort = 0;
            openTab.Level = 0;
            openTab.MerchantId = merchantId;
            openTab.Enable = true;
            openTab.SubLevel = true;
            openTab.Security = false;
            openTab.Default = false;
            openTab.ModeOptions = new PaymentModeOption();
            paymentModes.Add(openTab);

            PaymentMode roomAccounts = new PaymentMode();
            roomAccounts.IdParent = ticketPay.Id;
            roomAccounts.Id = paymentModeId++;
            roomAccounts.fPreCashOutFee = true;
            roomAccounts.lszIcon = IconIds.VECTOR_ROOM_ACCOUNT;
            roomAccounts.Title = "Room Account";
            roomAccounts.Sort = 0;
            roomAccounts.Level = 0;
            roomAccounts.MerchantId = merchantId;
            roomAccounts.Enable = true;
            roomAccounts.SubLevel = true;
            roomAccounts.Security = false;
            roomAccounts.Default = false;
            roomAccounts.ModeOptions = new PaymentModeOption();
            paymentModes.Add(roomAccounts);


            DialogBuilder.Show(IPayDialog.SELECT_PAYMENT_MODE_DIALOG, StringIds.STRING_PAYMENT_MODES, (result, args) =>
            {

            }, true, false, paymentModes, paymentModeName);
        }

        private void AddGiftCardAction(SelFncDlgData dialogData, int flowCommand, string title)
        {
            dialogData.FunctionButtons.Add(new SelectButton
            {
                iCommand = flowCommand,
                iCommandLang = title,
                Title = title,
                idImage = IconIds.VECTOR_GIFT_CARD,
                IdProcessor = 0
            });
        }

        void ShowGiftCardActionOptions()
        {
#if false
            var dialogData = new SelFncDlgData
            {
                iPage = 1,
                iMinPage = 1,
                iMaxPage = 1,
                pIdProcessor = 0,
                pIdSecurityUser = 0,
                fShowLogout = false,
                fGrid = false,
                strListTitle = string.Empty,
                fShowBackBtn = true,
                fShowLeftMenuBtn = false,
                fShowTopListArea = false,
                fShowTopHeaderTitle = false
            };

            AddGiftCardAction(dialogData, Command.FLOWCOMMAND_GIFT_RECHARGE, StringIds.STRING_GIFT_CARD_RECHARGE);
            AddGiftCardAction(dialogData, Command.FLOWCOMMAND_GIFT_ACTIVATE_RECHARGE, StringIds.STRING_GIFT_CARD_ACTIVATE_RECHARGE);
            AddGiftCardAction(dialogData, Command.FLOWCOMMAND_GIFT_TRANSFER, StringIds.STRING_GIFT_CARD_TRANSFER);
            AddGiftCardAction(dialogData, Command.FLOWCOMMAND_GIFT_ACTIVATE, StringIds.STRING_GIFT_CARD_ACTIVATE);
            AddGiftCardAction(dialogData, Command.FLOWCOMMAND_GIFT_VOID_ACTIVATION, StringIds.STRING_GIFT_CARD_VOID_ACTIVATION);
            AddGiftCardAction(dialogData, Command.FLOWCOMMAND_GIFT_DEACTIVATE, StringIds.STRING_GIFT_CARD_DEACTIVATE);
            AddGiftCardAction(dialogData, Command.FLOWCOMMAND_GIFT_CANCEL, StringIds.STRING_GIFT_CARD_CANCEL);
            AddGiftCardAction(dialogData, Command.FLOWCOMMAND_GIFT_SUSPEND, StringIds.STRING_GIFT_CARD_SUSPEND);
            AddGiftCardAction(dialogData, Command.FLOWCOMMAND_GIFT_RESUME, StringIds.STRING_GIFT_CARD_RESUME);
            AddGiftCardAction(dialogData, Command.FLOWCOMMAND_GIFT_REDEEM, StringIds.STRING_GIFT_CARD_REDEEM);
            AddGiftCardAction(dialogData, Command.FLOWCOMMAND_GIFT_BALANCE, StringIds.STRING_GIFT_CARD_BALANCE);

            int localSelectedFlowCommand = 0;
            DialogBuilder.Show(IPayDialog.SELECT_FUNCTION_DIALOG, StringIds.STRING_ACTION_OPTIONS, (result, args) =>
            {
                if (result == GlobalResource.OK_BUTTON)
                    localSelectedFlowCommand = args.GetDataOfIndex<int>(0);
            }, true, false, dialogData);
#endif
        }

        void ShowGiftRechargeReferenceDialog()
        {
#if false
            var dialogData = new GiftRechargeReferenceDlgData
            {
                ReferenceVMs = new List<ReferenceTypeViewModel>()
                {
                    new ReferenceTypeViewModel()
                    {
                        fNotShownWhenSelected = false,
                        TitleId = StringIds.STRING_NONE,
                        Value = 0,
                    },
                    new ReferenceTypeViewModel()
                    {
                        fNotShownWhenSelected = false,
                        TitleId = StringIds.STRING_REFERENCE,
                        Value = 1,
                    },
                    new ReferenceTypeViewModel()
                    {
                        fNotShownWhenSelected = false,
                        TitleId = StringIds.STRING_RECHARGE,
                        Value = 2,
                    },
                    new ReferenceTypeViewModel()
                    {
                        fNotShownWhenSelected = false,
                        TitleId = StringIds.STRING_GIFT_CARD_REDEEM,
                        Value = 3,
                    },
                },
                ReferenceType = 2,
                IsReferenceEnabled = false,
                CurrentNote = "Was a refund instore credit   \t\t\r\nauth 7612345 for shoes returned",
                ReferenceNumber = "654321",
            };
            
            DialogBuilder.Show(IPayDialog.GIFT_RECHARGE_REFERENCE_DIALOG, StringIds.STRING_REFERENCES_AND_NOTES, (result, args) =>
            {

            }, true, false, dialogData);
#endif
        }

        void ShowGiftRechargePaymentDialog()
        {
#if false
            var dialogData = new GiftRechargePaymentDlgData();

            dialogData.NoteTitleId = StringIds.STRING_IMPORTANT_NOTE;
            dialogData.NoteContent = StringIds.STRING_GIFT_IMPORTANT_NOTE_CONTENT;
            dialogData.FunctionButtons = new List<SelectButton>();

            dialogData.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_CARD_PAYMENT,
                Title = StringIds.STRING_CARD_PAYMENT,
                idImage = IconIds.VECTOR_BG_PURCHASE,
                IdProcessor = 0,
                iCommand = GlobalResource.CARD_PAYMENT_BUTTON
            });

            dialogData.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_CASH_PAYMENT,
                Title = StringIds.STRING_CASH_PAYMENT,
                idImage = IconIds.VECTOR_BG_CASH_ONLY,
                IdProcessor = 0,
                iCommand = GlobalResource.CASH_PAYMENT_BUTTON
            });

            dialogData.FunctionButtons.Add(new SelectButton()
            {
                iCommandLang = StringIds.STRING_OTHER_PAYMENT,
                Title = StringIds.STRING_OTHER_PAYMENT,
                idImage = IconIds.VECTOR_BG_OTHER_PAY,
                IdProcessor = 0,
                iCommand = GlobalResource.OTHER_PAY_BUTTON
            });

            DialogBuilder.Show(IPayDialog.GIFT_RECHARGE_PAYMENT_DIALOG, StringIds.STRING_REFERENCES_AND_NOTES, (result, args) =>
            {

            }, true, false, dialogData);
#endif
        }

        void ShowRefundPurchaseInfoDialog()
        {
            FunctionType functionType = FunctionType.RefundPreAuthComplete;
            long totalAmount = 13800;
            RecordViewModel record = new RecordViewModel()
            {
                CustomerReferenceType = 1,
                lszCustomerReference = "1234567890"
               
            };

            var titleId = functionType == FunctionType.RefundPreAuthComplete
                ? StringIds.STRING_REFUND_PREAUTH_COMPLETE
                : StringIds.STRING_REFUND_PURCHASE;

            var dlgData = new RefundPurchaseInfoDlgData()
            {
                EmployeeName = "LOI TRUONG",
                Reference = "6789",
                TotalAmount = 13800,
                ListPurchase = new List<LeftRightTextCheckIconModel>()
                {
                    new LeftRightTextCheckIconModel()
                    {
                         Id = nameof(record.lAmount),
                        Title = StringIds.STRING_PURCHASE,
                        Value = record.lAmount.ToFormatLocalCurrencyAmount(),
                        HasCheckbox = false,
                        IsChecked = false
                    },
                    new LeftRightTextCheckIconModel()
                    {
                        Id = nameof(record.lCashOut),
                        Title = StringIds.STRING_CASHOUT,
                        Value = record.lCashOut.ToFormatLocalCurrencyAmount(),
                        HasCheckbox = false,
                        IsChecked = false
                    },
                    new LeftRightTextCheckIconModel()
                    {
                        Id = nameof(record.lCashOutFee),
                        Title = StringIds.STRING_CASHOUT_FEE,
                        Value = record.lCashOutFee.ToFormatLocalCurrencyAmount(),
                        HasCheckbox = false,
                        IsChecked = false
                    },
                    new LeftRightTextCheckIconModel()
                    {
                        Id = nameof(record.lCashOutSurchargeFee),
                        Title = StringIds.STRING_CASHOUT_SURCHARGE,
                        Value = record.lCashOutSurchargeFee.ToFormatLocalCurrencyAmount(),
                        HasCheckbox = false,
                        IsChecked = false
                    },
                    new LeftRightTextCheckIconModel()
                    {
                        Id = nameof(record.lSurChargeTax),
                        Title = StringIds.STRING_SURCHARGE,
                        Value = record.lSurChargeTax.ToFormatLocalCurrencyAmount(),
                        HasCheckbox = false,
                        IsChecked = false
                    },
                    new LeftRightTextCheckIconModel()
                    {
                        Id = nameof(record.lDiscount),
                        Title = StringIds.STRING_DISCOUNT,
                        Value = record.lDiscount.ToFormatLocalCurrencyAmount(),
                        HasCheckbox = false,
                        IsChecked = false
                    },
                    new LeftRightTextCheckIconModel()
                    {
                        IsActualTitle = true,
                    Title = Localize.GetString(StringIds.STRING_SALESSUMMARY_TOTALREFUND),
                    Value = totalAmount.ToFormatLocalCurrencyAmount(),
                    HasBottomLine = false,
                    HasCheckbox = false,
                    IsChecked = false,
                    IsBoldAll = true,
                    IsBottomRadiusBackground = true
                    },
                }
            };

            DialogBuilder.Show(IPayDialog.REFUND_PURCHASE_INFO_DIALOG, titleId, (iResult, args) =>
            {
                //RefundPurchaseInfoDialog
            }, true, false, dlgData);
        }

        void ShowGetAmountRefundAlipayWeChatDialog()
        {
            RefundAlipayWechatDlgData refundAlipayWechatDlgData = new RefundAlipayWechatDlgData();
            bool fAlipay = true;
            bool fManual = true;

            string titleDialog = string.Empty;

            var functionTypeRefund = FunctionType.AlipayRefund;

            switch (functionTypeRefund)
            {
                case FunctionType.WechatRefund:
                case FunctionType.AlipayRefund:

                    titleDialog = functionTypeRefund == FunctionType.AlipayRefund ? StringIds.STRING_ALIPAY_REFUND : StringIds.STRING_WECHAT_REFUND;
                    refundAlipayWechatDlgData.IsShowOriginalAmount = true;
                    break;

                case FunctionType.CentrapayRefund:

                    titleDialog = StringIds.STRING_CENTRAPAY_REFUND;
                    break;

                case FunctionType.DirectPayRefund:

                    titleDialog = StringIds.STRING_DIRECT_PAY_REFUND;
                    break;
            }

            DialogBuilder.Show(IPayDialog.GET_AMOUNT_REFUND_ALIPAY_WECHAT, titleDialog, (iResult, args) =>
            {
                //GetAmountRefundAlipayWeChatDialog
            }, true, false, refundAlipayWechatDlgData, fAlipay, fManual);

        }

        void ShowCommonCustomerDetailsMenu_PreAuthReferencesDialog()
        {
            CustomerDetailsContext context = new CustomerDetailsContext()
            {
                Amount = 13800,
                AmountTitleId = StringIds.STRING_PURCHASE,
                TransactionTypeTitleId = StringIds.STRING_PURCHASE,
                ReferenceNumber = "1234567890",
                ReferenceType = 1,
                FunctionType = FunctionType.Refund
            };

            var data = new ReferenceAndButtonsDlgData()
            {
                Amount = context.Amount,
                AmountTitleId = context.AmountTitleId,
                TransactionTypeTitleId = context.TransactionTypeTitleId,
                ReferenceNumber = context.ReferenceNumber ?? string.Empty,
                ReferenceType = context.ReferenceType,
                ReferenceVMs = DataHelper.GetReferenceVMs(),
                FunctionButtons = new List<SelectButton>()
                {
                    new SelectButton()
                    {
                        Title = StringIds.STRING_NOTES_DETAILS,
                        idImage = IconIds.VECTOR_CUSTOMER_COMMENTS,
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
                data.FunctionButtons.Add(new SelectButton()
                {
                    Title = StringIds.STRING_REFUND_REASON,
                    idImage = IconIds.VECTOR_REFUND_REASON,
                    iCommand = GlobalResource.REFUND_REASON_BUTTON
                });
            }

            DialogBuilder.Show(IPayDialog.PREAUTH_REFERENCES_DIALOG, StringIds.STRING_CUSTOMER_DETAILS, (iResult, args) =>
            {
                //PreAuthReferencesDialog
            }, true, false, data);
        }

        void ShowPreAuthIdPhotoDetail()
        {
            string titleId = StringIds.STRING_CUSTOMER_ID;
            string frontPhotoFilePath = "";
            string backPhotoFilePath = "";
            bool isPassport = false;
            bool isReadOnly = false;

            DialogBuilder.Show(IPayDialog.PREAUTH_ID_PHOTO_DETAIL_DIALOG, titleId, (iResult, args) =>
            {
                //PassportDetailDialog
            }, true, false,
                frontPhotoFilePath,
                backPhotoFilePath,
                IconIds.VECTOR_ID_PHOTO_CAMERA,
                isPassport,
                isReadOnly);
        }

        void ShowSearchPaymentByRRNDialog()
        {
            DialogBuilder.Show(IPayDialog.SEARCH_PAYMENT_BY_RNN_DIALOG, StringIds.STRING_RECEIPT_REPRINT, (result, args) =>
            {

                //SearchPaymentByRRNDialog
            }, true, false);
        }

        void PreAuthIdPhotoCapture()
        {
            string titleId = StringIds.STRING_CAPTURE_PHOTO_ID;
            string subtitleId = StringIds.STRING_PHOTO_FRONT_ID;
            string currentFilePath = "";

            DialogBuilder.Show(IPayDialog.PREAUTH_ID_PHOTO_CAPTURE_DIALOG, titleId, (iResult, args) =>
            {
                //IdPhotoCaptureDialog
            }, true, false, currentFilePath, SmartDevice.IsEmulator, subtitleId);
        }

        void ShowGeneratePreauthQrCodeDialog()
        {
            GeneratePreauthQrCodeDlgData data = new GeneratePreauthQrCodeDlgData()
            {
                Referecne = "1234",
                AuthCode = "4321",

                Amount = 13800,

                ListItems = new List<ResultViewModel>()
                {
                    new ResultViewModel()
                    {
                         Title = StringIds.STRING_CREATED,
                         Value = (Localize.GetLocalizedDateTimeString(DateTime.MinValue,GlobalConstants.FORMAT_DATE_DD_MMM_YYYY_HH_MM)),
                    },
                    new ResultViewModel() { IsActualTitle = false, Title = StringIds.STRING_CUSTOMER, Value = "David"},
                }
            };

            switch (GlobalResource.FNC_PRE_AUTH_INCREMENT)
            {
                case GlobalResource.FNC_PRE_AUTH_INCREMENT:

                    data.FunctionTypeStringId = StringIds.STRING_TOP_UP;

                    data.ListItems.Insert(0, new ResultViewModel()
                    {
                        Title = StringIds.STRING_ORIGINAL_AMOUNT,
                        Value = "$1380"
                    });

                    data.ListItems.Insert(0, new ResultViewModel()
                    {
                        Title = StringIds.STRING_AMOUNT,
                        Value = "$1380"
                    });

                    data.Amount = 13800;

                    break;

                case GlobalResource.FNC_PREAUTHINQUIRY_BUTTON:
                    // this will need to be it's own dialog using html from the gateway response

                    data.FunctionTypeStringId = StringIds.STRING_PRE_AUTH;

                    break;

                case GlobalResource.FNC_PREAUTH_BUTTON:

                    data.FunctionTypeStringId = StringIds.STRING_PRE_AUTH;

                    break;
            }

            var qrCodeBase64 = string.Empty;

            DialogBuilder.Show(IPayDialog.GENERATE_PREAUTH_QRCODE_DIALOG, data.FunctionTypeStringId, (Result, args) =>
            {
                //GeneratePreauthQrCodeDialog
            }, true, false, data);
        }

        void ShowPreAuthCompletePreAuthDetailsDialog()
        {
            string dlgTitle = string.Empty;

            var data = new PreAuthCompletePreAuthDetailsDlgData()
            {
                Status = UtilEnum.PaymentStatus.Approved,
                CreatedBy = DateTime.Now.ToXDateTime(),
                Amount = 13800,
                AuthCode = "1234",
                OriginalCardType = "AMEX",
                OriginalLastFourDigitCardNumber = "****4567",
                LastFourDigitCardNumber = $"****4567",
                Reference = 1,
                ReferenceNumber = "3456",
                STAN = "123",
                TRV = "345",
                RRNNumber = "678987",
                TransactionReferenceValue = "1234",
                TransactionId = "3365",
                TruncatedCardNumber = "5689776",
                Balance = 5000,
                CustomerName = "Bob Smith",
                ProcessorName = "WPAY"
            };

            dlgTitle = StringIds.STRING_PRE_AUTH_COMPLETION_INQUIRY;
            data.BottomRightBtnTitleId = StringIds.STRING_PRINT;

            DialogBuilder.Show(IPayDialog.PREAUTH_COMPLETE_PREAUTH_DETAILS_DIALOG, dlgTitle, (iResult, args) =>
            {
                //PreAuthCompletePreAuthDetailsDialog
            }, true, false, data);
        }

        void PreAuthCompleteConfirmation()
        {
            var data = new PreAuthCompleteConfirmationDlgData()
            {
                EndCardNumber = "4567",
                CardHolder = "David Smith",
                Amount = 13800,
                Tip = 500,
                CardType = CARDTYPE.CARD_AMEX
            };


            DialogBuilder.Show(IPayDialog.PREAUTH_COMPLETE_CONFIRMATION_DIALOG, StringIds.STRING_CONFIRMATION, (iResult, args) =>
            {
                //PreAuthCompleteConfirmationDialog
            }, true, false, data);
        }

        //end here

    }
}