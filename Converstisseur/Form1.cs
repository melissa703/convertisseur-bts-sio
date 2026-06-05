using System.Globalization;
using System.Drawing.Drawing2D;

namespace conversion
{
    public partial class Form1 : Form
    {
        // ══════════════════════════════════════════════════════
        //  PALETTE DARK MODE
        // ══════════════════════════════════════════════════════
        private readonly Color _bg = Color.FromArgb(13, 17, 23);
        private readonly Color _surface = Color.FromArgb(22, 27, 34);
        private readonly Color _surface2 = Color.FromArgb(30, 37, 46);
        private readonly Color _border = Color.FromArgb(48, 54, 61);
        private readonly Color _accent = Color.FromArgb(88, 166, 255);
        private readonly Color _accentHover = Color.FromArgb(58, 136, 225);
        private readonly Color _success = Color.FromArgb(63, 185, 80);
        private readonly Color _error = Color.FromArgb(248, 81, 73);
        private readonly Color _textPrimary = Color.FromArgb(230, 237, 243);
        private readonly Color _textMuted = Color.FromArgb(125, 133, 144);

        // ══════════════════════════════════════════════════════
        //  ÉTAT
        // ══════════════════════════════════════════════════════
        private readonly List<string> _historique = new();
        private ListBox _listHistorique = null!;
        private Label _lblResultat = null!;
        private Label _lblUnite = null!;
        private Button _btnCopier = null!;

        // ══════════════════════════════════════════════════════
        //  CATALOGUE DES CONVERSIONS
        // ══════════════════════════════════════════════════════
        private record ConversionEntry(string Cat, string Label,
                                       string UnitFrom, string UnitTo,
                                       Func<decimal, decimal> Compute);

        private readonly List<ConversionEntry> _conversions = new()
        {
            new("Température", "Celsius → Fahrenheit",     "°C",   "°F",    v => v * 9m / 5m + 32m),
            new("Température", "Fahrenheit → Celsius",     "°F",   "°C",    v => (v - 32m) * 5m / 9m),
            new("Température", "Celsius → Kelvin",         "°C",   "K",     v => v + 273.15m),
            new("Température", "Kelvin → Celsius",         "K",    "°C",    v => v - 273.15m),
            new("Température", "Fahrenheit → Kelvin",      "°F",   "K",     v => (v - 32m) * 5m / 9m + 273.15m),

            new("Distance",    "Kilomètres → Miles",       "km",   "mi",    v => v * 0.621371m),
            new("Distance",    "Miles → Kilomètres",       "mi",   "km",    v => v * 1.60934m),
            new("Distance",    "Mètres → Pieds",           "m",    "ft",    v => v * 3.28084m),
            new("Distance",    "Pieds → Mètres",           "ft",   "m",     v => v * 0.3048m),
            new("Distance",    "Centimètres → Pouces",     "cm",   "in",    v => v * 0.393701m),

            new("Masse",       "Kilogrammes → Livres",     "kg",   "lbs",   v => v * 2.20462m),
            new("Masse",       "Livres → Kilogrammes",     "lbs",  "kg",    v => v * 0.453592m),
            new("Masse",       "Grammes → Onces",          "g",    "oz",    v => v * 0.035274m),
            new("Masse",       "Onces → Grammes",          "oz",   "g",     v => v * 28.3495m),
            new("Masse",       "Tonnes → Kilogrammes",     "t",    "kg",    v => v * 1000m),

            new("Vitesse",     "km/h → mph",               "km/h", "mph",   v => v * 0.621371m),
            new("Vitesse",     "mph → km/h",               "mph",  "km/h",  v => v * 1.60934m),
            new("Vitesse",     "m/s → km/h",               "m/s",  "km/h",  v => v * 3.6m),
            new("Vitesse",     "km/h → m/s",               "km/h", "m/s",   v => v / 3.6m),
            new("Vitesse",     "Noeuds → km/h",            "kn",   "km/h",  v => v * 1.852m),

            new("Surface",     "m2 → ft2",                 "m²",   "ft²",   v => v * 10.7639m),
            new("Surface",     "ft2 → m2",                 "ft²",  "m²",    v => v * 0.092903m),
            new("Surface",     "Hectares → Acres",         "ha",   "ac",    v => v * 2.47105m),
            new("Surface",     "Acres → Hectares",         "ac",   "ha",    v => v * 0.404686m),

            new("Volume",      "Litres → Gallons (US)",    "L",    "gal",   v => v * 0.264172m),
            new("Volume",      "Gallons (US) → Litres",    "gal",  "L",     v => v * 3.78541m),
            new("Volume",      "Millilitres → Onces liq.", "mL",   "fl oz", v => v * 0.033814m),
            new("Volume",      "Onces liq. → Millilitres", "fl oz","mL",    v => v * 29.5735m),

            new("Monnaie",     "Euro → Dollar",            "EUR",  "USD",   v => v * 1.08m),
            new("Monnaie",     "Dollar → Euro",            "USD",  "EUR",   v => v / 1.08m),
            new("Monnaie",     "Euro → Livre sterling",    "EUR",  "GBP",   v => v * 0.86m),
            new("Monnaie",     "Livre sterling → Euro",    "GBP",  "EUR",   v => v / 0.86m),
            new("Monnaie",     "Euro → Yen",               "EUR",  "JPY",   v => v * 157.5m),
            new("Monnaie",     "Dollar → Yen",             "USD",  "JPY",   v => v * 145.8m),
        };

