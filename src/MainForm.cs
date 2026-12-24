using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using FuelCardTerminal.CustomControls;
using FuelCardTerminal.Models;

namespace FuelCardTerminal
{
    /// <summary>
    /// Главная форма терминала: сцена визуальной новеллы, диалог, кнопки
    /// выбора, поле номера карты, список демо-карт и панель документов rtfDoc.
    /// </summary>
    public partial class MainForm : Form
    {
        private TerminalController controller;
        private GameEngine engine;

        private readonly Dictionary<string, Image> sceneCache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        private readonly List<string> cardOptionCodes = new List<string>();
        private string currentScenePath = string.Empty;
        private GameState lastState = (GameState)(-1);
        private bool isClosing;
        private bool pulseOn;

        public MainForm()
        {
            InitializeComponent();

            controller = new TerminalController(AssetPaths.MyauRoot, rtfDoc);
            engine = new GameEngine(controller, picHint);

            ApplyButtonStyles();
            WireEvents();
        }

        private void WireEvents()
        {
            engine.Updated += Engine_Updated;

            this.Load += MainForm_Load;
            this.FormClosing += MainForm_FormClosing;
            this.KeyDown += MainForm_KeyDown;

            trnAnimation.Tick += TrnAnimation_Tick;

            btnHelp.Click += btnHelp_Click;
            btnTerms.Click += btnTerms_Click;
            btnCloseShift.Click += btnCloseShift_Click;
            btnCloseDoc.Click += btnCloseDoc_Click;

            btnFuel92.Click += btnFuel_Click;
            btnFuel95.Click += btnFuel_Click;
            btnFuelDiesel.Click += btnFuel_Click;

            btnYes.Click += btnYes_Click;
            btnNoLost.Click += btnNoLost_Click;
            btnGoAccountant.Click += btnGoAccountant_Click;
            btnLostProcedure.Click += btnLostProcedure_Click;

            btnSelectNominal.Click += btnSelectNominal_Click;
            btnNominal500.Click += btnSelectNominal_Click;
            btnNominal1000.Click += btnSelectNominal_Click;
            btnNominal3000.Click += btnSelectNominal_Click;

            btnTopUp.Click += btnTopUp_Click;
            btnPay.Click += btnPay_Click;
            btnReturnToCashier.Click += btnReturnToCashier_Click;
            btnNewOperation.Click += btnNewOperation_Click;
            btnReceipt.Click += btnReceipt_Click;
            btnOpenShift.Click += btnOpenShift_Click;

            tbCardCode.KeyPress += tbCardCode_KeyPress;
            lbCards.SelectedIndexChanged += lbCards_SelectedIndexChanged;
        }

