namespace FuelCardTerminal
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox picHint;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotal;
        private FuelCardTerminal.CustomControls.NovelButton btnHelp;
        private System.Windows.Forms.Panel pnlTopLine;

        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlBottomLine;
        private System.Windows.Forms.Label lblSpeaker;
        private System.Windows.Forms.Label lblDialogue;
        private FuelCardTerminal.CustomControls.NovelButton btnTerms;
        private FuelCardTerminal.CustomControls.NovelButton btnCloseShift;
        private System.Windows.Forms.Label lblHotkeys;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Label lblInputCaption;
        private System.Windows.Forms.TextBox tbCardCode;
        private System.Windows.Forms.Label lblCardsCaption;
        private System.Windows.Forms.ListBox lbCards;
        private System.Windows.Forms.Panel pnlChoices;

        private FuelCardTerminal.CustomControls.NovelButton btnFuel92;
        private FuelCardTerminal.CustomControls.NovelButton btnFuel95;
        private FuelCardTerminal.CustomControls.NovelButton btnFuelDiesel;
        private FuelCardTerminal.CustomControls.NovelButton btnYes;
        private FuelCardTerminal.CustomControls.NovelButton btnNoLost;
        private FuelCardTerminal.CustomControls.NovelButton btnSelectNominal;
        private FuelCardTerminal.CustomControls.NovelButton btnTopUp;
        private FuelCardTerminal.CustomControls.NovelButton btnPay;
        private FuelCardTerminal.CustomControls.NovelButton btnGoAccountant;
        private FuelCardTerminal.CustomControls.NovelButton btnLostProcedure;
        private FuelCardTerminal.CustomControls.NovelButton btnNominal500;
        private FuelCardTerminal.CustomControls.NovelButton btnNominal1000;
        private FuelCardTerminal.CustomControls.NovelButton btnNominal3000;
        private FuelCardTerminal.CustomControls.NovelButton btnReturnToCashier;
        private FuelCardTerminal.CustomControls.NovelButton btnNewOperation;
        private FuelCardTerminal.CustomControls.NovelButton btnReceipt;
        private FuelCardTerminal.CustomControls.NovelButton btnOpenShift;

        private System.Windows.Forms.RichTextBox rtfDoc;
        private FuelCardTerminal.CustomControls.NovelButton btnCloseDoc;
        private System.Windows.Forms.Timer trnAnimation;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.picHint = new System.Windows.Forms.PictureBox();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnHelp = new FuelCardTerminal.CustomControls.NovelButton();
            this.pnlTopLine = new System.Windows.Forms.Panel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlBottomLine = new System.Windows.Forms.Panel();
            this.lblSpeaker = new System.Windows.Forms.Label();
            this.lblDialogue = new System.Windows.Forms.Label();
            this.btnTerms = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnCloseShift = new FuelCardTerminal.CustomControls.NovelButton();
            this.lblHotkeys = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.pnlInput = new System.Windows.Forms.Panel();
            this.lblInputCaption = new System.Windows.Forms.Label();
            this.tbCardCode = new System.Windows.Forms.TextBox();
            this.lblCardsCaption = new System.Windows.Forms.Label();
            this.lbCards = new System.Windows.Forms.ListBox();
            this.pnlChoices = new System.Windows.Forms.Panel();
            this.btnFuel92 = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnFuel95 = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnFuelDiesel = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnYes = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnNoLost = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnSelectNominal = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnTopUp = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnPay = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnGoAccountant = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnLostProcedure = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnNominal500 = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnNominal1000 = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnNominal3000 = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnReturnToCashier = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnNewOperation = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnReceipt = new FuelCardTerminal.CustomControls.NovelButton();
            this.btnOpenShift = new FuelCardTerminal.CustomControls.NovelButton();
            this.rtfDoc = new System.Windows.Forms.RichTextBox();
            this.btnCloseDoc = new FuelCardTerminal.CustomControls.NovelButton();
            this.trnAnimation = new System.Windows.Forms.Timer(this.components);

            ((System.ComponentModel.ISupportInitialize)(this.picHint)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlInput.SuspendLayout();
            this.pnlChoices.SuspendLayout();
            this.SuspendLayout();

            // picHint — основная сцена визуальной новеллы.
            this.picHint.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picHint.BackColor = System.Drawing.Color.FromArgb(13, 10, 18);
            this.picHint.Location = new System.Drawing.Point(0, 0);
            this.picHint.Name = "picHint";
            this.picHint.Size = new System.Drawing.Size(1280, 800);
            this.picHint.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHint.TabIndex = 0;
            this.picHint.TabStop = false;

            // Верхняя панель.
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(22, 16, 32);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblSubtitle);
            this.pnlTop.Controls.Add(this.lblStatus);
            this.pnlTop.Controls.Add(this.lblTotalCaption);
            this.pnlTop.Controls.Add(this.lblTotal);
            this.pnlTop.Controls.Add(this.btnHelp);
            this.pnlTop.Controls.Add(this.pnlTopLine);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1280, 68);
            this.pnlTop.TabIndex = 1;

            this.lblTitle.AutoSize = false;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(255, 233, 244);
            this.lblTitle.Location = new System.Drawing.Point(24, 7);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(430, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "АЗС «НЕФТЯНАЯ»";

            this.lblSubtitle.AutoSize = false;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(240, 138, 185);
            this.lblSubtitle.Location = new System.Drawing.Point(27, 38);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(420, 18);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "терминал продажи топливных карт • Мио";

            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(234, 220, 242);
            this.lblStatus.Location = new System.Drawing.Point(462, 21);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(540, 26);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Смена открыта • выберите топливо";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblTotalCaption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(183, 157, 200);
            this.lblTotalCaption.Location = new System.Drawing.Point(1016, 9);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(120, 16);
            this.lblTotalCaption.TabIndex = 3;
            this.lblTotalCaption.Text = "К ОПЛАТЕ";
            this.lblTotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(255, 210, 230);
            this.lblTotal.Location = new System.Drawing.Point(1016, 26);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(120, 32);
            this.lblTotal.TabIndex = 4;
            this.lblTotal.Text = "0 ₽";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.btnHelp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHelp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnHelp.Location = new System.Drawing.Point(1148, 14);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(108, 40);
            this.btnHelp.TabIndex = 5;
            this.btnHelp.Text = "F1 Справка";

            this.pnlTopLine.BackColor = System.Drawing.Color.FromArgb(232, 76, 147);
            this.pnlTopLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTopLine.Location = new System.Drawing.Point(0, 66);
            this.pnlTopLine.Name = "pnlTopLine";
            this.pnlTopLine.Size = new System.Drawing.Size(1280, 2);
            this.pnlTopLine.TabIndex = 6;

            // Нижняя панель диалога и кнопок.
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(23, 17, 31);
            this.pnlBottom.Controls.Add(this.pnlBottomLine);
            this.pnlBottom.Controls.Add(this.lblSpeaker);
            this.pnlBottom.Controls.Add(this.lblDialogue);
            this.pnlBottom.Controls.Add(this.btnTerms);
            this.pnlBottom.Controls.Add(this.btnCloseShift);
            this.pnlBottom.Controls.Add(this.lblHotkeys);
            this.pnlBottom.Controls.Add(this.pnlDivider);
            this.pnlBottom.Controls.Add(this.pnlInput);
            this.pnlBottom.Controls.Add(this.pnlChoices);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 554);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1280, 246);
            this.pnlBottom.TabIndex = 2;

            this.pnlBottomLine.BackColor = System.Drawing.Color.FromArgb(232, 76, 147);
            this.pnlBottomLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBottomLine.Location = new System.Drawing.Point(0, 0);
            this.pnlBottomLine.Name = "pnlBottomLine";
            this.pnlBottomLine.Size = new System.Drawing.Size(1280, 2);
            this.pnlBottomLine.TabIndex = 0;

            this.lblSpeaker.AutoSize = false;
            this.lblSpeaker.BackColor = System.Drawing.Color.Transparent;
            this.lblSpeaker.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSpeaker.ForeColor = System.Drawing.Color.FromArgb(255, 134, 191);
            this.lblSpeaker.Location = new System.Drawing.Point(28, 14);
            this.lblSpeaker.Name = "lblSpeaker";
            this.lblSpeaker.Size = new System.Drawing.Size(420, 26);
            this.lblSpeaker.TabIndex = 1;
            this.lblSpeaker.Text = "Мио • кассир";

            this.lblDialogue.BackColor = System.Drawing.Color.Transparent;
            this.lblDialogue.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDialogue.ForeColor = System.Drawing.Color.FromArgb(250, 243, 255);
            this.lblDialogue.Location = new System.Drawing.Point(26, 47);
            this.lblDialogue.Name = "lblDialogue";
            this.lblDialogue.Size = new System.Drawing.Size(690, 116);
            this.lblDialogue.TabIndex = 2;
            this.lblDialogue.Text = "Какой тебе бензин, хозяин?";
            this.lblDialogue.UseMnemonic = false;

            this.btnTerms.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnTerms.Location = new System.Drawing.Point(26, 170);
            this.btnTerms.Name = "btnTerms";
            this.btnTerms.Size = new System.Drawing.Size(122, 32);
            this.btnTerms.TabIndex = 3;
            this.btnTerms.Text = "Условия";

            this.btnCloseShift.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCloseShift.Location = new System.Drawing.Point(156, 170);
            this.btnCloseShift.Name = "btnCloseShift";
            this.btnCloseShift.Size = new System.Drawing.Size(150, 32);
            this.btnCloseShift.TabIndex = 4;
            this.btnCloseShift.Text = "Закрыть смену";

            this.lblHotkeys.AutoSize = false;
            this.lblHotkeys.BackColor = System.Drawing.Color.Transparent;
            this.lblHotkeys.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblHotkeys.ForeColor = System.Drawing.Color.FromArgb(155, 136, 173);
            this.lblHotkeys.Location = new System.Drawing.Point(28, 211);
            this.lblHotkeys.Name = "lblHotkeys";
            this.lblHotkeys.Size = new System.Drawing.Size(692, 18);
            this.lblHotkeys.TabIndex = 5;
            this.lblHotkeys.Text = "Enter — подтвердить  •  Delete — очистить  •  F1 — справка  •  Esc — отмена";

            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(59, 43, 75);
            this.pnlDivider.Location = new System.Drawing.Point(734, 22);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(1, 204);
            this.pnlDivider.TabIndex = 6;

            // Панель ввода номера карты и списка демо-карт.
            this.pnlInput.BackColor = System.Drawing.Color.FromArgb(32, 24, 43);
            this.pnlInput.Controls.Add(this.lblInputCaption);
            this.pnlInput.Controls.Add(this.tbCardCode);
            this.pnlInput.Controls.Add(this.lblCardsCaption);
            this.pnlInput.Controls.Add(this.lbCards);
            this.pnlInput.Location = new System.Drawing.Point(748, 22);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Size = new System.Drawing.Size(236, 204);
            this.pnlInput.TabIndex = 7;
            this.pnlInput.Visible = false;

            this.lblInputCaption.AutoSize = false;
            this.lblInputCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblInputCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblInputCaption.ForeColor = System.Drawing.Color.FromArgb(244, 232, 252);
            this.lblInputCaption.Location = new System.Drawing.Point(12, 9);
            this.lblInputCaption.Name = "lblInputCaption";
            this.lblInputCaption.Size = new System.Drawing.Size(212, 17);
            this.lblInputCaption.TabIndex = 0;
            this.lblInputCaption.Text = "Номер топливной карты";

            this.tbCardCode.BackColor = System.Drawing.Color.FromArgb(44, 33, 64);
            this.tbCardCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbCardCode.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tbCardCode.ForeColor = System.Drawing.Color.White;
            this.tbCardCode.Location = new System.Drawing.Point(12, 32);
            this.tbCardCode.MaxLength = 12;
            this.tbCardCode.Name = "tbCardCode";
            this.tbCardCode.Size = new System.Drawing.Size(212, 29);
            this.tbCardCode.TabIndex = 1;
            this.tbCardCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            this.lblCardsCaption.AutoSize = false;
            this.lblCardsCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblCardsCaption.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCardsCaption.ForeColor = System.Drawing.Color.FromArgb(184, 165, 200);
            this.lblCardsCaption.Location = new System.Drawing.Point(12, 71);
            this.lblCardsCaption.Name = "lblCardsCaption";
            this.lblCardsCaption.Size = new System.Drawing.Size(212, 16);
            this.lblCardsCaption.TabIndex = 2;
            this.lblCardsCaption.Text = "Демо-карты — нажми, чтобы выбрать";

            this.lbCards.BackColor = System.Drawing.Color.FromArgb(25, 18, 33);
            this.lbCards.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbCards.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbCards.ForeColor = System.Drawing.Color.FromArgb(244, 233, 250);
            this.lbCards.FormattingEnabled = true;
            this.lbCards.HorizontalScrollbar = true;
            this.lbCards.IntegralHeight = false;
            this.lbCards.ItemHeight = 16;
            this.lbCards.Location = new System.Drawing.Point(12, 91);
            this.lbCards.Name = "lbCards";
            this.lbCards.Size = new System.Drawing.Size(212, 102);
            this.lbCards.TabIndex = 3;

            // Панель кнопок выбора (правая часть нижней панели).
            this.pnlChoices.BackColor = System.Drawing.Color.FromArgb(23, 17, 31);
            this.pnlChoices.Controls.Add(this.btnFuel92);
            this.pnlChoices.Controls.Add(this.btnFuel95);
            this.pnlChoices.Controls.Add(this.btnFuelDiesel);
            this.pnlChoices.Controls.Add(this.btnYes);
            this.pnlChoices.Controls.Add(this.btnNoLost);
            this.pnlChoices.Controls.Add(this.btnSelectNominal);
            this.pnlChoices.Controls.Add(this.btnTopUp);
            this.pnlChoices.Controls.Add(this.btnPay);
            this.pnlChoices.Controls.Add(this.btnGoAccountant);
            this.pnlChoices.Controls.Add(this.btnLostProcedure);
            this.pnlChoices.Controls.Add(this.btnNominal500);
            this.pnlChoices.Controls.Add(this.btnNominal1000);
            this.pnlChoices.Controls.Add(this.btnNominal3000);
            this.pnlChoices.Controls.Add(this.btnReturnToCashier);
            this.pnlChoices.Controls.Add(this.btnNewOperation);
            this.pnlChoices.Controls.Add(this.btnReceipt);
            this.pnlChoices.Controls.Add(this.btnOpenShift);
            this.pnlChoices.Location = new System.Drawing.Point(994, 16);
            this.pnlChoices.Name = "pnlChoices";
            this.pnlChoices.Size = new System.Drawing.Size(262, 216);
            this.pnlChoices.TabIndex = 8;

            SetupChoiceButton(this.btnFuel92, "btnFuel92", 0, 136, 80, 46, "92", 12F, "92");
            SetupChoiceButton(this.btnFuel95, "btnFuel95", 91, 136, 80, 46, "95", 12F, "95");
            SetupChoiceButton(this.btnFuelDiesel, "btnFuelDiesel", 182, 136, 80, 46, "Дизель", 10F, "Дизель");
            SetupChoiceButton(this.btnYes, "btnYes", 0, 68, 262, 48, "Да", 11F, null);
            SetupChoiceButton(this.btnNoLost, "btnNoLost", 0, 124, 262, 48, "Нет, я её потерял", 10.5F, null);
            SetupChoiceButton(this.btnSelectNominal, "btnSelectNominal", 0, 68, 262, 48, "Проверить карту", 10.5F, null);
            SetupChoiceButton(this.btnTopUp, "btnTopUp", 0, 76, 262, 50, "Пополнить баланс карты", 10.5F, null);
            SetupChoiceButton(this.btnPay, "btnPay", 0, 76, 262, 50, "Оплатить", 11.5F, null);
            SetupChoiceButton(this.btnGoAccountant, "btnGoAccountant", 0, 76, 262, 50, "К бухгалтеру →", 10.5F, null);
            SetupChoiceButton(this.btnLostProcedure, "btnLostProcedure", 0, 40, 262, 92, "Блокировка утерянной\r\nкарты и заведение новой", 10.5F, null);
            SetupChoiceButton(this.btnNominal500, "btnNominal500", 0, 80, 82, 50, "500 ₽", 10.5F, "500");
            SetupChoiceButton(this.btnNominal1000, "btnNominal1000", 90, 80, 82, 50, "1 000 ₽", 10.5F, "1000");
            SetupChoiceButton(this.btnNominal3000, "btnNominal3000", 180, 80, 82, 50, "3 000 ₽", 10.5F, "3000");
            SetupChoiceButton(this.btnReturnToCashier, "btnReturnToCashier", 0, 76, 262, 50, "Вернуться на кассу →", 10.5F, null);
            SetupChoiceButton(this.btnNewOperation, "btnNewOperation", 0, 68, 262, 48, "Новая операция", 11F, null);
            SetupChoiceButton(this.btnReceipt, "btnReceipt", 0, 124, 262, 48, "Показать чек", 10.5F, null);
            SetupChoiceButton(this.btnOpenShift, "btnOpenShift", 0, 76, 262, 50, "Открыть новую смену", 10.5F, null);

            // Панель документа (памятка, условия, чек, отчёт).
            this.rtfDoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.rtfDoc.BackColor = System.Drawing.Color.FromArgb(33, 24, 43);
            this.rtfDoc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtfDoc.DetectUrls = false;
            this.rtfDoc.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.rtfDoc.ForeColor = System.Drawing.Color.FromArgb(244, 236, 250);
            this.rtfDoc.HideSelection = false;
            this.rtfDoc.Location = new System.Drawing.Point(686, 86);
            this.rtfDoc.Name = "rtfDoc";
            this.rtfDoc.ReadOnly = true;
            this.rtfDoc.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtfDoc.Size = new System.Drawing.Size(566, 452);
            this.rtfDoc.TabIndex = 9;
            this.rtfDoc.TabStop = false;
            this.rtfDoc.Text = "";
            this.rtfDoc.Visible = false;

            this.btnCloseDoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCloseDoc.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCloseDoc.Location = new System.Drawing.Point(1188, 94);
            this.btnCloseDoc.Name = "btnCloseDoc";
            this.btnCloseDoc.Size = new System.Drawing.Size(52, 30);
            this.btnCloseDoc.TabIndex = 10;
            this.btnCloseDoc.TabStop = false;
            this.btnCloseDoc.Text = "×";
            this.btnCloseDoc.Visible = false;

            this.trnAnimation.Interval = 500;

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(18, 14, 25);
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.picHint);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.rtfDoc);
            this.Controls.Add(this.btnCloseDoc);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "АЗС «Нефтяная» • Терминал продажи топливных карт";

            ((System.ComponentModel.ISupportInitialize)(this.picHint)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            this.pnlChoices.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void SetupChoiceButton(
            FuelCardTerminal.CustomControls.NovelButton button,
            string name,
            int x,
            int y,
            int width,
            int height,
            string text,
            float fontSize,
            string tag)
        {
            button.Font = new System.Drawing.Font("Segoe UI", fontSize, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            button.Location = new System.Drawing.Point(x, y);
            button.Name = name;
            button.Size = new System.Drawing.Size(width, height);
            button.TabIndex = this.pnlChoices.Controls.Count;
            button.Text = text;
            button.Tag = tag;
            button.Visible = false;
        }
    }
}