        // ══════════════════════════════════════════════════════
        //  CONSTRUCTEUR — FormBorderStyle avant InitializeComponent
        // ══════════════════════════════════════════════════════
        public Form1()
        {
            // FIX BUG 1 : supprimer la barre Windows AVANT tout
            this.FormBorderStyle = FormBorderStyle.None;
            InitializeComponent();
            ConstruireUI();
        }

        // ══════════════════════════════════════════════════════
        //  CONSTRUCTION UI
        // ══════════════════════════════════════════════════════
        private void ConstruireUI()
        {
            this.Text = "Convertisseur Universel";
            this.BackColor = _bg;
            this.Font = new Font("Segoe UI", 10f);
            this.Size = new Size(520, 880);
            this.MinimumSize = new Size(520, 880);
            this.MaximumSize = new Size(520, 880);
            this.StartPosition = FormStartPosition.CenterScreen;

            // ── Barre de titre personnalisée ──────────────────
            this.Controls.Add(CreerBarreTitre());

            // ── Corps ─────────────────────────────────────────
            var body = new Panel
            {
                Location = new Point(0, 56),
                Size = new Size(520, 824),
                BackColor = _bg,
                AutoScroll = false
            };
            this.Controls.Add(body);

            int y = 24;
            y = AjouterCarteSelection(body, y) + 16;
            y = AjouterCarteSaisie(body, y) + 16;
            y = AjouterCarteResultat(body, y) + 16;
            AjouterCarteHistorique(body, y);
        }

        // ══════════════════════════════════════════════════════
        //  BARRE DE TITRE
        // ══════════════════════════════════════════════════════
        private Panel CreerBarreTitre()
        {
            var bar = new Panel { Location = new Point(0, 0), Size = new Size(520, 56), BackColor = Color.FromArgb(22, 27, 34) };

            bar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                // Fond dégradé
                using var br = new LinearGradientBrush(bar.ClientRectangle,
                    Color.FromArgb(22, 27, 34), Color.FromArgb(30, 37, 46),
                    LinearGradientMode.Horizontal);
                e.Graphics.FillRectangle(br, bar.ClientRectangle);

                // Ligne de séparation bas
                using var pen = new Pen(Color.FromArgb(48, 54, 61));
                e.Graphics.DrawLine(pen, 0, 55, 520, 55);

                // Icône ⚡
                using var fontIcone = new Font("Segoe UI", 14f, FontStyle.Bold);
                e.Graphics.DrawString("⚡", fontIcone, new SolidBrush(Color.FromArgb(88, 166, 255)), 12f, 14f);

                // Titre — on mesure la largeur de l'icône pour coller juste après
                var sizeIcone = e.Graphics.MeasureString("⚡", fontIcone);
                float xTitre = 12f + sizeIcone.Width - 4f;   // colle après l'icône

                using var fontTitre = new Font("Segoe UI Semibold", 12f);
                e.Graphics.DrawString("Convertisseur Universel", fontTitre,
                    new SolidBrush(Color.FromArgb(230, 237, 243)), xTitre, 17f);

                // Badge v2.0
                using var fontBadge = new Font("Segoe UI", 8f);
                e.Graphics.DrawString("v2.0", fontBadge,
                    new SolidBrush(Color.FromArgb(88, 166, 255)), 330f, 22f);
            };

