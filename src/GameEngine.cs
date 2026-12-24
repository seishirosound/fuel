using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using FuelCardTerminal.Models;

namespace FuelCardTerminal
{
    /// <summary>Состояния сценария визуальной новеллы.</summary>
    public enum GameState
    {
        FuelChoice,
        PaymentChoice,
        CardInput,
        InsufficientFunds,
        ReadyToPay,
        CashierLostCard,
        AccountantGreeting,
        Terms,
        CardIssued,
        Printing,
        Completed,
        ShiftClosed
    }

    /// <summary>Снимок состояния сценария для отрисовки в MainForm.</summary>
    public class GameView
    {
        public GameState State { get; set; }
        public string SceneImage { get; set; }
        public string Speaker { get; set; }
        public string Dialogue { get; set; }
        public string Status { get; set; }
        public string TotalText { get; set; }

        public bool ShowFuelButtons { get; set; }
        public bool ShowPaymentButtons { get; set; }
        public bool ShowCardInput { get; set; }
        public bool ShowCardList { get; set; }
        public bool ShowCheckButton { get; set; }
        public bool ShowTopUpButton { get; set; }
        public bool ShowPayButton { get; set; }
        public bool ShowGoAccountantButton { get; set; }
        public bool ShowLostProcedureButton { get; set; }
        public bool ShowNominalButtons { get; set; }
        public bool ShowReturnToCashierButton { get; set; }
        public bool ShowNewOperationButton { get; set; }
        public bool ShowReceiptButton { get; set; }
        public bool ShowOpenShiftButton { get; set; }

        public List<FuelCard> CardOptions { get; set; }

        public GameView()
        {
            SceneImage = string.Empty;
            Speaker = string.Empty;
            Dialogue = string.Empty;
            Status = string.Empty;
            TotalText = string.Empty;
            CardOptions = new List<FuelCard>();
        }
    }

    /// <summary>
    /// Сценарный движок визуальной новеллы: ветки выбора топлива, оплаты
    /// по карте, пополнения баланса, утери карты и печати чека.
    /// </summary>
    public class GameEngine
    {
        private const string OperatorName = "Мио";

        private readonly TerminalController controller;
        private readonly PictureBox animationBox;
        private readonly Random random;

        private GameState state;
        private string selectedFuel;
        private FuelCard activeCard;
        private bool newCardIssued;
        private string notice;
        private bool noticeIsError;

        public GameEngine(TerminalController controller, PictureBox animationBox)
        {
            if (controller == null)
            {
                throw new ArgumentNullException("controller");
            }

            this.controller = controller;
            this.animationBox = animationBox;
            this.random = new Random();
            this.state = GameState.FuelChoice;
            this.selectedFuel = string.Empty;
            this.notice = string.Empty;
            this.newCardIssued = false;
            this.controller.PrintCompleted += Controller_PrintCompleted;
        }

        public event EventHandler Updated;

        public GameState State { get { return state; } }

        public bool NewCardIssued { get { return newCardIssued; } }

        public string SelectedFuel { get { return selectedFuel; } }

        public FuelCard ActiveCard { get { return activeCard; } }

        public TerminalController Controller { get { return controller; } }

        /// <summary>Запускает смену и выводит первый вопрос Мио о марке топлива.</summary>
        public void Start()
        {
            ResetSession();
            controller.OpenShift(OperatorName);
            state = GameState.FuelChoice;
            Notify();
        }

        /// <summary>Шаг 1. Выбор марки топлива (92, 95, Дизель).</summary>
        public void ChooseFuel(string fuel)
        {
            if (state != GameState.FuelChoice || string.IsNullOrWhiteSpace(fuel))
            {
                return;
            }

            selectedFuel = fuel.Trim();
            notice = string.Empty;
            noticeIsError = false;
            state = GameState.PaymentChoice;
            controller.PlayBeep();
            Notify();
        }

        /// <summary>Шаг 2. Ответ на вопрос «Мяу, оплата по топливной карте?».</summary>
        public void ChoosePayment(bool byCard)
        {
            if (state != GameState.PaymentChoice)
            {
                return;
            }

            notice = string.Empty;
            noticeIsError = false;
            if (byCard)
            {
                state = GameState.CardInput;
                controller.PlayBeep();
            }
            else
            {
                state = GameState.CashierLostCard;
            }

            Notify();
        }

        /// <summary>Переход от кассира к бухгалтеру Алисе.</summary>
        public void GoToAccountant()
        {
            if (state != GameState.CashierLostCard)
            {
                return;
            }

            state = GameState.AccountantGreeting;
            controller.HideDocument();
            controller.PlayBeep();
            Notify();
        }

