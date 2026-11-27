using Android.Content.PM;
using Android.Content.Res;
using Android.OS;
using Android.Runtime;
using Android.Util;
using Android.Views;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using CloudBanking.BaseControl;
using CloudBanking.BaseHardware;
using CloudBanking.Entities;
using CloudBanking.Printing;
using CloudBanking.Repositories;
using CloudBanking.ServiceLocators;
using CloudBanking.ShellContainers;
using CloudBanking.UI;
using CloudBanking.Utilities;
using Plugin.CurrentActivity;

namespace CloudBanking.UITestApp
{
    [Activity(MainLauncher = true, LaunchMode = LaunchMode.SingleTask, NoHistory = false, Theme = "@style/WindowBackgroundTheme", ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize)]
    public partial class TestActivity : BaseActivity, IGatewayDownloadCallbackListener
    {
        ListView list_view;
        TestItemAdapter _adapter;
        IList<ScreenViewModel> _lData;

        BaseDialog _baseDialog;
        private ApplicationFlow _paymentFlow => ((MainApplication)Application).PaymentFlow;


        public IDialogBuilder DialogBuilder => ServiceLocator.Instance.Get<IDialogBuilder>();

        public IFileService FileService => ServiceLocator.Instance.Get<IFileService>();

        private static ILoggerService Logger => ServiceLocator.Instance.Get<ILoggerService>();
        private static ISmartDevice SmartDevice => ServiceLocator.Instance.Get<ISmartDevice>();
        private static IDatabaseService DatabaseService => ServiceLocator.Instance.Get<IDatabaseService>();
        private static IShellServer ShellServer => ServiceLocator.Instance.Get<IShellServer>();
        private static IProfileService ProfileService => ServiceLocator.Instance.Get<IProfileService>();
        private static IUtilityService UtilityService => ServiceLocator.Instance.Get<IUtilityService>();
        private static IDiagnosticService DiagnosticService => ServiceLocator.Instance.Get<IDiagnosticService>();
        private static ITMSService TMSService => ServiceLocator.Instance.Get<ITMSService>();
        private static IShellClient ShellClient => ServiceLocator.Instance.Get<IShellClient>();
        private static ISecureStorageService SecureStorageService => ServiceLocator.Instance.Get<ISecureStorageService>();
        private static IBarcodeService BarcodeService => ServiceLocator.Instance.Get<IBarcodeService>();
        private static IRebootWarningService RebootWarningService => ServiceLocator.Instance.Get<IRebootWarningService>();
        private static IReceiptClient ReceiptClient => ServiceLocator.Instance.Get<IReceiptClient>();
        private static IPrinting PrintingService => ServiceLocator.Instance.Get<IPrinting>();
        private static ILogUploadSchedule LogUploadSchedule => ServiceLocator.Instance.Get<ILogUploadSchedule>();
        private static ITextToSpeechService SpeechService => ServiceLocator.Instance.Get<ITextToSpeechService>();


        string[] PERMISSIONS = new string[]{
                Android.Manifest.Permission.ReadExternalStorage,
                Android.Manifest.Permission.WriteExternalStorage,

                };

        const int PERMISSION_ALL = 100;


        protected override void OnCreate(Bundle savedInstanceState)
        {
            if (Build.VERSION.SdkInt >= BuildVersionCodes.Lollipop)
            {
                //Window.SetStatusBarColor(this.GetThemeStatusBarColor());
                //Window.SetNavigationBarColor(this.GetThemeNavigationBarColor());
                Window.SetStatusBarColor(this.Resources.GetColor(Resource.Color.setup_status_bar_color));
                Window.SetNavigationBarColor(this.Resources.GetColor(Resource.Color.setup_status_bar_color));

                Window.ClearFlags(Android.Views.WindowManagerFlags.TranslucentNavigation);
                Window.ClearFlags(Android.Views.WindowManagerFlags.TranslucentStatus);
                Window.AddFlags(Android.Views.WindowManagerFlags.DrawsSystemBarBackgrounds);
                Window.AddFlags(WindowManagerFlags.LayoutNoLimits);
                Window.AddFlags(Android.Views.WindowManagerFlags.Fullscreen);
                Window.SetFlags(WindowManagerFlags.LayoutNoLimits, WindowManagerFlags.LayoutNoLimits);

                Window.DecorView.SystemUiVisibility = (StatusBarVisibility)(
                    SystemUiFlags.HideNavigation |
                    SystemUiFlags.ImmersiveSticky);

                Window.AddFlags(Android.Views.WindowManagerFlags.Fullscreen);
            }

            CrossCurrentActivity.Current.Init(this, savedInstanceState);

            FileService.CopyFileResource(GlobalConstants.PRESENT_CARD_LOTTIE_FOLDER, false, false);

            InitializationDatabase();

            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.TestLayout);

            StartApplication();
        }

        void InitializationDatabase()
        {
            //CheckCurrencyDatabase();
        }