        private void ApplyButtonStyles()
        {
            Color white = Color.White;
            Color light = Color.FromArgb(255, 244, 251);

            // Основные действия — фирменный розовый.
            Color primaryBase = Color.FromArgb(200, 50, 120);
            Color primaryHover = Color.FromArgb(230, 73, 144);
            Color primaryPressed = Color.FromArgb(150, 34, 91);
            Color primaryBorder = Color.FromArgb(255, 157, 204);
            Color primaryFocus = Color.FromArgb(255, 208, 232);

            StyleButton(btnYes, primaryBase, primaryHover, primaryPressed, primaryBorder, primaryFocus, white, 16);
            StyleButton(btnPay, primaryBase, primaryHover, primaryPressed, primaryBorder, primaryFocus, white, 16);
            StyleButton(btnSelectNominal, primaryBase, primaryHover, primaryPressed, primaryBorder, primaryFocus, white, 16);
            StyleButton(btnNewOperation, primaryBase, primaryHover, primaryPressed, primaryBorder, primaryFocus, white, 16);
            StyleButton(btnOpenShift, primaryBase, primaryHover, primaryPressed, primaryBorder, primaryFocus, white, 16);
            StyleButton(btnReturnToCashier, primaryBase, primaryHover, primaryPressed, primaryBorder, primaryFocus, white, 16);
            StyleButton(btnCloseDoc, primaryBase, primaryHover, primaryPressed, primaryBorder, primaryFocus, white, 10);

            // Акцентные действия — фиолетовый.
            Color accentBase = Color.FromArgb(78, 44, 118);
            Color accentHover = Color.FromArgb(103, 61, 150);
            Color accentPressed = Color.FromArgb(56, 31, 86);
            Color accentBorder = Color.FromArgb(166, 121, 219);
            StyleButton(btnTopUp, accentBase, accentHover, accentPressed, accentBorder, primaryFocus, light, 16);
            StyleButton(btnGoAccountant, accentBase, accentHover, accentPressed, accentBorder, primaryFocus, light, 16);
            StyleButton(btnLostProcedure, accentBase, accentHover, accentPressed, accentBorder, primaryFocus, light, 18);
            StyleButton(btnNominal500, accentBase, accentHover, accentPressed, accentBorder, primaryFocus, light, 16);
            StyleButton(btnNominal1000, accentBase, accentHover, accentPressed, accentBorder, primaryFocus, light, 16);
            StyleButton(btnNominal3000, accentBase, accentHover, accentPressed, accentBorder, primaryFocus, light, 16);
            StyleButton(btnReceipt, accentBase, accentHover, accentPressed, accentBorder, primaryFocus, light, 16);

            // Марки топлива — собственные цвета.
            StyleButton(btnFuel92, Color.FromArgb(46, 78, 134), Color.FromArgb(63, 103, 170), Color.FromArgb(35, 60, 104), Color.FromArgb(119, 164, 234), Color.FromArgb(203, 224, 255), white, 16);
            StyleButton(btnFuel95, Color.FromArgb(184, 50, 114), Color.FromArgb(218, 74, 140), Color.FromArgb(140, 36, 87), Color.FromArgb(255, 157, 204), primaryFocus, white, 16);
            StyleButton(btnFuelDiesel, Color.FromArgb(39, 107, 101), Color.FromArgb(53, 138, 130), Color.FromArgb(29, 80, 75), Color.FromArgb(105, 201, 190), Color.FromArgb(196, 245, 240), white, 16);

            // Второстепенные действия — тёмные.
            Color darkBase = Color.FromArgb(42, 32, 56);
            Color darkHover = Color.FromArgb(59, 44, 80);
            Color darkPressed = Color.FromArgb(28, 21, 39);
            Color darkBorder = Color.FromArgb(108, 84, 132);
            StyleButton(btnNoLost, darkBase, darkHover, darkPressed, darkBorder, primaryFocus, light, 16);
            StyleButton(btnTerms, darkBase, darkHover, darkPressed, darkBorder, primaryFocus, light, 11);
            StyleButton(btnCloseShift, darkBase, darkHover, darkPressed, darkBorder, primaryFocus, light, 11);
            StyleButton(btnHelp, accentBase, accentHover, accentPressed, accentBorder, primaryFocus, light, 14);
        }

        private static void StyleButton(
            NovelButton button,
            Color baseColor,
            Color hoverColor,
            Color pressedColor,
            Color borderColor,
            Color focusColor,
            Color textColor,
            int radius)
        {
            button.BaseColor = baseColor;
            button.HoverColor = hoverColor;
            button.PressedColor = pressedColor;
            button.BorderColor = borderColor;
            button.FocusBorderColor = focusColor;
            button.TextColor = textColor;
            button.CornerRadius = radius;
            button.BorderThickness = 1;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            picHint.SendToBack();
            pnlTop.BringToFront();
            pnlBottom.BringToFront();
            engine.Start();
            trnAnimation.Start();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            isClosing = true;
            trnAnimation.Stop();
            picHint.Image = null;
            controller.Dispose();

            foreach (KeyValuePair<string, Image> pair in sceneCache)
            {
                if (pair.Value != null)
                {
                    pair.Value.Dispose();
                }
            }

            sceneCache.Clear();
        }

        private void Engine_Updated(object sender, EventArgs e)
        {
            UpdateView();
        }