        /// <summary>Кнопка «Блокировка утерянной карты и заведение новой».</summary>
        public void BeginLostCardProcedure()
        {
            if (state != GameState.AccountantGreeting)
            {
                return;
            }

            controller.PrepareLostCardReplacement();
            controller.ShowTerms();
            notice = string.Empty;
            noticeIsError = false;
            state = GameState.Terms;
            controller.PlayBeep();
            Notify();
        }

        /// <summary>Выбор номинала новой карты: 500, 1000 или 3000 ₽.</summary>
        public void SelectNominal(string nominal)
        {
            if (state != GameState.Terms)
            {
                return;
            }

            FuelCard card = controller.SelectNominal(nominal);
            if (card == null)
            {
                notice = "Не удалось выпустить карту выбранного номинала. Попробуй ещё раз.";
                noticeIsError = true;
                controller.PlayError();
                Notify();
                return;
            }

            activeCard = card;
            newCardIssued = true;
            notice = string.Empty;
            noticeIsError = false;
            controller.HideDocument();
            controller.PlayBeep();
            state = GameState.CardIssued;
            Notify();
        }

        /// <summary>Возврат на кассу с флагом newCardIssued = true и печать чека.</summary>
        public void ReturnToCashier()
        {
            if (state != GameState.CardIssued || activeCard == null)
            {
                return;
            }

            bool paid = controller.PayAndActivate("Новая карта");
            if (!paid)
            {
                notice = "Оплата новой карты не подтвердилась. Попробуй ещё раз.";
                noticeIsError = true;
                controller.PlayError();
                Notify();
                return;
            }

            BeginPrinting();
        }

        /// <summary>Шаг 3. Ввод номера карты и случайная проверка баланса.</summary>
        public void CheckCard(string code)
        {
            if (state != GameState.CardInput)
            {
                return;
            }

            notice = string.Empty;
            noticeIsError = false;
            string value = (code ?? string.Empty).Trim();

            if (!IsValidCardCode(value))
            {
                notice = "Хозяин, номер карты должен состоять из 4–12 цифр.";
                noticeIsError = true;
                controller.PlayError();
                Notify();
                return;
            }

            FuelCard card = controller.SelectNominal(value);
            if (card == null)
            {
                notice = "Такую карту не нашла: проверь номер или выбери демо-карту из списка.";
                noticeIsError = true;
                controller.PlayError();
                Notify();
                return;
            }

            activeCard = card;
            bool sufficient = random.Next(100) < 55;
            if (sufficient)
            {
                if (card.Balance < card.Nominal)
                {
                    card.TopUp(card.Nominal - card.Balance);
                }

                bool paid = controller.PayAndActivate("Топливная карта");
                if (paid)
                {
                    notice = string.Empty;
                    noticeIsError = false;
                    BeginPrinting();
                }
                else
                {
                    notice = "Оплата не прошла. Попробуй ещё раз, хозяин.";
                    noticeIsError = true;
                    controller.PlayError();
                    Notify();
                }
            }
            else
            {
                state = GameState.InsufficientFunds;
                controller.PlayError();
                Notify();
            }
        }

        /// <summary>Кнопка «Пополнить баланс карты» в ветке нехватки средств.</summary>
        public void TopUpBalance()
        {
            if (state != GameState.InsufficientFunds || activeCard == null)
            {
                return;
            }

            decimal missing = activeCard.Nominal - activeCard.Balance;
            if (missing <= 0m)
            {
                missing = activeCard.Nominal;
            }

            activeCard.TopUp(missing);
            controller.PlayBeep();
            notice = string.Empty;
            noticeIsError = false;
            state = GameState.ReadyToPay;
            Notify();
        }

        /// <summary>Кнопка «Оплатить» после пополнения баланса.</summary>
        public void Pay()
        {
            if (state != GameState.ReadyToPay || activeCard == null)
            {
                return;
            }

            if (activeCard.Balance < activeCard.Nominal)
            {
                activeCard.TopUp(activeCard.Nominal - activeCard.Balance);
            }

            bool paid = controller.PayAndActivate("Топливная карта");
            if (!paid)
            {
                notice = "Оплата не прошла. Проверь баланс и попробуй снова.";
                noticeIsError = true;
                controller.PlayError();
                Notify();
                return;
            }

            BeginPrinting();
        }

        /// <summary>Завершение анимации печати: переход к сцене с чеком в руках.</summary>
        private void Controller_PrintCompleted(object sender, EventArgs e)
        {
            if (state != GameState.Printing)
            {
                return;
            }

            state = GameState.Completed;
            notice = string.Empty;
            noticeIsError = false;
            Notify();
        }

        private void BeginPrinting()
        {
            state = GameState.Printing;
            notice = string.Empty;
            noticeIsError = false;

            try
            {
                controller.StartPrintAnimation(animationBox);
            }
            catch
            {
                // Если анимация недоступна, операция всё равно завершается корректно.
                state = GameState.Completed;
            }

            Notify();
        }