        void CheckCurrencyDatabase()
        {
            if (CurrencyRepository.Instance.Load() == null)
            {
                List<Currency> list = new List<Currency>();

                list.Add(AddCurrency(784, GlobalConstants.ID_CURRENCYFLAG_UAE, 2, "AED", "AED", "UAE Dirham", "United Arab Emirates Dirham"));
                list.Add(AddCurrency(32, GlobalConstants.ID_CURRENCYFLAG_ARGENTINE, 2, "ARS", "AR$", "Argentine Peso", "Argentine Peso", "$"));
                list.Add(AddCurrency(36, GlobalConstants.ID_CURRENCYFLAG_AUSTRALIAN, 2, "AUD", "AU$", "Australian Dollar", "Australian Dollar", "$"));
                list.Add(AddCurrency(986, GlobalConstants.ID_CURRENCYFLAG_BRAZILIAN, 2, "BRL", "R$", "Brazilian Real", "Brazilian Real", "R$"));
                list.Add(AddCurrency(554, GlobalConstants.ID_CURRENCYFLAG_NEWZEALAND, 2, "NZD", "NZ$", "New Zealand Dollar", "New Zealand Dollar", "$"));
                list.Add(AddCurrency(901, GlobalConstants.ID_CURRENCYFLAG_TAIWAN, 2, "TWD", "NT$", "Taiwan Dollar", "Taiwan Dollar", "NT$"));
                list.Add(AddCurrency(840, GlobalConstants.ID_CURRENCYFLAG_US, 2, "USD", "USD$", "US Dollar", "US Dollar", "$"));
                list.Add(AddCurrency(710, GlobalConstants.ID_CURRENCYFLAG_SOUTHAFRICAN, 2, "ZAR", "ZAR", "South African Rand", "South African Rand", "R"));
                list.Add(AddCurrency(124, GlobalConstants.ID_CURRENCYFLAG_CANADIAN, 2, "CAD", "CA$", "Canadian Dollar", "Canadian Dollar", "$"));
                list.Add(AddCurrency(756, GlobalConstants.ID_CURRENCYFLAG_SWISS, 2, "CHF", "CHF", "Swiss Franc", "Swiss Franc", "CHF"));
                list.Add(AddCurrency(208, GlobalConstants.ID_CURRENCYFLAG_DANISH, 2, "DKK", "Dkr", "Danish Krone", "Danish Krone", "kr"));
                list.Add(AddCurrency(242, GlobalConstants.ID_CURRENCYFLAG_FIJIAN, 2, "FJD", "FJ$", "Fijian  Dollar", "Fijian  Dollar", "$"));
                list.Add(AddCurrency(344, GlobalConstants.ID_CURRENCYFLAG_HONGKONG, 2, "HKD", "HK$", "Hong Kong Dollar", "Hong Kong Dollar", "$"));
                list.Add(AddCurrency(484, GlobalConstants.ID_CURRENCYFLAG_MEXICAN, 2, "MXN", "MX$", "Mexican Peso", "Mexican Peso", "$"));
                list.Add(AddCurrency(578, GlobalConstants.ID_CURRENCYFLAG_NORWEGIAN, 2, "NOK", "Nkr", "Norwegian Krone", "Norwegian Krone", "kr"));
                list.Add(AddCurrency(752, GlobalConstants.ID_CURRENCYFLAG_SWEDISH, 2, "SEK", "Skr", "Swedish Krona", "Swedish Krona", "kr"));
                list.Add(AddCurrency(702, GlobalConstants.ID_CURRENCYFLAG_SINGAPORE, 2, "SGD", "S$", "Singapore Dollar", "Singapore Dollar", "$"));
                list.Add(AddCurrency(360, GlobalConstants.ID_CURRENCYFLAG_INDONESIAN, 2, "IDR", "Rp", "Indonesian Rupiah", "Indonesian Rupiah", "Rp"));
                list.Add(AddCurrency(598, GlobalConstants.ID_CURRENCYFLAG_PNG, 2, "PGK", "Kina", "Papua New Guinean Kina", "Papua New Guinean Kina", "K"));
                list.Add(AddCurrency(458, GlobalConstants.ID_CURRENCYFLAG_MALAYSIAN, 2, "MYR", "RM", "Malaysian Ringgit", "Malaysian Ringgit", "RM"));
                list.Add(AddCurrency(978, GlobalConstants.ID_CURRENCYFLAG_EURO, 2, "EUR", "\xE2\x82\xAC", "Euro", "Euro", "\xE2\x82\xAC"));
                list.Add(AddCurrency(826, GlobalConstants.ID_CURRENCYFLAG_POUNDS, 2, "GBP", "\xC2\xA3", "Pound  Stirling", "British Pound  Stirling", "\xC2\xA3"));
                list.Add(AddCurrency(376, GlobalConstants.ID_CURRENCYFLAG_ISRAELI, 2, "ILS", "\xE2\x82\xAA", "Israeli Sheqel", "Israeli Sheqel", "\xE2\x82\xAA"));
                list.Add(AddCurrency(356, GlobalConstants.ID_CURRENCYFLAG_INDIAN, 2, "INR", "Rs", "Indian Rupee", "Indian Rupee", "\xE2\x82\xB9"));
                list.Add(AddCurrency(392, GlobalConstants.ID_CURRENCYFLAG_JAPANESE, 0, "JPY", "\xC2\xA5", "JapaneseYen", "JapaneseYen", "\xEF\xBF\xA5"));
                list.Add(AddCurrency(410, GlobalConstants.ID_CURRENCYFLAG_SOUTHKOREAN, 0, "KRW", "\xE2\x82\xA9", "South Korean Won", "South Korean Won", "\xE2\x82\xA9"));
                list.Add(AddCurrency(608, GlobalConstants.ID_CURRENCYFLAG_PHILIPPINE, 2, "PHP", "\xE2\x82\xB1", "Philippine Peso", "Philippine Peso", "\xE2\x82\xB1"));
                list.Add(AddCurrency(985, GlobalConstants.ID_CURRENCYFLAG_POLISH, 2, "PLN", "\x7A\xC5\x82", "Polish Zloty", "Polish Zloty", "\x7A\xC5\x82"));
                list.Add(AddCurrency(634, GlobalConstants.ID_CURRENCYFLAG_QATARI, 2, "QAR", "QR", "Qatari Rial", "Qatari Rial", "\xD8\xB1\x2E\xD9\x82"));
                list.Add(AddCurrency(643, GlobalConstants.ID_CURRENCYFLAG_RUSSIAN, 2, "RUB", "RUB", "Russian Ruble", "Russian Ruble", "\xe2\x82\xbd"));
                list.Add(AddCurrency(682, GlobalConstants.ID_CURRENCYFLAG_SAUDI, 2, "SAR", "SR", "Saudi Riyal", "Saudi Riyal", "\xd8\xb1\x2e\xd8\xb3"));
                list.Add(AddCurrency(764, GlobalConstants.ID_CURRENCYFLAG_THAI, 2, "THB", "\xe0\xb8\xbf", "Thai Bhat", "Thai Bhat", "\xe0\xb8\xbf"));
                list.Add(AddCurrency(704, GlobalConstants.ID_CURRENCYFLAG_VIETNAM, 0, "VND", "VND", "Viet Nam", "Viet Nam", "\xe0\xb8\xbf"));
                list.Add(AddCurrency(156, GlobalConstants.ID_CURRENCYFLAG_CHINA, 2, "CNY", "CNY", "China", "China", "¥"));

                CurrencyRepository.Instance.InsertAll(list);
            }
        }

        Currency AddCurrency(int iCurrencyCode, int iCurrencyCodeFlag, int usMinor, string wszCurrencyCode, string wszCurrencySymbol, string wszCurrencyName, string wszCurrencyFullName, string wszCurrencyNativeSymbol = null)
        {
            Currency item = new Currency();
            item.iCurrencyCode = iCurrencyCode;
            item.iCurrencyCodeFlag = iCurrencyCodeFlag;
            item.usMinor = usMinor;
            item.wszCurrencyCode = wszCurrencyCode;
            item.wszCurrencySymbol = wszCurrencySymbol;
            item.wszCurrencyName = wszCurrencyName;
            item.wszCurrencyFullName = wszCurrencyFullName;
            item.wszCurrencyNativeSymbol = wszCurrencyNativeSymbol;
            return item;
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            if (requestCode == PERMISSION_ALL)
            {
                if (grantResults.Length > 0 && grantResults[0] == Android.Content.PM.Permission.Granted)
                {
                    StartApplication();
                }
                else
                {
                    Toast.MakeText(this, "Application cannot get permission", ToastLength.Long).Show();
                    Finish();
                }
            }
        }

        void StartApplication()
        {
            // Get the display metrics
            DisplayMetrics displayMetrics = new DisplayMetrics();

            WindowManager.DefaultDisplay.GetRealMetrics(displayMetrics);

            // Access the device's metrics
            float density = displayMetrics.Density;
            int widthPixels = displayMetrics.WidthPixels;
            int heightPixels = displayMetrics.HeightPixels;
            float xdpi = displayMetrics.Xdpi;
            float ydpi = displayMetrics.Ydpi;
            int apiLevel = (int)Build.VERSION.SdkInt;

            Console.WriteLine($"\n------------------DUYTRUONG-------------------");
            Console.WriteLine($"\n || density = {density} ");
            Console.WriteLine($"\n || widthPixels = {widthPixels} ");
            Console.WriteLine($"\n || heightPixels = {heightPixels} ");
            Console.WriteLine($"\n || API Level = {apiLevel} ");

            var config = Resources.Configuration;
            Log.Debug("App", $"|| Screen width: {config.ScreenWidthDp}dp, height: {config.ScreenHeightDp}dp ");
            Log.Debug("App", $"|| Smallest width: {config.SmallestScreenWidthDp}dp ||");

            var layout = Resources.Configuration.ScreenLayout;
            var size = layout & ScreenLayout.SizeMask;       
            var isLong = layout & ScreenLayout.LongMask;     

            if(isLong == ScreenLayout.LongYes)
            {
                Console.WriteLine($"LONG SCREEN ");
            }
            else
            {
                Console.WriteLine($"NON-LONG SCREEN ");
            }

            list_view = FindViewById<ListView>(Resource.Id.list_view);

            _lData = new List<ScreenViewModel>();

            //DialogBuilder.IsShowHeader = false;
            //DialogBuilder.Theme = UtilEnum.AppTheme.MiniDonation;
            //GlobalData.CurrentMerchantConfig().GlobalPaymentMode.FNCFlows = FNCFlows.MiniDonation;

            InitializeCommonData();

            _adapter = new TestItemAdapter(this, _lData);
            list_view.Adapter = _adapter;

            list_view.ItemClick += (sender, e) =>
            {
                EventButtonClick(e.Position);
            };

            //
            Task.Run((() =>
            {
                try
                {
                    var dbInitial = new DataInitization(UtilityService, FileService, Logger, SmartDevice, SecureStorageService, LogUploadSchedule);

                    Action<string> message = (str) =>
                    {

                    };

                    Action<string> subMessage = (str) =>
                    {

                    };

                    dbInitial.InitializationDatabase(message, subMessage);
                }
                catch (System.Exception ex)
                {
                    throw ex;
                }
            }));
        }

        private bool CheckPermission(string[] permissions)
        {
            foreach (var item in permissions)
            {
                Android.Content.PM.Permission result = ContextCompat.CheckSelfPermission(this, item);
                if (result != Android.Content.PM.Permission.Granted) return false;
            }

            return true;
        }