        /// <summary>Переносит снимок GameEngine в элементы управления формы.</summary>
        public void UpdateView()
        {
            if (isClosing)
            {
                return;
            }

            GameView view = engine.GetView();
            bool stateChanged = view.State != lastState;

            if (view.State == GameState.Printing)
            {
                // Во время печати кадры в picHint назначает AnimationManager.
                currentScenePath = string.Empty;
            }
            else if (!string.IsNullOrEmpty(view.SceneImage))
            {
                ShowScene(view.SceneImage);
            }

            lblSpeaker.Text = view.Speaker;
            lblDialogue.Text = view.Dialogue;
            lblStatus.Text = view.Status;
            lblTotal.Text = view.TotalText;

            btnFuel92.Visible = view.ShowFuelButtons;
            btnFuel95.Visible = view.ShowFuelButtons;
            btnFuelDiesel.Visible = view.ShowFuelButtons;

            btnYes.Visible = view.ShowPaymentButtons;
            btnNoLost.Visible = view.ShowPaymentButtons;

            pnlInput.Visible = view.ShowCardInput;
            tbCardCode.Enabled = view.ShowCardInput;
            lbCards.Visible = view.ShowCardList;
            lblCardsCaption.Visible = view.ShowCardList;
            btnSelectNominal.Visible = view.ShowCheckButton;
            if (view.ShowCheckButton)
            {
                btnSelectNominal.Text = "Проверить карту";
            }

            btnTopUp.Visible = view.ShowTopUpButton;
            btnPay.Visible = view.ShowPayButton;
            btnGoAccountant.Visible = view.ShowGoAccountantButton;
            btnLostProcedure.Visible = view.ShowLostProcedureButton;
            btnNominal500.Visible = view.ShowNominalButtons;
            btnNominal1000.Visible = view.ShowNominalButtons;
            btnNominal3000.Visible = view.ShowNominalButtons;
            btnReturnToCashier.Visible = view.ShowReturnToCashierButton;
            btnNewOperation.Visible = view.ShowNewOperationButton;
            btnReceipt.Visible = view.ShowReceiptButton;
            btnOpenShift.Visible = view.ShowOpenShiftButton;

            if (view.ShowCardInput)
            {
                SyncCardOptions(view.CardOptions);
                if (stateChanged)
                {
                    tbCardCode.Text = string.Empty;
                    tbCardCode.Focus();
                }
            }
            else
            {
                if (lbCards.Items.Count > 0)
                {
                    lbCards.BeginUpdate();
                    lbCards.Items.Clear();
                    lbCards.EndUpdate();
                    cardOptionCodes.Clear();
                }

                if (lastState == GameState.CardInput)
                {
                    tbCardCode.Text = string.Empty;
                }
            }

            btnCloseDoc.Visible = rtfDoc.Visible;
            if (rtfDoc.Visible)
            {
                rtfDoc.BringToFront();
                btnCloseDoc.BringToFront();
            }

            if (stateChanged && view.State == GameState.CardInput)
            {
                tbCardCode.Focus();
                tbCardCode.SelectAll();
            }

            if (stateChanged)
            {
                FocusPrimaryControl(view.State);
            }

            lastState = view.State;
        }

        /// <summary>
        /// Переносит фокус на основную кнопку текущего шага, чтобы клавиша Enter
        /// выполняла ожидаемое действие (а не нажимала случайную кнопку).
        /// </summary>
        private void FocusPrimaryControl(GameState state)
        {
            Control target = null;
            switch (state)
            {
                case GameState.FuelChoice:
                    target = btnFuel92;
                    break;
                case GameState.PaymentChoice:
                    target = btnYes;
                    break;
                case GameState.CardInput:
                    target = tbCardCode;
                    break;
                case GameState.InsufficientFunds:
                    target = btnTopUp;
                    break;
                case GameState.ReadyToPay:
                    target = btnPay;
                    break;
                case GameState.CashierLostCard:
                    target = btnGoAccountant;
                    break;
                case GameState.AccountantGreeting:
                    target = btnLostProcedure;
                    break;
                case GameState.Terms:
                    target = btnNominal500;
                    break;
                case GameState.CardIssued:
                    target = btnReturnToCashier;
                    break;
                case GameState.Completed:
                    target = btnNewOperation;
                    break;
                case GameState.ShiftClosed:
                    target = btnOpenShift;
                    break;
            }

            if (target != null && target.CanFocus)
            {
                target.Focus();
            }
        }

        private void ShowScene(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            Image image;
            if (!sceneCache.TryGetValue(path, out image))
            {
                image = LoadImageCopy(path);
                if (image == null)
                {
                    image = CreateScenePlaceholder(path);
                }

                sceneCache[path] = image;
            }

            if (string.Equals(currentScenePath, path, StringComparison.OrdinalIgnoreCase) &&
                object.ReferenceEquals(picHint.Image, image))
            {
                return;
            }

            picHint.Image = image;
            currentScenePath = path;
        }