            var btnMin = CreerBoutonFenetre("─", new Point(390, 0), Color.FromArgb(210, 153, 34));
            btnMin.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            var btnClose = CreerBoutonFenetre("✕", new Point(434, 0), Color.FromArgb(248, 81, 73));
            btnClose.Click += (s, e) => Application.Exit();

            // Drag (sur le panel lui-même)
            bool drag = false; Point offset = Point.Empty;
            bar.MouseDown += (s, e) => { drag = true; offset = e.Location; };
            bar.MouseMove += (s, e) => { if (drag) Location = new Point(Left + e.X - offset.X, Top + e.Y - offset.Y); };
            bar.MouseUp += (s, e) => { drag = false; };

            bar.Controls.AddRange(new Control[] { btnMin, btnClose });
            return bar;
        }

        private Button CreerBoutonFenetre(string texte, Point pos, Color hoverColor)
        {
            var b = new Button
            {
                Text = texte,
                Location = pos,
                Size = new Size(44, 56),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = _textMuted,
                Font = new Font("Segoe UI", 11f),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, hoverColor.R, hoverColor.G, hoverColor.B);
            b.MouseEnter += (s, e) => b.ForeColor = hoverColor;
            b.MouseLeave += (s, e) => b.ForeColor = _textMuted;
            return b;
        }

        // ══════════════════════════════════════════════════════
        //  CARTE SÉLECTION
        // ══════════════════════════════════════════════════════
        private int AjouterCarteSelection(Panel parent, int y)
        {
            var carte = CreerCarte(parent, y, 170);
            AjouterLabelSection(carte, "TYPE DE CONVERSION", 20, 16);

            // FIX BUG 3 : on utilise le cmbConversion du Designer (champ hérité)
            // et on le re-stylise ici proprement
            cmbConversion.Parent = carte;
            cmbConversion.Location = new Point(20, 38);
            cmbConversion.Width = 440;
            cmbConversion.Height = 30;
            cmbConversion.FlatStyle = FlatStyle.Flat;
            cmbConversion.Font = new Font("Segoe UI", 10f);
            cmbConversion.BackColor = _surface2;
            cmbConversion.ForeColor = _textPrimary;
            cmbConversion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConversion.DrawMode = DrawMode.OwnerDrawFixed;
            cmbConversion.ItemHeight = 28;
            cmbConversion.DrawItem += CmbConversion_DrawItem;
            cmbConversion.SelectedIndexChanged += CmbConversion_Changed;

            // Panneau unités
            var panelUnites = new Panel { Location = new Point(20, 86), Size = new Size(440, 64), BackColor = _surface2 };
            panelUnites.Paint += (s, e) => DessinPanelRond(e.Graphics, panelUnites, 8);

            _lblUnite = new Label
            {
                Text = "",
                Font = new Font("Segoe UI Semibold", 13f),
                ForeColor = _accent,
                Location = new Point(16, 18),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            panelUnites.Controls.Add(_lblUnite);
            carte.Controls.Add(panelUnites);

            PeuplementCombo();
            return y + 170;
        }

        // ══════════════════════════════════════════════════════
        //  CARTE SAISIE
        // ══════════════════════════════════════════════════════
        private int AjouterCarteSaisie(Panel parent, int y)
        {
            var carte = CreerCarte(parent, y, 136);
            AjouterLabelSection(carte, "VALEUR À CONVERTIR", 20, 14);

            // FIX BUG 3 : même logique — réutiliser txtValeur du Designer
            txtValeur.Parent = carte;
            txtValeur.Location = new Point(20, 42);
            txtValeur.Width = carte.Width - 40;
            txtValeur.Height = 40;
            txtValeur.Font = new Font("Segoe UI", 14f);
            txtValeur.BackColor = _surface2;
            txtValeur.ForeColor = _textPrimary;
            txtValeur.BorderStyle = BorderStyle.None;
            txtValeur.TextAlign = HorizontalAlignment.Right;
            txtValeur.KeyPress += TxtValeur_KeyPress;
            txtValeur.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LancerConversion(); };

            var souligne = new Panel { Location = new Point(20, 80), Size = new Size(440, 2), BackColor = _border };
            carte.Controls.Add(souligne);
            txtValeur.Enter += (s, e) => souligne.BackColor = _accent;
            txtValeur.Leave += (s, e) => souligne.BackColor = _border;

            // Bouton Convertir — réutiliser button1 du Designer
            button1.Parent = carte;
            button1.Text = "⚡  Convertir";
            button1.Location = new Point(20, 94);
            button1.Size = new Size(200, 32);
            button1.FlatStyle = FlatStyle.Flat;
            button1.BackColor = _accent;
            button1.ForeColor = _bg;
            button1.Font = new Font("Segoe UI Semibold", 9.5f);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseOverBackColor = _accentHover;
            button1.Click += (s, e) => LancerConversion();

            var btnEffacer = CreerBoutonSec("✕  Effacer", new Point(232, 94), 100, 32);
            btnEffacer.Click += (s, e) => Effacer();
            carte.Controls.Add(btnEffacer);

            _btnCopier = CreerBoutonSec("📋  Copier", new Point(344, 94), 116, 32);
            _btnCopier.Enabled = false;
            _btnCopier.Click += (s, e) => CopierResultat();
            carte.Controls.Add(_btnCopier);

            return y + 136;
        }