        private void RequestPermission(string[] permission, int code)
        {
            ActivityCompat.RequestPermissions(this, permission, code);
        }

        private void EventButtonClick(int position)
        {
            _lData[position].ItemAction.Invoke();
        }

        public void DownloadUpdating(int current, int total)
        {
        }

        private enum DialogCase
        {
            CASE1,
            CASE2,
            CASE3,
            CASE4,
            CASE5,
            CASE6,
            CASE7,
            CASE8,
            CASE9,
            CASE10
        }

        private enum TrasactionCase
        {
            Purchase,
            GiftCard,
            GiftRechargeOne,
            GiftRechargeTwo,
            GiftActiveRecharge_accepted,
            GiftActiveRecharge_declined,
            GiftActive_accepted,
            MultiTender,
            BalanceInquire,
            PreAuthCancel,
            PreAuth,
        }

        private void InitializeCusViewData()
        {

            //handle later
            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"CusViewListPaymentDialog",
            //    RightIconResName = "CusViewListPaymentDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowCusViewListPaymentRecordDialog();
            //    })
            //});

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CusViewReceiptOptionDialog",
                RightIconResName = "CusViewReceiptOptionDialog",
                ItemAction = new Action(() =>
                {
                    ShowCusViewReceiptOptionDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CusViewSelectCharityDialog",
                RightIconResName = "CusViewSelectCharityDialog",
                ItemAction = new Action(() =>
                {
                    ShowCusViewSelectCharityDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CusViewBasketItemReviewDialog",
                RightIconResName = "CusViewBasketItemReviewDialog",
                ItemAction = new Action(() =>
                {
                    ShowCusViewBasketItemReviewDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"BasketItemSelectOfferDialog",
                RightIconResName = "BasketItemSelectOfferDialog",
                ItemAction = new Action(() =>
                {
                    BasketItemSelectOffer();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CusViewConfirmSurveyDialog",
                RightIconResName = "CusViewConfirmSurveyDialog",
                ItemAction = new Action(() =>
                {
                    ShowCusViewConfirmSurveyDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CusViewConfirmServiceDialog",
                RightIconResName = "CusViewConfirmServiceDialog",
                ItemAction = new Action(() =>
                {
                    ShowCusViewConfirmServiceDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CusViewStandardSetupDialog",
                RightIconResName = "CusViewStandardSetupDialog",
                ItemAction = new Action(() =>
                {
                    ShowCusViewStandardSetupDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CusViewEntryCVVDialog",
                RightIconResName = "CusViewEntryCVVDialog",
                ItemAction = new Action(() =>
                {
                    ShowCusViewEntryCVVDialog();
                })
            });

            #region MessageDialog

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ShowCusViewMessageDialog CASE1",
                RightIconResName = "ShowCusViewMessageDialog_CASE1",
                ItemAction = new Action(() =>
                {
                    ShowCusViewMessageDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ShowCusViewMessageDialog CASE2",
                RightIconResName = "ShowCusViewMessageDialog_CASE2",
                ItemAction = new Action(() =>
                {
                    ShowCusViewMessageDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ShowCusViewMessageDialog CASE3",
                RightIconResName = "ShowCusViewMessageDialog_CASE3",
                ItemAction = new Action(() =>
                {
                    ShowCusViewMessageDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ShowCusViewMessageDialog CASE4",
                RightIconResName = "ShowCusViewMessageDialog_CASE4",
                ItemAction = new Action(() =>
                {
                    ShowCusViewMessageDialog(DialogCase.CASE4);
                })
            });

            #endregion

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CusViewAdjustDonationDialog",
                RightIconResName = "CusViewAdjustDonationDialog",
                ItemAction = new Action(() =>
                {
                    ShowCusViewAdjustDonationDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CusViewSelectTipDialog",
                RightIconResName = "CusViewSelectTipDialog",
                ItemAction = new Action(() =>
                {
                    ShowCusViewSelectTipDialog();
                })
            });

            #region ApprovalDialog

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog CASE1",
                RightIconResName = "ApprovalDialog_CASE1",
                ItemAction = new Action(() =>
                {
                    ShowCusViewApprovalDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog CASE2",
                RightIconResName = "ApprovalDialog_CASE2",
                ItemAction = new Action(() =>
                {
                    ShowCusViewApprovalDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog CASE3",
                RightIconResName = "ApprovalDialog_CASE3",
                ItemAction = new Action(() =>
                {
                    ShowCusViewApprovalDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog CASE4",
                RightIconResName = "ApprovalDialog_CASE4",
                ItemAction = new Action(() =>
                {
                    ShowCusViewApprovalDialog(DialogCase.CASE4);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog CASE5",
                RightIconResName = "ApprovalDialog_CASE5",
                ItemAction = new Action(() =>
                {
                    ShowCusViewApprovalDialog(DialogCase.CASE5);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog CASE6",
                RightIconResName = "ApprovalDialog_CASE6",
                ItemAction = new Action(() =>
                {
                    ShowCusViewApprovalDialog(DialogCase.CASE6);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog CASE7",
                RightIconResName = "ApprovalDialog_CASE7",
                ItemAction = new Action(() =>
                {
                    ShowCusViewApprovalDialog(DialogCase.CASE7);
                })
            });
            #endregion

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CusViewEntryCVVDialog",
                RightIconResName = "CusViewEntryCVVDialog",
                ItemAction = new Action(() =>
                {
                    ShowCusViewEntryCVVDialog();
                })
            });

            #region EnterPinDialog

            _lData.Add(new ScreenViewModel()
            {
                Title = $"EnterPinDialog CASE1",
                RightIconResName = "EnterPinDialog_CASE1",
                ItemAction = new Action(() =>
                {
                    ShowCusViewEnterPinDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"EnterPinDialog CASE2",
                RightIconResName = "EnterPinDialog_CASE2",
                ItemAction = new Action(() =>
                {
                    ShowCusViewEnterPinDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"EnterPinDialog CASE3",
                RightIconResName = "EnterPinDialog_CASE3",
                ItemAction = new Action(() =>
                {
                    ShowCusViewEnterPinDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"EnterPinDialog CASE4",
                RightIconResName = "EnterPinDialog_CASE4",
                ItemAction = new Action(() =>
                {
                    ShowCusViewEnterPinDialog(DialogCase.CASE4);
                })
            });

            #endregion

            #region CusViewRequestCardDialog

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE1",
                RightIconResName = "RequestCardDialog_CASE1",
                ItemAction = new Action(() =>
                {
                    ShowCusViewRequestCardDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE2",
                RightIconResName = "RequestCardDialog_CASE2",
                ItemAction = new Action(() =>
                {
                    ShowCusViewRequestCardDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE3",
                RightIconResName = "RequestCardDialog_CASE3",
                ItemAction = new Action(() =>
                {
                    ShowCusViewRequestCardDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE4",
                RightIconResName = "RequestCardDialog_CASE4",
                ItemAction = new Action(() =>
                {
                    ShowCusViewRequestCardDialog(DialogCase.CASE4);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE5",
                RightIconResName = "RequestCardDialog_CASE5",
                ItemAction = new Action(() =>
                {
                    ShowCusViewRequestCardDialog(DialogCase.CASE5);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE6",
                RightIconResName = "RequestCardDialog_CASE6",
                ItemAction = new Action(() =>
                {
                    ShowCusViewRequestCardDialog(DialogCase.CASE6);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE7",
                RightIconResName = "RequestCardDialog_CASE7",
                ItemAction = new Action(() =>
                {
                    ShowCusViewRequestCardDialog(DialogCase.CASE7);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE8",
                RightIconResName = "RequestCardDialog_CASE8",
                ItemAction = new Action(() =>
                {
                    ShowCusViewRequestCardDialog(DialogCase.CASE8);
                })
            });

            #endregion
        }

        private void InitCustomerDetailFlowData()
        {

            _lData.Add(new ScreenViewModel()
            {
                Title = $"PassportDetailDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowPreAuthIdPhotoDetail();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CustomerDetailsDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCustomerDetailsDialog();
                })
            });

            //khong co trong develop/worldline/wl/1.2
            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"CustomerDetailsMenuDialog Split",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowCustomerDetailsMenuDialog(DialogCase.CASE1);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"CustomerDetailsMenuDialog PreAuth",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowCustomerDetailsMenuDialog(DialogCase.CASE2);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"CustomerDetailsMenuDialog VisaDebit",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowCustomerDetailsMenuDialog(DialogCase.CASE3);
            //    })
            //});


            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"CustomerDetailsMenuDialog Common",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowCommonCustomerDetailsMenu();
            //    })
            //});
        }

        private void InitPurchaseMainFlowData()
        {
            //tam thoi on, co thoi gian lam lai sau
            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"EntryCardNumberDialog",
            //    RightIconResName = "EntryCardNumberDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowEntryCardNumberDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"IShellDialog_ReviewTransDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowIShellDialog_ReviewTransDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"IPayDialog_ReviewTransDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowIPayDialog_ReviewTransDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"NotificationDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowNotificationDialog();
            //    })
            //});

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SelectFunctionDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowSelectFunctionDialog();
                })
            });

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"AdjustDonationDialog",
            //    RightIconResName = "AdjustDonationDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowAdjustDonationDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SelectMerchantDialog",
            //    RightIconResName = "SelectMerchantDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSelectMerchantDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DigitalSignatureDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        DigitalSignature();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DigitalSignatureConfirmDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDigitalSignatureConfirmDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"GetTipAmountDialog",
            //    RightIconResName = null,
            //    ItemAction = new Action(() =>
            //    {
            //        ShowEnterTipAmountDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SelectTipDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSelectTipDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"GetAmountCashOutDialog CASE1",
            //    RightIconResName = "GetAmountCashOutDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowGetAmountCashOutDialog(DialogCase.CASE1);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"GetAmountCashOutDialog CASE2",
            //    RightIconResName = "GetAmountCashOutDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowGetAmountCashOutDialog(DialogCase.CASE2);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"MainDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowMainDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"AdvertisingDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowAdvertisingDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SurchargeConfirmDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSurchargeConfirmDialog();
            //    })
            //});
#if false
                        _lData.Add(new ScreenViewModel()
                        {
                            Title = $"SignOrPinDialog",
                            RightIconResName = "SignOrPinDialog",
                            ItemAction = new Action(() =>
                            {
                                SignOrPin();
                            })
                        });
#endif

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"ReceiptOptionsDialog Case02",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowReceiptOptionDialog(DialogCase.CASE2);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"ReceiptOptionsDialog Case01",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowReceiptOptionDialog(DialogCase.CASE1);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"QrCodeReceiptClaimDialog",
            //    RightIconResName = "QrCodeReceiptClaimDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowQrCodeReceiptClaimDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"EnterCellNumberDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowEnterCellNumberDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"ConfirmServiceDialog",
            //    RightIconResName = "confirm_service_dialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowConfirmServiceDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"ConfirmSurveyDialog",
            //    RightIconResName = "confirm_survey_dialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowConfirmSurveyDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"EmailReceiptSendResultDialog Email Success",
            //    RightIconResName = "EmailReceiptSendResultDialogSuccess",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowEmailReceiptSendResultDialog(DialogCase.CASE1);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"EmailReceiptSendResultDialog Email Fail",
            //    RightIconResName = "EmailReceiptSendResultDialogFail",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowEmailReceiptSendResultDialog(DialogCase.CASE2);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"EmailReceiptSendResultDialog Text Success",
            //    RightIconResName = "EmailReceiptSendResultDialogSuccess",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowEmailReceiptSendResultDialog(DialogCase.CASE3);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"EmailReceiptSendResultDialog Text Fail",
            //    RightIconResName = "EmailReceiptSendResultDialogFail",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowEmailReceiptSendResultDialog(DialogCase.CASE4);
            //    })
            //});


            //duy work later 
            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"UserLoggedInDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowUserLoggedInDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"ReceiptEmailAddressDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowReceiptEmailAddressDialog();
            //    })
            //});
        }

        private void InitMutiTenderFlowData()
        {

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"TenderOptionsDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowTenderOptionsDialog();
            //    })
            //});

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SelectTenderExtraAmountDialog case01",
                RightIconResName = "SelectTenderExtraAmountDialog",
                ItemAction = new Action(() =>
                {
                    ShowSelectTenderExtraAmountDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SelectTenderExtraAmountDialog case02",
                RightIconResName = "SelectTenderExtraAmountDialog",
                ItemAction = new Action(() =>
                {
                    ShowSelectTenderExtraAmountDialog(DialogCase.CASE2);
                })
            });

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"PaymentOptions",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowPaymentOptions();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"GetTenderBalanceDialog",
            //    RightIconResName = "GetTenderBalanceDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowGetTenderBalanceDialog();
            //    })
            //});

        }

        void InitSplitPayData()
        {
#if true
            _lData.Add(new ScreenViewModel()
            {
                Title = $"CommonSplitPayDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCommonSplitPayDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"PaymentEntryListDialog Case01",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowPaymentEntryListDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"PaymentEntryListDialog Case02",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowPaymentEntryListDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CommonReviewDialog SplitPay",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCommonReviewDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CommonReviewDialog MultiTender",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCommonReviewDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CommonReviewDialog MultiTender ver02",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCommonReviewDialog(DialogCase.CASE3);
                })
            });
#endif
        }

        void InitRequestCardData()
        {
#if true
            #region RequestCardDialog
#if false
            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RequestCardDialog CASE1",
            //    RightIconResName = "RequestCardDialog_CASE1",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRequestCardDialog(DialogCase.CASE1);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RequestCardDialog CASE2",
            //    RightIconResName = "RequestCardDialog_CASE2",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRequestCardDialog(DialogCase.CASE2);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RequestCardDialog CASE3",
            //    RightIconResName = "RequestCardDialog_CASE3",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRequestCardDialog(DialogCase.CASE3);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RequestCardDialog CASE4",
            //    RightIconResName = "RequestCardDialog_CASE4",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRequestCardDialog(DialogCase.CASE4);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RequestCardDialog CASE5",
            //    RightIconResName = "RequestCardDialog_CASE5",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRequestCardDialog(DialogCase.CASE5);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RequestCardDialog CASE6",
            //    RightIconResName = "RequestCardDialog_CASE6",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRequestCardDialog(DialogCase.CASE6);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RequestCardDialog CASE7",
            //    RightIconResName = "RequestCardDialog_CASE7",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRequestCardDialog(DialogCase.CASE7);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RequestCardDialog CASE8",
            //    RightIconResName = "RequestCardDialog_CASE8",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRequestCardDialog(DialogCase.CASE8);
            //    })
            //});
#endif
            #endregion

#if false
            #region RequestAliPayWechatDialog

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestAliPayWechatDialog1_None",
                RightIconResName = "RequestAliPayWechatDialog",
                ItemAction = new Action(() =>
                {
                    ShowRequestAliPayWechat("abcdef1234567889", true, true, Entities.ResultStatus.None);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestAliPayWechatDialog2_Declined",
                RightIconResName = "RequestAliPayWechatDialog",
                ItemAction = new Action(() =>
                {
                    ShowRequestAliPayWechat("abcdef1234567889", true, true, Entities.ResultStatus.Declined);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestAliPayWechatDialog3_Running",
                RightIconResName = "RequestAliPayWechatDialog",
                ItemAction = new Action(() =>
                {
                    ShowRequestAliPayWechat("abcdef1234567889", true, true, Entities.ResultStatus.Running);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestAliPayWechatDialog4_Approval",
                RightIconResName = "RequestAliPayWechatDialog",
                ItemAction = new Action(() =>
                {
                    ShowRequestAliPayWechat("abcdef1234567889", true, true, Entities.ResultStatus.Approval);
                })
            });
            #endregion
#endif

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"ListCardBrandDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowListCardBrandDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SurchargeFeeDetailDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSurchargeFeeDetailDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RemoveSurchargeDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRemoveSurchargeDialog();
            //    })
            //});

            #region MerchantSwipeCardDialog // work later for a8900

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"MerchantSwipeCardDialog CASE01 GiftRechargeOne",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSwipeMerchantCardDialog(DialogCase.CASE1);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"MerchantSwipeCardDialog CASE02 GiftRechargeTwo",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSwipeMerchantCardDialog(DialogCase.CASE2);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"MerchantSwipeCardDialog CASE03 GiftActive",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSwipeMerchantCardDialog(DialogCase.CASE3);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"MerchantSwipeCardDialog CASE04 GiftActiveRecharge",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSwipeMerchantCardDialog(DialogCase.CASE4);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"MerchantSwipeCardDialog CASE05",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSwipeMerchantCardDialog(DialogCase.CASE5);
            //    })
            //});

            #endregion
#endif
        }

        void InitCommonDialogsData()
        {
#if false // 
            #region InputDialogs

            _lData.Add(new ScreenViewModel()
            {
                Title = $"FixedKeyboardInputDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniFixedKeyboardInputDialog();
                })
            });

            #endregion
#endif

#if false // 
            #region LogonDialog 

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SingleUserLoginDialog",
            //    RightIconResName = "SingleUserLoginDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSingleUserLoginDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"EnterUserPasscodeDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowEnterUserPasscodeDialog();
            //    })
            //});

            _lData.Add(new ScreenViewModel()
            {
                Title = $"LogonDialog Case01",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowLogonDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"LogonDialog Case02",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowLogonDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"LogonDialog Case03",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowLogonDialog(DialogCase.CASE3);
                })
            });
            #endregion
#endif

#if true // 
            #region GetAmountDialog

            _lData.Add(new ScreenViewModel()
            {
                Title = $"GetAmountDialog CASE1",
                RightIconResName = "GetAmountDialog",
                ItemAction = new Action(() =>
                {
                    ShowGetAmountDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"GetAmountDialog CASE2",
                RightIconResName = "GetAmountDialog",
                ItemAction = new Action(() =>
                {
                    ShowGetAmountDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"GetAmountDialog CASE3",
                RightIconResName = "GetAmountDialog",
                ItemAction = new Action(() =>
                {
                    ShowGetAmountDialog(DialogCase.CASE3);
                })
            });
            #endregion
#endif

#if false // 

            #region ApprovalDialog

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SinatureApproval",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowSinatureApproval();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog GiftRechargeOne",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowApprovalDialog(TrasactionCase.GiftRechargeOne);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog GiftRechargeTwo",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowApprovalDialog(TrasactionCase.GiftRechargeTwo);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog GiftActiveRecharge_accepted",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowApprovalDialog(TrasactionCase.GiftActiveRecharge_accepted);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog GiftActiveRecharge_declined",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowApprovalDialog(TrasactionCase.GiftActiveRecharge_declined);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog BalanceInquire",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowApprovalDialog(TrasactionCase.BalanceInquire);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog Purchase",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowApprovalDialog(TrasactionCase.Purchase);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog PreAuth",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowApprovalDialog(TrasactionCase.PreAuth);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog PreAuthCancel",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowApprovalDialog(TrasactionCase.PreAuthCancel);
                })
            });

            #endregion

#endif

#if false    // 

            #region MessageDialog 

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ConfirmSingnature",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowConfirmSignature();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Gift CASE1",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowGiftMessage(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Gift CASE2",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowGiftMessage(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Gift CASE3",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowGiftMessage(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Gift CASE4",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowGiftMessage(DialogCase.CASE4);
                })
            });

            //gift

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Reprint false",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowReprintMessageBox01();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Reprint true",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowReprintMessageBox02();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog VoidTransaction",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogVoidTransaction();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog VoidTransaction",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogVoidTransaction();
                })
            });

            //khong co trong wpay
            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"MessageDialog InvalidAmount",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowMessageDialogInvalidAmount(DialogCase.CASE1);
            //    })
            //});

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Droid CASE1",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogDroid(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Droid CASE1",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogDroid(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Droid CASE2",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogDroid(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Droid CASE3",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogDroid(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Droid CASE4",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogDroid(DialogCase.CASE4);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Droid CASE5",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogDroid(DialogCase.CASE5);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Droid CASE6",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogDroid(DialogCase.CASE6);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Droid CASE7",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogDroid(DialogCase.CASE7);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Droid CASE8",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogDroid(DialogCase.CASE8);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Shell Confirm CASE1",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ConfirmTopUpMessageBox(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Shell Confirm CASE2",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ConfirmTopUpMessageBox(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Shell CASE1",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogShell(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Shell CASE2",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogShell(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Shell CASE3",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogShell(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Shell CASE4",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogShell(DialogCase.CASE4);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Shell CASE5",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogShell(DialogCase.CASE5);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Shell CASE6",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogShell(DialogCase.CASE6);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Shell CASE7",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogShell(DialogCase.CASE7);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MessageDialog Shell CASE8",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMessageDialogShell(DialogCase.CASE8);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"PresentCardErrorDialog CASE1",
                RightIconResName = "PresentCardErrorDlg_CASE1",
                ItemAction = new Action(() =>
                {
                    ShowPresentCardErrorDlg(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"PresentCardErrorDialog CASE2",
                RightIconResName = "PresentCardErrorDlg_CASE2",
                ItemAction = new Action(() =>
                {
                    ShowPresentCardErrorDlg(DialogCase.CASE2);
                })
            });



            #endregion

#endif


#if false   //

            #region ProcessMessageDialog

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ProcessMessageDialog CASE1",
                RightIconResName = "ProcessMessageDialog_CASE1",
                ItemAction = new Action(() =>
                {
                    ShowProcessMessageDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ProcessMessageDialog CASE2",
                RightIconResName = "ProcessMessageDialog_CASE2",
                ItemAction = new Action(() =>
                {
                    ShowProcessMessageDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ProcessMessageDialog CASE3",
                RightIconResName = "ProcessMessageDialog_CASE3",
                ItemAction = new Action(() =>
                {
                    ShowProcessMessageDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ProcessMessageDialog CASE4",
                RightIconResName = "ProcessMessageDialog_CASE4",
                ItemAction = new Action(() =>
                {
                    ShowProcessMessageDialog(DialogCase.CASE4);
                })
            });
#if false
            _lData.Add(new ScreenViewModel()
            {
                Title = $"EOVProcessDialog",
                RightIconResName = "EOVProcessDialog",
                ItemAction = new Action(() =>
                {
                    ShowEOVProcessingDialog();
                })
            });
#endif
            #endregion
#endif


#if false // 

            #region DynamicOptionDialog 

            _lData.Add(new ScreenViewModel()
            {
                Title = $"DynamicOptionDialog CASE1",
                RightIconResName = "DynamicOptionDialog_CASE1",
                ItemAction = new Action(() =>
                {
                    ShowDynamicOptionDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"DynamicOptionDialog CASE2",
                RightIconResName = "DynamicOptionDialog_CASE2",
                ItemAction = new Action(() =>
                {
                    ShowDynamicOptionDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"DynamicOptionDialog CASE3",
                RightIconResName = "DynamicOptionDialog_CASE3",
                ItemAction = new Action(() =>
                {
                    ShowDynamicOptionDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"DynamicOptionDialog CASE4",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowDynamicOptionDialog(DialogCase.CASE4);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"DynamicOptionDialog CASE5",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowDynamicOptionDialog(DialogCase.CASE5);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"DynamicOptionDialog CASE6",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowDynamicOptionDialog(DialogCase.CASE6);
                })
            });

            #endregion
#endif


#if false    // 

            #region EnterPin

            _lData.Add(new ScreenViewModel()
            {
                Title = $"EnterPlainTextPinDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowEnterPlainTextPinDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"EnterPinDialog CASE1",
                RightIconResName = "EnterPinDialog_CASE1",
                ItemAction = new Action(() =>
                {
                    ShowEnterPinDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"EnterPinDialog CASE2",
                RightIconResName = "EnterPinDialog_CASE2",
                ItemAction = new Action(() =>
                {
                    ShowEnterPinDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"EnterPinDialog CASE3",
                RightIconResName = "EnterPinDialog_CASE3",
                ItemAction = new Action(() =>
                {
                    ShowEnterPinDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"EnterPinDialog CASE4",
                RightIconResName = "EnterPinDialog_CASE4",
                ItemAction = new Action(() =>
                {
                    ShowEnterPinDialog(DialogCase.CASE4);
                })
            });
            #endregion
#endif

#if false // 

            #region DCC

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DCCConfirmationDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        DCCConfirmation();
            //    })
            //});

#if false 
            //don't need yet
            ////_lData.Add(new ScreenViewModel()
            ////{
            ////    Title = $"DCCRateApprovalDialog",
            ////    RightIconResName = "DCCRateApprovalDialog",
            ////    ItemAction = new Action(() =>
            ////    {
            ////        DCCRateApproval();
            ////    })
            ////});
#endif

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SelectDCCCurrencyDialog CASE2",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        SelectDCCCurrency(DialogCase.CASE2);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SelectDCCCurrencyDialog CASE1",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        SelectDCCCurrency(DialogCase.CASE1);
            //    })
            //});

            #endregion

#endif
            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SelectPaymentModeDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSelectPaymentModeDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SelectApplicationTypeDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSelectApplicationTypeDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SelectProcessorDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSelectProcessorDialog();
            //    })
            //});
        }

        void InitSetupDataFlow()
        {

#if true    // 

            #region Setup Flow

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"TMSResultDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowTMSResultDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SetupMerchantAccess",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSetupMerchantAccessDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"ShellStandardSetupDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowShellStandardSetupDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"StandardSetupDialog_PullConnections",
            //    RightIconResName = "StandardSetupDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowPullConnections();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"StandardSetupDialog_PrintHeaderSetup",
            //    RightIconResName = "StandardSetupDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowPrintHeaderSetup();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"StandardSetupDialog_TerminalInfo",
            //    RightIconResName = "StandardSetupDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowTerminalInfo();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"StandardSetupDialog_SecurityInfo",
            //    RightIconResName = "StandardSetupDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSecurityInfo();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"StandardSetupDialog_MerchantInfo",
            //    RightIconResName = "StandardSetupDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        MerchantInfo();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"MenuDialog_SetupInfo",
            //    RightIconResName = "MenuDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        SetupInfo();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"MenuDialog_SetupMenu",
            //    RightIconResName = "MenuDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        SetupMenu();
            //    })
            //});

            #endregion

#endif

        }

        void InitReportFlowData()
        {
#if true    //  

            #region Report Flow

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SalesShiftDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowSalesShiftDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MenuDialog_SelectPaymentMethod",
                RightIconResName = "SelectPaymentMethod",
                ItemAction = new Action(() =>
                {
                    ShowSelectPaymentMethod();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ShiftEnterDateRangeDialog",
                RightIconResName = "ShiftEnterDateRangeDialog",
                ItemAction = new Action(() =>
                {
                    ShowShiftEnterDateRangeDialog();
                })
            });

            #endregion

#endif
        }

        void InitPreauthFlowData()
        {

#if true   //  

            #region Preauth Flow


            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"PreAuthCompleteConfirmationDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        PreAuthCompleteConfirmation();
            //    })
            //});

            _lData.Add(new ScreenViewModel()
            {
                Title = $"PreAuthCompletePreAuthDetailsDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowPreAuthCompletePreAuthDetailsDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"GeneratePreauthQrCodeDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowGeneratePreauthQrCodeDialog();
                })
            });

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"IdPhotoCaptureDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        PreAuthIdPhotoCapture();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"PreAuthReferencesDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowCommonCustomerDetailsMenu_PreAuthReferencesDialog();
            //    })
            //});

            ////not used, khong co trong app
#if false
            _lData.Add(new ScreenViewModel()
            {
                Title = $"ConfirmPreauthAutoTopUpDialog",
                RightIconResName = "ConfirmPreauthAutoTopUpDialog",
                ItemAction = new Action(() =>
                {
                    ShowConfirmPreauthAutoTopUpDialog();
                })
            });
#endif

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"ListPaymentDialog",
            //    RightIconResName = "ListPaymentDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ListPaymentRecordDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"PreAuthCompletePreAuthInfoDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowPreAuthCompletePreAuthInfoDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"ListPaymentDialog",
            //    RightIconResName = "list_payment_dialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowListPaymentDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"PreAuthCompleGetNewAmountDialog PreAuthPartial CASE01",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        PreAuthItemGetNewAmount(DialogCase.CASE1);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"PreAuthCompleGetNewAmountDialog PreAuthComplete CASE02",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        PreAuthItemGetNewAmount(DialogCase.CASE2);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"PreAuthCompleGetNewAmountDialog PreAuthPartial CASE03",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        PreAuthItemGetNewAmount(DialogCase.CASE3);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"PreAuthEnterAmountDialog CASE1",
            //    RightIconResName = "preauth_enter_amount_dialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowPreAuthEnterAmountDialog(DialogCase.CASE1);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"PreAuthEnterAmountDialog CASE2",
            //    RightIconResName = "preauth_enter_amount_dialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowPreAuthEnterAmountDialog(DialogCase.CASE2);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"FindPurchaseOptionDialog",
            //    RightIconResName = "find_purchase_option",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSearchOptions();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"CancelPreAuthConfirmDialog",
            //    RightIconResName = "PreAuthCancelDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowCancelPreAuthConfirmDialog();
            //    })
            //});

            #endregion

#endif

        }

        void InitRefundFlowData()
        {

#if true    // 

            #region Refund flow

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"GetAmountRefundAlipayWeChatDialog",
            //    RightIconResName = "GetAmountRefundAlipayWeChatDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowGetAmountRefundAlipayWeChatDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RefundPurchaseInfoDialog",
            //    RightIconResName = "RefundPurchaseInfoDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRefundPurchaseInfoDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SearchFilterOptionsDialog",
            //    RightIconResName = "SearchFilterOptionsDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSearchFilterOptionsDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RefundOptionsDialog",
            //    RightIconResName = "RefundOptionsDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        RefundOptions();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"REFUND_SELECT_TYPE_DIALOG",
            //    RightIconResName = "REFUND_SELECT_TYPE_DIALOG",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRefundTypes();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"FindPurchaseOptionDialog_CASE01",
            //    RightIconResName = "FindPurchaseOptionDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowFindPurchaseOptionDialog(DialogCase.CASE1);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"FindPurchaseOptionDialog_CASE02",
            //    RightIconResName = "FindPurchaseOptionDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowFindPurchaseOptionDialog(DialogCase.CASE2);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"ManualScanQRCodeDialog",
            //    RightIconResName = "ManualScanQRCodeDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowManualScanQRCodeDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"ListPaymentDialog",
            //    RightIconResName = "ListPaymentDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowListPaymentDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RefundPurchaseListItemsDialog",
            //    RightIconResName = "RefundPurchaseListItemsDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRefundPurchaseListItemsDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RefundReasonDialog",
            //    RightIconResName = "RefundReasonDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRefundReasonDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"AdvancedSearchDialog",
            //    RightIconResName = "AdvancedSearchDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowAdvancedSearchDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"GetAmountRefundAlipayWeChatDialog 01",
            //    RightIconResName = "GetAmountRefundAlipayWeChatDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowGetAmountRefundAlipayWeChatDialog_01();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"GetAmountRefundAlipayWeChatDialog 02",
            //    RightIconResName = "GetAmountRefundAlipayWeChatDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowGetAmountRefundAlipayWeChatDialog_02();
            //    })
            //});


            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RefundSearchDetailDialog",
            //    RightIconResName = "RefundSearchDetailDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRefundSearchDetailDialog();
            //    })
            //});


            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RefundListCardDialog",
            //    RightIconResName = "RefundListCardDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRefundListCardDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RefundNFCDialog",
            //    RightIconResName = "RefundNFCDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRefundNFCDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RefundSeachResultDialog",
            //    RightIconResName = "RefundSeachResultDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowRefundSeachResultDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"AccessCodeEnterDialog",
            //    RightIconResName = "AccessCodeEnterDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        GetRefundAccessCode();
            //    })
            //});

            #endregion

#endif

        }

        void InitMotoFlowData()
        {

#if true    //

            #region MOTO FLOW

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SelectMoto",
                RightIconResName = "select_moto",
                ItemAction = new Action(() =>
                {
                    ShowSelectMoto();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SelectDate",
                RightIconResName = "select_date",
                ItemAction = new Action(() =>
                {
                    ShowSelectDate();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"EntryExpiryDateDialog",
                RightIconResName = "EntryExpiryDateDialog",
                ItemAction = new Action(() =>
                {
                    ShowEntryExpiryDateDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"EntryCVVDialog",
                RightIconResName = "EntryCVVDialog",
                ItemAction = new Action(() =>
                {
                    ShowEntryCVVDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"StandardSetupDialog",
                RightIconResName = "StandardSetupDialog",
                ItemAction = new Action(() =>
                {
                    ShowStandardSetupDialog();
                })
            });
            #endregion
#endif

        }


        void InitSettleReprintFlowData()
        {

#if true    //    

            #region Settlement & Reprint

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SearchPaymentByRRNDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowSearchPaymentByRRNDialog();
                })
            });

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"PrintPreviewDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowPrintPreviewDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SettlementApprovalDialog",
            //    RightIconResName = "SettlementApprovalDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        SettlementApproval();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SettlementApprovalDialog CASE1",
            //    RightIconResName = "SettlementApprovalDialog_CASE1",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSettlementApprovalDialog(DialogCase.CASE1);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SettlementApprovalDialog CASE2",
            //    RightIconResName = "SettlementApprovalDialog_CASE2",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSettlementApprovalDialog(DialogCase.CASE2);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"Settlement Options",
            //    RightIconResName = "settlement_select_options",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSettlementOptions();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"Reprint Options",
            //    RightIconResName = "reprint_options",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowReprintOptions();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SettlementGetDateDialog",
            //    RightIconResName = "settlement_get_date_dialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSettlementGetDateDialog();
            //    })
            //});

            #endregion
#endif
        }

        void InitDonationFlowData()
        {

#if true   // 
            #region Donation Flow

            _lData.Add(new ScreenViewModel()
            {
                Title = $"DonationAmountEnterDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowDonationAmountEnterDialog();
                })
            });

            // khong co trong v2
            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"StandaloneSelectDonationAmountDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowStandaloneSelectDonationAmountDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DonationRequestCardDialog CASE1",
            //    RightIconResName = "RequestCardDialog_CASE1",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDonationRequestCardDialog(DialogCase.CASE1);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DonationRequestCardDialog CASE2",
            //    RightIconResName = "RequestCardDialog_CASE2",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDonationRequestCardDialog(DialogCase.CASE2);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DonationRequestCardDialog CASE3",
            //    RightIconResName = "RequestCardDialog_CASE3",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDonationRequestCardDialog(DialogCase.CASE3);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DonationRequestCardDialog CASE4",
            //    RightIconResName = "RequestCardDialog_CASE4",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDonationRequestCardDialog(DialogCase.CASE4);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DonationRequestCardDialog CASE5",
            //    RightIconResName = "RequestCardDialog_CASE5",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDonationRequestCardDialog(DialogCase.CASE5);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DonationRequestCardDialog CASE6",
            //    RightIconResName = "RequestCardDialog_CASE6",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDonationRequestCardDialog(DialogCase.CASE6);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DonationRequestCardDialog CASE7",
            //    RightIconResName = "RequestCardDialog_CASE7",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDonationRequestCardDialog(DialogCase.CASE7);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DonationRequestCardDialog CASE8",
            //    RightIconResName = "RequestCardDialog_CASE8",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDonationRequestCardDialog(DialogCase.CASE8);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DonationReceiptOptionsDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDonationReceiptOptionsDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SelectOptionDialog",
            //    RightIconResName = "SelectOptionDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDonationSelectOptionDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DonationSelectAmountDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDonationSelectAmountDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DonationAdvertisingDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDonationAdvertising();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"DonationEnterAccessCodeDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowDonationEnterAccessCodeDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SelectDonationDialog",
            //    RightIconResName = "select_donation",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSelectDonationDialog();
            //    })
            //});

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SelectCharityDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowSelectCharityDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SelectOtherCharityDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowSelectOtherCharityDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"PaymenDonationsDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowPaymenDonationsDialog();
                })
            });

            #endregion
#endif

        }

        void InitGiftCardFlowData()
        {
            _lData.Add(new ScreenViewModel()
            {
                Title = $"GiftCardActionOptions",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowGiftCardActionOptions();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"GiftRechargeReferenceDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowGiftRechargeReferenceDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"GiftRechargePaymentDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowGiftRechargePaymentDialog();
                })
            });
        }

        #region InitializeCommonData
        private void InitializeCommonData()
        {

#if false // khong co trong v2
            
            #region Customer 
            
            _lData.Add(new ScreenViewModel()
            {
                Title = $"SendReceiptCustomerDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowSendReceiptCustomerDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"AddNoteDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowAddNoteDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ReviewCustomerDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowReviewCustomerDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SelectCustomerDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowSelectCustomerDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"AddCustomerDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowAddCustomerDialog();
                })
            });

            #endregion
#endif

#if false
            #region EZIPAY Flow

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"EzipayManagers",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowEzipayManagers();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"EzipayTransactions",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowEzipayTransactions();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"MessageDialog GiftRedeem",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowMessageDialogGiftRedeem();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"MessageDialog GiftCardSale",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowMessageDialogGiftCardSale();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"MessageDialog GiftCardBalance",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowMessageDialogGiftCardBalance();
            //    })
            //});

            _lData.Add(new ScreenViewModel()
            {
                Title = $"EntryCardNumberDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowManualEntryCardNumberDialog();
                })
            });

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SoftKeyboardInputDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowSoftKeyboardInputDialog();
            //    })
            //});

            #endregion
#endif

#if false // 
            #region Mini Donation Flow

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MiniDonationEnterAmountDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniDonationEnterAmountDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"StandardSetupDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniDonationEditAmountMenuDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MenuDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniDonationSetupMenuDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MiniEnterAccessCodeDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniEnterAccessCodeDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ApprovalDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniApprovalDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ProcessMessageDialog CASE1",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniProcessMessageDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ProcessMessageDialog CASE2",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniProcessMessageDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ProcessMessageDialog CASE3",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniProcessMessageDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ProcessMessageDialog CASE4",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniProcessMessageDialog(DialogCase.CASE4);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MiniEnterPinDialog CASE1",
                RightIconResName = "EnterPinDialog_CASE1",
                ItemAction = new Action(() =>
                {
                    ShowMiniEnterPinDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MiniEnterPinDialog CASE2",
                RightIconResName = "EnterPinDialog_CASE2",
                ItemAction = new Action(() =>
                {
                    ShowMiniEnterPinDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MiniEnterPinDialog CASE3",
                RightIconResName = "EnterPinDialog_CASE3",
                ItemAction = new Action(() =>
                {
                    ShowMiniEnterPinDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MiniEnterPinDialog CASE4",
                RightIconResName = "EnterPinDialog_CASE4",
                ItemAction = new Action(() =>
                {
                    ShowMiniEnterPinDialog(DialogCase.CASE4);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MiniDynamicOptionDialog CASE1",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniDynamicOptionDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MiniDynamicOptionDialog CASE2",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniDynamicOptionDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MiniDynamicOptionDialog CASE3",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniDynamicOptionDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE7",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniRequestCardDialog(DialogCase.CASE7);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE6",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniRequestCardDialog(DialogCase.CASE6);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE5",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniRequestCardDialog(DialogCase.CASE5);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE4",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniRequestCardDialog(DialogCase.CASE4);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE3",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniRequestCardDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE2",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniRequestCardDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"RequestCardDialog CASE1",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniRequestCardDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"MiniDonationSelectAmountDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowMiniDonationSelectAmountDialog();
                })
            });

            #endregion
#endif

#if false   // 
            #region Id Check Flow

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckIdNotificationDialog CASE2",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckIdNotificationDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckIdNotificationDialog CASE1",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckIdNotificationDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckIdResultDialog CASE10",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckIdResultDialog(DialogCase.CASE10);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckIdResultDialog CASE9",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckIdResultDialog(DialogCase.CASE9);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckIdResultDialog CASE8",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckIdResultDialog(DialogCase.CASE8);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckIdResultDialog CASE7",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckIdResultDialog(DialogCase.CASE7);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckIdResultDialog CASE6",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckIdResultDialog(DialogCase.CASE6);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckIdResultDialog CASE5",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckIdResultDialog(DialogCase.CASE5);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckIdResultDialog CASE4",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckIdResultDialog(DialogCase.CASE4);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckIdResultDialog CASE3",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckIdResultDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckIdResultDialog CASE2",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckIdResultDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckIdResultDialog CASE1",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckIdResultDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckIdScanQRCodeDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckIdScanQRCodeDialog();
                })
            });

            #endregion
#endif

#if false   // 
            #region Epay Multi Issue
            
            _lData.Add(new ScreenViewModel()
            {
                Title = $"VoucherOptions",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowVoucherOptions();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"EpayProducts",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowEpayProducts();
                })
            });

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"EpayConfirmationDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowEpayConfirmationDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"EpayReviewPaymentDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowEpayReviewPaymentDialog();
            //    })
            //});

            #endregion

#endif

#if false   // 
            #region Unattended Flow

            this.DialogBuilder.IsShowHeader = false;

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SelectDCCCurrencyDialog CASE2 Unattended",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        SelectDCCCurrency(DialogCase.CASE2);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"SelectDCCCurrencyDialog CASE1",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        SelectDCCCurrency(DialogCase.CASE1);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RequestAliPayWechatDialog1_None",
            //    RightIconResName = "RequestAliPayWechatDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowUnattendedRequestAliPayWeChatDialog("abcdef1234567889", true, true, Entities.ResultStatus.None);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RequestAliPayWechatDialog2_Declined",
            //    RightIconResName = "RequestAliPayWechatDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowUnattendedRequestAliPayWeChatDialog("abcdef1234567889", true, true, Entities.ResultStatus.Declined);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RequestAliPayWechatDialog3_Running",
            //    RightIconResName = "RequestAliPayWechatDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowUnattendedRequestAliPayWeChatDialog("abcdef1234567889", true, true, Entities.ResultStatus.Running);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"RequestAliPayWechatDialog4_Approval",
            //    RightIconResName = "RequestAliPayWechatDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowUnattendedRequestAliPayWeChatDialog("abcdef1234567889", true, true, Entities.ResultStatus.Approval);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"UnattendAdvertisingDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowUnattendAdvertisingDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"UnattendedGetAmountDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowUnattendedGetAmountDialog(DialogCase.CASE1);
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"UnattendedVendingStoreDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowUnattendedVendingStoreDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"UnattendedApprovalDialog",
            //    RightIconResName = "",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowUnattendedApprovalDialog();
            //    })
            //});

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedReviewTransDialog fuel",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedReviewTransDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedReviewTransDialog ev",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedReviewTransDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedReceiptOptionDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedReceiptOptionDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedDCCConfirmation",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedDCCConfirmation();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedSelectDCCCurrency",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedSelectDCCCurrency();
                })
            });


            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedProcessMessageDialog CASE1",
                RightIconResName = "ProcessMessageDialog_CASE1",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedProcessMessageDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedProcessMessageDialog CASE2",
                RightIconResName = "ProcessMessageDialog_CASE2",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedProcessMessageDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedProcessMessageDialog CASE3",
                RightIconResName = "ProcessMessageDialog_CASE3",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedProcessMessageDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedProcessMessageDialog CASE4",
                RightIconResName = "ProcessMessageDialog_CASE4",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedProcessMessageDialog(DialogCase.CASE4);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedRequestCardDialog CASE1",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedRequestCardDialog(DialogCase.CASE1);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedRequestCardDialog CASE2",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedRequestCardDialog(DialogCase.CASE2);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedRequestCardDialog CASE3",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedRequestCardDialog(DialogCase.CASE3);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedRequestCardDialog CASE4",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedRequestCardDialog(DialogCase.CASE4);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedRequestCardDialog CASE5",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedRequestCardDialog(DialogCase.CASE5);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedRequestCardDialog CASE6",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedRequestCardDialog(DialogCase.CASE6);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedRequestCardDialog CASE7",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedRequestCardDialog(DialogCase.CASE7);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedRequestCardDialog CASE8",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedRequestCardDialog(DialogCase.CASE8);
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SelectManagerMenu",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowSelectManagerMenu();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"UnattendedSingleUserLoginDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowUnattendedSingleUserLoginDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SelectUnattendedMode",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowSelectUnattendedMode();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"AttendedMenu",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowAttendedMenu();
                })
            });

            this.DialogBuilder.IsShowHeader = true;

            #endregion
#endif

#if false    // 
            #region Help Flow 

            _lData.Add(new ScreenViewModel()
            {
                Title = $"HelpQRDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowHelpQRDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"HelpDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowHelpDialog();
                })
            });

            #endregion
#endif


#if false // 

            #region Table Flow

            _lData.Add(new ScreenViewModel()
            {
                Title = $"CheckItemsDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowCheckItemsDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"StandardSetupDialog_EditTicket",
                RightIconResName = "EditTicket",
                ItemAction = new Action(() =>
                {
                    EditTicket();
                })
            });
            

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SelectTablePayTicketDialog",
                RightIconResName = "SelectTablePayTicketDialog",
                ItemAction = new Action(() =>
                {
                    ShowSelectTablePayTicketsDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SelectGuestAccountDialog",
                RightIconResName = "SelectGuestAccountDialog",
                ItemAction = new Action(() =>
                {
                    ShowSelectGuestAccountDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"GuestBalanceDialog",
                RightIconResName = "GuestBalanceDialog",
                ItemAction = new Action(() =>
                {
                    ShowGuestBalanceDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SplitPayDialog",
                RightIconResName = "SplitPayDialog",
                ItemAction = new Action(() =>
                {
                    ShowSplitPayDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"IncreaseSplitDialog",
                RightIconResName = "IncreaseSplitDialog",
                ItemAction = new Action(() =>
                {
                    ShowIncreaseSplitDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"TicketSearchOptionsDialog",
                RightIconResName = "",
                ItemAction = new Action(() =>
                {
                    ShowTicketSearchOptionsDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ReviewPaymentDialog",
                RightIconResName = "ReviewPaymentDialog",
                ItemAction = new Action(() =>
                {
                    ShowReviewPaymentDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SplitReviewPaymentsDialog",
                RightIconResName = "SplitReviewPaymentsDialog",
                ItemAction = new Action(() =>
                {
                    ShowSplitReviewPaymentsDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"ConfirmClosingTableDialog",
                RightIconResName = "ConfirmClosingTableDialog",
                ItemAction = new Action(() =>
                {
                    ShowConfirmClosingTableDialog();
                })
            });

            _lData.Add(new ScreenViewModel()
            {
                Title = $"SelectOptionDialog",
                RightIconResName = "SelectOptionDialog",
                ItemAction = new Action(() =>
                {
                    ShowSelectOptionDialog();
                })
            });

            #endregion

#endif

#if false // 

            #region Customer Display

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"CustomerDisplayGetCashOutDialog",
            //    RightIconResName = "CustomerDisplayGetCashOutDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowCustomerDisplayGetCashOutDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"AuthenticatingDialog",
            //    RightIconResName = "AuthenticatingDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowAuthenticatingDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"BasketItemReviewDialog",
            //    RightIconResName = "BasketItemReviewDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowBasketItemReviewDialog();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"CustomerAuthenticateOptions",
            //    RightIconResName = "CustomerAuthenticateOptions",
            //    ItemAction = new Action(() =>
            //    {
            //        CustomerAuthenticateOptions();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"BasketItemSelectOfferDialog",
            //    RightIconResName = "BasketItemSelectOfferDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        BasketItemSelectOffer();
            //    })
            //});

            //_lData.Add(new ScreenViewModel()
            //{
            //    Title = $"CustomerDisplayRequestCardDialog",
            //    RightIconResName = "CustomerDisplayRequestCardDialog",
            //    ItemAction = new Action(() =>
            //    {
            //        ShowCusDisplayRequestCardDialog(DialogCase.CASE1);
            //    })
            //});

            #endregion
#endif

            InitCommonDialogsData(); //// 

            InitPurchaseMainFlowData(); //// 

            //InitRequestCardData(); //

            //InitSetupDataFlow(); //

            //InitReportFlowData();//

            //InitRefundFlowData();//

            //InitPreauthFlowData(); //

            //InitMotoFlowData();//

            //InitSettleReprintFlowData();// 

            //InitCustomerDetailFlowData(); //CustomerDetail// 

            //InitDonationFlowData();//  // 

            //InitSplitPayData(); // SplitPay Flow 

            //InitMutiTenderFlowData(); //MutiTender

            //InitGiftCardFlowData();

        }
        #endregion

    }
}
