using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using FuelCardTerminal.Models;
using FuelCardTerminal.Modules;
using FuelCardTerminal.Services;

namespace FuelCardTerminal
{
    /// <summary>
    /// Центральный контроллер терминала. Связывает каталог карт, оплату,
    /// смену, анимацию печати, аудио и просмотр документов.
    /// Имена полей и методов соответствуют UML-диаграмме классов.
    /// </summary>
    public class TerminalController : IDisposable
    {
        private FuelCardCatalog catalog;
        private PaymentService payment;
        private ShiftService shift;
        private AnimationManager animation;
        private AudioNotifier audio;
        private InstructionViewer viewer;
        private SaleReceipt currentReceipt;

        private readonly string catalogPath;
        private int nextOrderNumber;
        private bool newCardIssued;
        private bool disposed;

        public TerminalController(string myauRoot, RichTextBox rtfDoc)
        {
            if (string.IsNullOrWhiteSpace(myauRoot))
            {
                throw new ArgumentException("Не указан путь к каталогу MYAU.", "myauRoot");
            }

            RootDirectory = myauRoot;
            MediaDirectory = Path.Combine(myauRoot, "media");
            HelpDirectory = Path.Combine(myauRoot, "help");
            catalogPath = Path.Combine(HelpDirectory, "cards.txt");
            nextOrderNumber = 1;
            newCardIssued = false;

            catalog = new FuelCardCatalog();
            catalog.LoadCatalog(catalogPath);
            payment = new PaymentService();
            shift = new ShiftService();
            animation = new AnimationManager(Path.Combine(MediaDirectory, "hint_frames"));
            animation.PrintCompleted += Animation_PrintCompleted;
            audio = new AudioNotifier(MediaDirectory);
            viewer = new InstructionViewer(rtfDoc, HelpDirectory);
        }

        /// <summary>Событие завершения покадровой анимации печати чека.</summary>
        public event EventHandler PrintCompleted;

        public string RootDirectory { get; private set; }

        public string MediaDirectory { get; private set; }

        public string HelpDirectory { get; private set; }

        public SaleReceipt CurrentReceipt { get { return currentReceipt; } }

        /// <summary>Флаг ветки утерянной карты: новая карта заведена и должна быть активирована.</summary>
        public bool NewCardIssued { get { return newCardIssued; } }

        public bool IsShiftOpen { get { return shift.IsShiftOpen; } }

        public string OperatorName { get { return shift.OperatorName; } }

        public decimal SalesSum { get { return shift.SalesSum; } }

        public bool IsDocumentVisible { get { return viewer.IsVisible; } }

        public string CurrentDocumentPath { get { return viewer.CurrentPath; } }

        public bool IsAnimationRunning { get { return animation.IsRunning; } }

        public string GetMediaPath(string fileName)
        {
            return Path.Combine(MediaDirectory, fileName ?? string.Empty);
        }

        /// <summary>
        /// Выбирает карту для операции. Если code — номинал 500/1000/3000,
        /// блокирует утерянную карту и заводит новую карту этого номинала.
        /// Если code — номер карты (4–12 цифр), возвращает карту из каталога
        /// или создаёт карту текущей сессии.
        /// </summary>
        public FuelCard SelectNominal(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return null;
            }

            string value = code.Trim();
            decimal nominal;
            bool isNominal = decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out nominal) ||
                             decimal.TryParse(value, NumberStyles.Number, CultureInfo.GetCultureInfo("ru-RU"), out nominal);

            if (isNominal && (nominal == 500m || nominal == 1000m || nominal == 3000m))
            {
                catalog.BlockLostCard();
                FuelCard newCard = catalog.CreateCard(nominal);
                newCard.TopUp(nominal);

                newCardIssued = true;
                payment.Reset();
                currentReceipt = new SaleReceipt(nextOrderNumber++);
                currentReceipt.PaymentType = "Новая карта";
                currentReceipt.AddCard(newCard);
                return newCard;
            }

            if (!IsValidCardCode(value))
            {
                return null;
            }