        // ══════════════════════════════════════════════════════
        //  CARTE RÉSULTAT
        // ══════════════════════════════════════════════════════
        private int AjouterCarteResultat(Panel parent, int y)
        {
            var carte = CreerCarte(parent, y, 116);
            AjouterLabelSection(carte, "RéSULTAT", 20, 14);

            lblResultat.Parent = carte;
            lblResultat.Location = new Point(16, 38);
            lblResultat.Size = new Size(448, 62);
            lblResultat.Font = new Font("Segoe UI Light", 26f);
            lblResultat.ForeColor = _textMuted;
            lblResultat.BackColor = Color.Transparent;
            lblResultat.Text = "—";  // tiret long
            lblResultat.AutoSize = false;
            lblResultat.TextAlign = ContentAlignment.MiddleCenter;
            lblResultat.Padding = new Padding(0);

            _lblResultat = lblResultat;

            return y + 116;
        }

        // ══════════════════════════════════════════════════════
        //  CARTE HISTORIQUE
        // ══════════════════════════════════════════════════════
        private void AjouterCarteHistorique(Panel parent, int y)
        {
            var carte = CreerCarte(parent, y, 290);
            AjouterLabelSection(carte, "HISTORIQUE", 20, 16);

            var btnVider = new Button
            {
                Text = "Vider",
                Location = new Point(295 ,10),
                Size = new Size(90, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = _textMuted,
                Font = new Font("Segoe UI", 8f),
                Cursor = Cursors.Hand
            };
            btnVider.FlatAppearance.BorderSize = 1;
            btnVider.FlatAppearance.BorderColor = _border;
            btnVider.Click += (s, e) => { _historique.Clear(); _listHistorique.Items.Clear(); };
            carte.Controls.Add(btnVider);

            _listHistorique = new ListBox
            {
                Location = new Point(20, 42),
                Size = new Size(440, 234),
                Font = new Font("Segoe UI", 9f),
                BackColor = _surface2,
                ForeColor = _textPrimary,
                BorderStyle = BorderStyle.None,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 34
            };
            _listHistorique.DrawItem += ListHistorique_DrawItem;
            carte.Controls.Add(_listHistorique);
        }

        // ══════════════════════════════════════════════════════
        //  HELPERS UI
        // ══════════════════════════════════════════════════════
        private Panel CreerCarte(Panel parent, int y, int height)
        {
            var c = new Panel { Location = new Point(20, y), Size = new Size(480, height), BackColor = _surface };
            c.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = RoundedRect(new Rectangle(0, 0, c.Width - 1, c.Height - 1), 10);
                using var brush = new SolidBrush(_surface);
                e.Graphics.FillPath(brush, path);
                using var pen = new Pen(_border);
                e.Graphics.DrawPath(pen, path);
            };
            parent.Controls.Add(c);
            return c;
        }