        /// <summary>Начать новую операцию после выдачи чека.</summary>
        public void NewOperation()
        {
            if (state == GameState.Printing)
            {
                return;
            }

            controller.CancelOperation();
            controller.HideDocument();
            ResetSession();
            state = GameState.FuelChoice;
            controller.PlayBeep();
            Notify();
        }

        /// <summary>Отмена текущей операции (Escape). Во время печати отмена запрещена.</summary>
        public void CancelCurrent()
        {
            if (state == GameState.Printing)
            {
                notice = "Чек уже печатается, хозяин! Подожди секунду.";
                noticeIsError = false;
                Notify();
                return;
            }

            if (state == GameState.ShiftClosed)
            {
                return;
            }

            if (state == GameState.FuelChoice)
            {
                notice = string.Empty;
                noticeIsError = false;
                Notify();
                return;
            }

            controller.CancelOperation();
            controller.HideDocument();
            ResetSession();
            state = GameState.FuelChoice;
            notice = "Операция отменена. Какой тебе бензин, хозяин?";
            controller.PlayBeep();
            Notify();
        }

        /// <summary>Закрытие смены с формированием отчёта.</summary>
        public void CloseShift()
        {
            controller.CloseShift();
            ResetSession();
            state = GameState.ShiftClosed;
            Notify();
        }

        /// <summary>Открытие новой смены после закрытия.</summary>
        public void OpenNewShift()
        {
            if (state != GameState.ShiftClosed)
            {
                return;
            }

            controller.OpenShift(OperatorName);
            ResetSession();
            state = GameState.FuelChoice;
            Notify();
        }

        public void ShowReceipt()
        {
            controller.ShowReceipt();
            Notify();
        }

        public void ShowTermsDocument()
        {
            controller.ShowTerms();
            Notify();
        }

        public void ShowInstructions()
        {
            controller.ShowInstructions();
            Notify();
        }

        public void HideDocument()
        {
            controller.HideDocument();
            Notify();
        }

        /// <summary>Формирует снимок состояния для MainForm.UpdateView().</summary>
        public GameView GetView()
        {
            GameView view = new GameView();
            view.State = state;
            view.SceneImage = GetScenePath();
            view.Speaker = GetSpeaker();
            view.Dialogue = GetDialogue();
            view.Status = GetStatus();
            view.TotalText = GetTotalText();

            view.ShowFuelButtons = state == GameState.FuelChoice;
            view.ShowPaymentButtons = state == GameState.PaymentChoice;
            view.ShowCardInput = state == GameState.CardInput;
            view.ShowCardList = state == GameState.CardInput;
            view.ShowCheckButton = state == GameState.CardInput;
            view.ShowTopUpButton = state == GameState.InsufficientFunds;
            view.ShowPayButton = state == GameState.ReadyToPay;
            view.ShowGoAccountantButton = state == GameState.CashierLostCard;
            view.ShowLostProcedureButton = state == GameState.AccountantGreeting;
            view.ShowNominalButtons = state == GameState.Terms;
            view.ShowReturnToCashierButton = state == GameState.CardIssued;
            view.ShowNewOperationButton = state == GameState.Completed;
            view.ShowReceiptButton = state == GameState.Completed && controller.CurrentReceipt != null;
            view.ShowOpenShiftButton = state == GameState.ShiftClosed;

            if (state == GameState.CardInput)
            {
                view.CardOptions = controller.GetAvailableCards();
            }

            return view;
        }

        private void ResetSession()
        {
            activeCard = null;
            selectedFuel = string.Empty;
            newCardIssued = false;
            notice = string.Empty;
            noticeIsError = false;
        }

        private string GetScenePath()
        {
            switch (state)
            {
                case GameState.FuelChoice:
                case GameState.PaymentChoice:
                case GameState.CardInput:
                case GameState.InsufficientFunds:
                case GameState.ReadyToPay:
                case GameState.CashierLostCard:
                case GameState.ShiftClosed:
                    return controller.GetMediaPath("cashier_idle.png");
                case GameState.AccountantGreeting:
                case GameState.Terms:
                    return controller.GetMediaPath("accountant_report.png");
                case GameState.CardIssued:
                    return controller.GetMediaPath("accountant_card_hand.png");
                case GameState.Printing:
                    return null;
                case GameState.Completed:
                    return controller.GetMediaPath("cashier_receipt_hand.png");
                default:
                    return controller.GetMediaPath("cashier_idle.png");
            }
        }