        private static Image LoadImageCopy(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return null;
            }

            try
            {
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Image source = Image.FromStream(stream))
                {
                    return new Bitmap(source);
                }
            }
            catch
            {
                return null;
            }
        }

        private static Image CreateScenePlaceholder(string path)
        {
            Bitmap bitmap = new Bitmap(1280, 720);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (LinearGradientBrush gradient = new LinearGradientBrush(
                       new Rectangle(0, 0, 1280, 720),
                       Color.FromArgb(45, 26, 58),
                       Color.FromArgb(18, 13, 26),
                       LinearGradientMode.Vertical))
            using (Font titleFont = new Font("Segoe UI", 24f, FontStyle.Bold))
            using (Font pathFont = new Font("Segoe UI", 12f))
            {
                graphics.FillRectangle(gradient, 0, 0, 1280, 720);
                TextRenderer.DrawText(
                    graphics,
                    "АЗС «Нефтяная» • сцена не найдена",
                    titleFont,
                    new Rectangle(0, 270, 1280, 70),
                    Color.FromArgb(255, 208, 232),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(
                    graphics,
                    path,
                    pathFont,
                    new Rectangle(60, 350, 1160, 120),
                    Color.FromArgb(190, 170, 208),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            }

            return bitmap;
        }

        private void SyncCardOptions(List<FuelCard> cards)
        {
            if (cards == null)
            {
                cards = new List<FuelCard>();
            }

            bool same = cards.Count == cardOptionCodes.Count;
            if (same)
            {
                for (int i = 0; i < cards.Count; i++)
                {
                    if (!string.Equals(cards[i].Code, cardOptionCodes[i], StringComparison.Ordinal))
                    {
                        same = false;
                        break;
                    }
                }
            }

            if (same)
            {
                return;
            }

            lbCards.BeginUpdate();
            lbCards.Items.Clear();
            cardOptionCodes.Clear();
            for (int i = 0; i < cards.Count; i++)
            {
                cardOptionCodes.Add(cards[i].Code);
                lbCards.Items.Add(new CardOption(cards[i]));
            }

            lbCards.EndUpdate();
        }

        private void TrnAnimation_Tick(object sender, EventArgs e)
        {
            if (lblSpeaker == null)
            {
                return;
            }

            pulseOn = !pulseOn;
            lblSpeaker.ForeColor = pulseOn
                ? Color.FromArgb(255, 134, 191)
                : Color.FromArgb(255, 196, 224);
        }

        // ------------------------------------------------------------------
        // Обработчики кнопок и клавиатуры
        // ------------------------------------------------------------------

        private void btnFuel_Click(object sender, EventArgs e)
        {
            NovelButton button = sender as NovelButton;
            if (button != null && button.Tag != null)
            {
                engine.ChooseFuel(button.Tag.ToString());
            }
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            engine.ChoosePayment(true);
        }

        private void btnNoLost_Click(object sender, EventArgs e)
        {
            engine.ChoosePayment(false);
        }

        private void btnGoAccountant_Click(object sender, EventArgs e)
        {
            engine.GoToAccountant();
        }

        private void btnLostProcedure_Click(object sender, EventArgs e)
        {
            engine.BeginLostCardProcedure();
        }

        /// <summary>Проверка введённого номера карты или выбор номинала новой карты.</summary>
        private void btnSelectNominal_Click(object sender, EventArgs e)
        {
            if (sender == btnSelectNominal)
            {
                engine.CheckCard(tbCardCode.Text);
                return;
            }

            NovelButton button = sender as NovelButton;
            if (button != null && button.Tag != null)
            {
                engine.SelectNominal(button.Tag.ToString());
            }
        }

        private void btnTopUp_Click(object sender, EventArgs e)
        {
            engine.TopUpBalance();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            engine.Pay();
        }

        private void btnReturnToCashier_Click(object sender, EventArgs e)
        {
            engine.ReturnToCashier();
        }

        private void btnNewOperation_Click(object sender, EventArgs e)
        {
            engine.NewOperation();
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            engine.ShowReceipt();
        }

        private void btnOpenShift_Click(object sender, EventArgs e)
        {
            engine.OpenNewShift();
        }

        private void btnCloseShift_Click(object sender, EventArgs e)
        {
            engine.CloseShift();
        }

        private void btnTerms_Click(object sender, EventArgs e)
        {
            if (controller.IsDocumentVisible && IsCurrentDocument("tariffs.txt"))
            {
                engine.HideDocument();
            }
            else
            {
                engine.ShowTermsDocument();
            }

            RestoreInputFocusIfNeeded();
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            if (controller.IsDocumentVisible && IsCurrentDocument("instruction.txt"))
            {
                engine.HideDocument();
            }
            else
            {
                engine.ShowInstructions();
            }

            RestoreInputFocusIfNeeded();
        }

        private void btnCloseDoc_Click(object sender, EventArgs e)
        {
            engine.HideDocument();
            RestoreInputFocusIfNeeded();
        }

        private bool IsCurrentDocument(string fileName)
        {
            string path = controller.CurrentDocumentPath;
            return !string.IsNullOrEmpty(path) &&
                   string.Equals(Path.GetFileName(path), fileName, StringComparison.OrdinalIgnoreCase);
        }

        private void RestoreInputFocusIfNeeded()
        {
            if (engine.State == GameState.CardInput && !rtfDoc.Visible)
            {
                tbCardCode.Focus();
            }
        }

        private void tbCardCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9'))
            {
                e.Handled = true;
            }
        }

        private void lbCards_SelectedIndexChanged(object sender, EventArgs e)
        {
            CardOption option = lbCards.SelectedItem as CardOption;
            if (option == null || engine.State != GameState.CardInput)
            {
                return;
            }

            tbCardCode.Text = option.Card.Code;
            tbCardCode.SelectionStart = tbCardCode.TextLength;
            tbCardCode.Focus();
        }

        /// <summary>Обработка Enter, Delete, F1 и Escape (KeyPreview = true).</summary>
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                btnHelp_Click(this, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.KeyCode == Keys.Escape)
            {
                if (rtfDoc.Visible)
                {
                    engine.HideDocument();
                    RestoreInputFocusIfNeeded();
                }
                else
                {
                    engine.CancelCurrent();
                }

                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.KeyCode == Keys.Delete)
            {
                if (engine.State == GameState.CardInput)
                {
                    tbCardCode.Text = string.Empty;
                    tbCardCode.Focus();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }

                return;
            }

            if (e.KeyCode == Keys.Enter)
            {
                if (engine.State == GameState.Printing)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }

                if (rtfDoc.Visible)
                {
                    // Открытый документ (памятка, условия, чек, отчёт) закрывается первой.
                    engine.HideDocument();
                    RestoreInputFocusIfNeeded();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }

                Control focused = FindFocusedControl(this);

                if (focused is NovelButton)
                {
                    ((NovelButton)focused).PerformClick();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }

                if (focused == rtfDoc)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }

                if (engine.State == GameState.CardInput)
                {
                    btnSelectNominal_Click(btnSelectNominal, EventArgs.Empty);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
                else if (engine.State == GameState.ReadyToPay)
                {
                    engine.Pay();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
                else if (engine.State == GameState.Completed)
                {
                    engine.NewOperation();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
                else if (engine.State == GameState.ShiftClosed)
                {
                    engine.OpenNewShift();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            }
        }

        private static Control FindFocusedControl(Control parent)
        {
            if (parent == null)
            {
                return null;
            }

            for (int i = 0; i < parent.Controls.Count; i++)
            {
                Control child = parent.Controls[i];
                if (child.Focused)
                {
                    return child;
                }

                if (child.HasChildren)
                {
                    Control nested = FindFocusedControl(child);
                    if (nested != null)
                    {
                        return nested;
                    }
                }
            }

            return null;
        }

        /// <summary>Элемент списка демо-карт с компактным описанием.</summary>
        private sealed class CardOption
        {
            private static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");

            public CardOption(FuelCard card)
            {
                Card = card;
            }

            public FuelCard Card { get; private set; }

            public override string ToString()
            {
                return string.Format(
                    Ru,
                    "{0} • {1:N0} ₽ • бал. {2:N0} ₽",
                    Card.Code,
                    Card.Nominal,
                    Card.Balance);
            }
        }
    }
}