        private void AjouterLabelSection(Control parent, string texte, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = texte,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                ForeColor = _textMuted,
                Location = new Point(x, y),
                AutoSize = true,
                BackColor = Color.Transparent
            });
        }

        private Button CreerBoutonSec(string texte, Point pos, int w, int h)
        {
            var b = new Button
            {
                Text = texte,
                Location = pos,
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                BackColor = _surface2,
                ForeColor = _textMuted,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = _border;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 48, 58);
            b.MouseEnter += (s, e) => b.ForeColor = _textPrimary;
            b.MouseLeave += (s, e) => b.ForeColor = _textMuted;
            return b;
        }

        private static void DessinPanelRond(Graphics g, Panel p, int r)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = RoundedRect(new Rectangle(0, 0, p.Width - 1, p.Height - 1), r);
            using var brush = new SolidBrush(Color.FromArgb(30, 37, 46));
            g.FillPath(brush, path);
            using var pen = new Pen(Color.FromArgb(48, 54, 61));
            g.DrawPath(pen, path);
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, radius * 2, radius * 2, 180, 90);
            p.AddArc(r.Right - radius * 2, r.Y, radius * 2, radius * 2, 270, 90);
            p.AddArc(r.Right - radius * 2, r.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            p.AddArc(r.X, r.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            p.CloseFigure();
            return p;
        }

        // ══════════════════════════════════════════════════════
        //  OWNER DRAW COMBOBOX
        // ══════════════════════════════════════════════════════
        private void CmbConversion_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var item = cmbConversion.Items[e.Index]?.ToString() ?? "";
            bool isHeader = item.StartsWith("---");
            bool selected = (e.State & DrawItemState.Selected) != 0 && !isHeader;

            var bgColor = isHeader ? Color.FromArgb(13, 17, 23)
                        : selected ? Color.FromArgb(40, 88, 166, 255)
                        : _surface2;
            e.Graphics.FillRectangle(new SolidBrush(bgColor), e.Bounds);

            if (isHeader)
            {
                // Ligne séparatrice + label catégorie
                string cat = item.Replace("---", "").Trim();
                using var penLine = new Pen(Color.FromArgb(48, 54, 61));
                int midY = e.Bounds.Y + e.Bounds.Height / 2;
                e.Graphics.DrawLine(penLine, e.Bounds.X + 8, midY, e.Bounds.X + 18, midY);
                e.Graphics.DrawString(cat, new Font("Segoe UI", 8f, FontStyle.Bold),
                    new SolidBrush(_textMuted),
                    new Rectangle(e.Bounds.X + 24, e.Bounds.Y, e.Bounds.Width - 24, e.Bounds.Height),
                    new StringFormat { LineAlignment = StringAlignment.Center });
            }
            else
            {
                var color = selected ? _accent : _textPrimary;
                e.Graphics.DrawString(item, new Font("Segoe UI", 9.5f),
                    new SolidBrush(color),
                    new Rectangle(e.Bounds.X + 14, e.Bounds.Y, e.Bounds.Width - 14, e.Bounds.Height),
                    new StringFormat { LineAlignment = StringAlignment.Center });
            }
        }

        // ══════════════════════════════════════════════════════
        //  OWNER DRAW LISTBOX HISTORIQUE
        // ══════════════════════════════════════════════════════
        private void ListHistorique_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var text = _listHistorique.Items[e.Index]?.ToString() ?? "";
            bool even = e.Index % 2 == 0;
            bool sel = (e.State & DrawItemState.Selected) != 0;
            var bgColor = sel ? Color.FromArgb(40, 88, 166, 255)
                        : even ? _surface2
                        : Color.FromArgb(26, 31, 38);

            e.Graphics.FillRectangle(new SolidBrush(bgColor), e.Bounds);
            e.Graphics.FillRectangle(new SolidBrush(_accent),
                new Rectangle(e.Bounds.X, e.Bounds.Y + 8, 3, e.Bounds.Height - 16));
            e.Graphics.DrawString(text, new Font("Segoe UI", 8.5f), new SolidBrush(_textPrimary),
                new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height),
                new StringFormat { LineAlignment = StringAlignment.Center });
        }

        // ══════════════════════════════════════════════════════
        //  PEUPLEMENT COMBO
        // ══════════════════════════════════════════════════════
        private void PeuplementCombo()
        {
            cmbConversion.Items.Clear();
            var cats = _conversions.Select(c => c.Cat).Distinct();
            foreach (var cat in cats)
            {
                cmbConversion.Items.Add($"--- {cat}");        // en-tête non sélectionnable
                foreach (var conv in _conversions.Where(c => c.Cat == cat))
                    cmbConversion.Items.Add(conv.Label);
            }
            // Sélectionner la 1ère conversion réelle (index 1)
            for (int i = 0; i < cmbConversion.Items.Count; i++)
            {
                if (cmbConversion.Items[i] is string s && !s.StartsWith("---"))
                { cmbConversion.SelectedIndex = i; break; }
            }
        }

        private void CmbConversion_Changed(object? s, EventArgs e)
        {
            if (cmbConversion.SelectedItem is string txt && txt.StartsWith("---"))
            {
                int next = cmbConversion.SelectedIndex + 1;
                if (next < cmbConversion.Items.Count) cmbConversion.SelectedIndex = next;
                return;
            }
            MettreAJourUnites();
        }

        private void MettreAJourUnites()
        {
            var conv = GetConversionSelectionnee();
            if (conv == null || _lblUnite == null) return;
            _lblUnite.Text = $"{conv.UnitFrom}   →   {conv.UnitTo}";
        }

        private ConversionEntry? GetConversionSelectionnee()
        {
            var label = cmbConversion.SelectedItem?.ToString();
            return _conversions.FirstOrDefault(c => c.Label == label);
        }

        // ══════════════════════════════════════════════════════
        //  CONVERSION
        // ══════════════════════════════════════════════════════
        private void LancerConversion()
        {
            var conv = GetConversionSelectionnee();
            if (conv == null) return;

            string raw = txtValeur.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal valeur))
            { AfficherErreur("Nombre invalide"); return; }

            if ((conv.UnitFrom == "°C" && valeur < -273.15m) ||
                (conv.UnitFrom == "°F" && valeur < -459.67m) ||
                (conv.UnitFrom == "K" && valeur < 0m))
            { AfficherErreur("En dessous du zéro absolu !"); return; }

            decimal resultat = conv.Compute(valeur);
            _lblResultat.Text = $"{resultat:G8}  {conv.UnitTo}";
            _lblResultat.ForeColor = _success;
            _lblResultat.Font = new Font("Segoe UI", 22f);
            _btnCopier.Enabled = true;

            string entree = $"{valeur:G}  {conv.UnitFrom}  →  {resultat:G6}  {conv.UnitTo}";
            _historique.Insert(0, entree);
            if (_historique.Count > 50) _historique.RemoveAt(50);
            _listHistorique.Items.Clear();
            foreach (var l in _historique) _listHistorique.Items.Add(l);
        }

        private void AfficherErreur(string msg)
        {
            _lblResultat.Text = $"⚠  {msg}";
            _lblResultat.ForeColor = _error;
            _lblResultat.Font = new Font("Segoe UI", 13f);
            _btnCopier.Enabled = false;
        }

        private void Effacer()
        {
            txtValeur.Clear();
            _lblResultat.Text = "—";  // tiret long
            _lblResultat.ForeColor = _textMuted;
            _lblResultat.Font = new Font("Segoe UI", 22f);
            _btnCopier.Enabled = false;
            txtValeur.Focus();
        }

        private void CopierResultat()
        {
            if (_lblResultat.Text == "—") return;
            Clipboard.SetText(_lblResultat.Text);
            string original = _btnCopier.Text;
            _btnCopier.Text = "✓  Copié !";
            _btnCopier.ForeColor = _success;
            var timer = new System.Windows.Forms.Timer { Interval = 1500 };
            timer.Tick += (s, e) => { _btnCopier.Text = original; _btnCopier.ForeColor = _textMuted; timer.Stop(); };
            timer.Start();
        }

        // ══════════════════════════════════════════════════════
        //  VALIDATION CLAVIER
        // ══════════════════════════════════════════════════════
        private void TxtValeur_KeyPress(object? sender, KeyPressEventArgs e)
        {
            bool digit = char.IsDigit(e.KeyChar);
            bool ctrl = char.IsControl(e.KeyChar);
            bool sep = (e.KeyChar == ',' || e.KeyChar == '.') &&
                         !txtValeur.Text.Contains(',') && !txtValeur.Text.Contains('.');
            bool minus = e.KeyChar == '-' && txtValeur.SelectionStart == 0 && !txtValeur.Text.Contains('-');
            if (!digit && !ctrl && !sep && !minus) e.Handled = true;
        }

        // ══════════════════════════════════════════════════════
        //  EVENT Form Load
        // ══════════════════════════════════════════════════════
        private void Form1_Load(object sender, EventArgs e) { }
    }
}