        private string GetSpeaker()
        {
            switch (state)
            {
                case GameState.AccountantGreeting:
                case GameState.Terms:
                case GameState.CardIssued:
                    return "Алиса • бухгалтер";
                case GameState.ShiftClosed:
                    return "Терминал «Нефтяная»";
                default:
                    return "Мио • кассир";
            }
        }

        private string GetDialogue()
        {
            if (!string.IsNullOrEmpty(notice))
            {
                return notice;
            }

            CultureInfo ru = CultureInfo.GetCultureInfo("ru-RU");
            switch (state)
            {
                case GameState.FuelChoice:
                    return "Какой тебе бензин, хозяин?";
                case GameState.PaymentChoice:
                    return "Мяу, оплата по топливной карте?";
                case GameState.CardInput:
                    return "Введи номер топливной карты, хозяин, — я проверю баланс. Или выбери демо-карту из списка.";
                case GameState.InsufficientFunds:
                    return "Упс, у тебя не хватает денюшек. Пополни баланс карты, и я всё оформлю!";
                case GameState.ReadyToPay:
                    return "Баланс пополнен! Теперь нажми «Оплатить», хозяин.";
                case GameState.CashierLostCard:
                    return "Оу, зайка, ничего страшного, бухгалтер тебе её заблокирует и заведёт новую.";
                case GameState.AccountantGreeting:
                    return "Ня, чем могу помочь, хозяин?";
                case GameState.Terms:
                    return "Ознакомься с условиями и выбери номинал новой карты: 500, 1 000 или 3 000 ₽.";
                case GameState.CardIssued:
                    return "Новая карта на " + (activeCard == null ? "0" : activeCard.Nominal.ToString("N0", ru)) +
                           " ₽ готова! Утерянная карта заблокирована. Возвращайся на кассу, хозяин.";
                case GameState.Printing:
                    return "Активация топливной карты… Печатаю чек, мяу!";
                case GameState.Completed:
                    if (newCardIssued)
                    {
                        return "Готово! Новая карта активирована, чек твой, хозяин!";
                    }

                    return "Готово! Топливная карта активирована, чек твой, хозяин!";
                case GameState.ShiftClosed:
                    return "Смена закрыта. Отчёт сформирован и открыт справа.";
                default:
                    return string.Empty;
            }
        }

        private string GetStatus()
        {
            if (noticeIsError && !string.IsNullOrEmpty(notice))
            {
                return "Ошибка ввода • проверь данные";
            }

            CultureInfo ru = CultureInfo.GetCultureInfo("ru-RU");
            switch (state)
            {
                case GameState.FuelChoice:
                    return "Смена открыта • выберите топливо";
                case GameState.PaymentChoice:
                    return "Топливо: " + GetFuelTitle(selectedFuel) + " • способ оплаты";
                case GameState.CardInput:
                    return "Топливо: " + GetFuelTitle(selectedFuel) + " • введите номер карты";
                case GameState.InsufficientFunds:
                    return "Недостаточно средств • пополните баланс";
                case GameState.ReadyToPay:
                    return "Баланс пополнен • можно оплачивать";
                case GameState.CashierLostCard:
                    return "Утерянная карта • нужен бухгалтер";
                case GameState.AccountantGreeting:
                    return "Бухгалтерия • Алиса";
                case GameState.Terms:
                    return "Условия обслуживания • выбор номинала";
                case GameState.CardIssued:
                    return "Новая карта: " + (activeCard == null ? "—" : activeCard.Code) + " • " +
                           (activeCard == null ? "0" : activeCard.Nominal.ToString("N0", ru)) + " ₽";
                case GameState.Printing:
                    return "Печать чека…";
                case GameState.Completed:
                    return "Оплата прошла" +
                           (controller.CurrentReceipt == null ? string.Empty : " • чек № " + controller.CurrentReceipt.OrderNumber);
                case GameState.ShiftClosed:
                    return "Смена закрыта • отчёт сформирован";
                default:
                    return string.Empty;
            }
        }

        private string GetTotalText()
        {
            CultureInfo ru = CultureInfo.GetCultureInfo("ru-RU");
            if (controller.CurrentReceipt == null)
            {
                return 0m.ToString("N0", ru) + " ₽";
            }

            return controller.CurrentReceipt.Total.ToString("N0", ru) + " ₽";
        }

        private static string GetFuelTitle(string fuel)
        {
            if (fuel == "92")
            {
                return "АИ-92";
            }

            if (fuel == "95")
            {
                return "АИ-95";
            }

            if (fuel == "Дизель")
            {
                return "Дизель";
            }

            return "не выбрано";
        }

        private static bool IsValidCardCode(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length < 4 || value.Length > 12)
            {
                return false;
            }

            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] < '0' || value[i] > '9')
                {
                    return false;
                }
            }

            return true;
        }

        private void Notify()
        {
            EventHandler handler = Updated;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