            FuelCard card = catalog.FindByCode(value);
            if (card == null)
            {
                card = catalog.FindOrCreate(value);
            }

            if (card == null || card.Status == "Заблокирована" || card.Status == "Утеряна")
            {
                return null;
            }

            newCardIssued = false;
            payment.Reset();
            currentReceipt = new SaleReceipt(nextOrderNumber++);
            currentReceipt.PaymentType = "Топливная карта";
            currentReceipt.AddCard(card);
            return card;
        }

        /// <summary>Блокирует утерянную карту перед оформлением новой.</summary>
        public FuelCard PrepareLostCardReplacement()
        {
            return catalog.BlockLostCard();
        }

        /// <summary>Проводит оплату текущего чека и активирует карты. При успехе звучит beep.</summary>
        public bool PayAndActivate(string method)
        {
            if (currentReceipt == null)
            {
                return false;
            }

            decimal total = currentReceipt.ComputeTotal();
            if (total <= 0m)
            {
                return false;
            }

            currentReceipt.PaymentType = method;
            if (!payment.Pay(total, method))
            {
                return false;
            }

            if (!payment.ConfirmActivation(currentReceipt))
            {
                return false;
            }

            if (shift.IsShiftOpen)
            {
                shift.RegisterSale(total);
            }

            audio.PlayBeep();
            return true;
        }

        /// <summary>Отменяет незавершённую операцию и возвращает каталог в исходное состояние.</summary>
        public void CancelOperation()
        {
            animation.StopAnimation();
            payment.Reset();
            currentReceipt = null;
            newCardIssued = false;
            catalog.LoadCatalog(catalogPath);
        }

        /// <summary>Показывает условия обслуживания и тарифы в rtfDoc.</summary>
        public void ShowTerms()
        {
            viewer.ShowTerms();
        }

        /// <summary>Показывает памятку оператору (instruction.txt) в rtfDoc.</summary>
        public void ShowInstructions()
        {
            viewer.LoadDocument(Path.Combine(HelpDirectory, "instruction.txt"));
        }

        /// <summary>Показывает текст текущего чека в rtfDoc.</summary>
        public void ShowReceipt()
        {
            if (currentReceipt != null)
            {
                viewer.ShowText(currentReceipt.GenerateReceiptText());
            }
        }

        public void HideDocument()
        {
            viewer.Hide();
        }

        /// <summary>Закрывает смену, останавливает анимацию и выводит отчёт в rtfDoc.</summary>
        public void CloseShift()
        {
            animation.StopAnimation();
            payment.Reset();
            currentReceipt = null;
            newCardIssued = false;
            shift.CloseShift();
            catalog.LoadCatalog(catalogPath);
            viewer.ShowText(shift.GetSalesReport());
        }

        /// <summary>Открывает новую смену (используется при старте и после закрытия смены).</summary>
        public void OpenShift(string operatorName)
        {
            animation.StopAnimation();
            payment.Reset();
            currentReceipt = null;
            newCardIssued = false;
            nextOrderNumber = 1;
            catalog.LoadCatalog(catalogPath);
            shift.OpenShift(operatorName);
            viewer.Hide();
            audio.PlayWelcome();
        }

        public void StartPrintAnimation(PictureBox pic)
        {
            animation.StartPrintAnimation(pic);
        }

        public void StopPrintAnimation()
        {
            animation.StopAnimation();
        }

        public List<FuelCard> GetAvailableCards()
        {
            return catalog.GetAvailableCards();
        }

        public List<FuelCard> GetNominals()
        {
            return catalog.GetNominals();
        }

        public void PlayWelcome()
        {
            audio.PlayWelcome();
        }

        public void PlayBeep()
        {
            audio.PlayBeep();
        }

        public void PlayError()
        {
            audio.PlayError();
        }

        private void Animation_PrintCompleted(object sender, EventArgs e)
        {
            EventHandler handler = PrintCompleted;
            if (handler != null)
            {
                handler(this, e);
            }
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

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            animation.PrintCompleted -= Animation_PrintCompleted;
            animation.Dispose();
            audio.Dispose();
        }
    }
}
