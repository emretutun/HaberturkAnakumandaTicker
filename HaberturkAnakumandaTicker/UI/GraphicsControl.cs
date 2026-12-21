using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    /// <summary>Grafik kartları Designer'da düzenlenir. Kartlar sahne tanımlarına anahtarla bağlanır.</summary>
    public sealed partial class GraphicsControl : UserControl, IReloadable
    {
        private sealed class Card
        {
            public readonly SceneConfig.GraphicDef Definition;
            public readonly Label State;
            public readonly Button In;
            public readonly Button Out;
            public readonly TextBox Text;
            public bool InTransition;

            public Card(string key, Label state, Button takeIn, Button takeOut, TextBox text = null)
            {
                Definition = Array.Find(SceneConfig.Graphics, g => g.Key == key);
                if (Definition == null) throw new InvalidOperationException("Grafik tanımı bulunamadı. " + key);
                State = state;
                In = takeIn;
                Out = takeOut;
                Text = text;
            }
        }

        private readonly Card[] _cards;
        private Broadcaster _broadcaster;

        public GraphicsControl()
        {
            InitializeComponent();
            _cards = new[]
            {
                new Card("canli", lblLiveState, btnLiveIn, btnLiveOut, txtLive),
                new Card("lokasyon", lblLocationState, btnLocationIn, btnLocationOut, txtLocation),
                new Card("solust", lblTopLeftState, btnTopLeftIn, btnTopLeftOut, txtTopLeft),
                new Card("twitter", lblSocialState, btnSocialIn, btnSocialOut, txtSocial),
                new Card("saat", lblClockState, btnClockIn, btnClockOut),
                new Card(SceneConfig.GraphicSmartSignKey, lblSignsState, btnSignsIn, btnSignsOut),
                new Card("secimsayac", lblElectionState, btnElectionIn, btnElectionOut),
                new Card("29ekim", lblOctoberState, btnOctoberIn, btnOctoberOut),
                new Card("yas", lblMourningState, btnMourningIn, btnMourningOut),
                new Card("reklam", lblAdBreakState, btnAdBreakIn, btnAdBreakOut)
            };
        }

        public void Initialize(Broadcaster broadcaster)
        {
            _broadcaster = broadcaster;
        }

        private void txtGraphic_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            TakeIn(Array.Find(_cards, c => c.Text == sender));
        }

        private void btnGraphicIn_Click(object sender, EventArgs e)
        {
            TakeIn(Array.Find(_cards, c => c.In == sender));
        }

        private void btnGraphicOut_Click(object sender, EventArgs e)
        {
            var card = Array.Find(_cards, c => c.Out == sender);
            if (card != null) Run(() => _broadcaster.GraphicOut(card.Definition));
        }

        private void TakeIn(Card card)
        {
            if (card == null) return;
            Run(() =>
            {
                if (card.Definition.Key == SceneConfig.GraphicSmartSignKey)
                {
                    var signs = new List<string>();
                    foreach (Control control in flowSigns.Controls)
                    {
                        var box = control as CheckBox;
                        if (box != null && box.Checked) signs.Add((string)box.Tag);
                    }
                    if (signs.Count == 0) throw new VizException("En az bir işaret seçin.");
                    _broadcaster.SetSmartSigns(signs);
                }
                _broadcaster.GraphicIn(card.Definition, card.Text?.Text);
            });
        }

        public void ReloadData()
        {
            RefreshStates(true);
        }

        /// <summary>Yalnızca durumu ve gerekirse boş alanların sahnedeki metinlerini okur.</summary>
        public void RefreshStates(bool readTexts, bool sceneAvailable = true)
        {
            RefreshCards(readTexts, false, sceneAvailable);
        }

        private void tmrTransition_Tick(object sender, EventArgs e)
        {
            RefreshCards(false, true, true);
        }

        private void RefreshCards(bool readTexts, bool transitionsOnly, bool sceneAvailable)
        {
            if (_broadcaster == null) return;
            bool pending = false;
            foreach (var card in _cards)
            {
                if (transitionsOnly && !card.InTransition) continue;
                Broadcaster.GraphicState state;
                try
                {
                    state = sceneAvailable ? _broadcaster.ReadGraphicState(card.Definition) : Broadcaster.GraphicState.Unknown;
                    if (sceneAvailable && readTexts && card.Text != null && string.IsNullOrWhiteSpace(card.Text.Text))
                        card.Text.Text = _broadcaster.ReadGraphicText(card.Definition);
                }
                catch (VizException)
                {
                    state = Broadcaster.GraphicState.Unknown;
                }

                card.InTransition = state == Broadcaster.GraphicState.Entering ||
                    state == Broadcaster.GraphicState.Leaving;
                if (card.InTransition)
                {
                    pending = true;
                    card.State.Text = "●  Geçişte";
                    card.State.ForeColor = Color.FromArgb(133, 77, 14);
                    card.State.BackColor = Color.FromArgb(255, 246, 223);
                }
                else if (state != Broadcaster.GraphicState.On)
                {
                    card.State.Text = state == Broadcaster.GraphicState.Off ? "●  Kapalı" : "●  Bilinmiyor";
                    card.State.ForeColor = Color.FromArgb(82, 102, 125);
                    card.State.BackColor = Color.FromArgb(241, 244, 248);
                }
                else if (card.Definition.IsMode)
                {
                    card.State.Text = "●  AÇIK";
                    card.State.ForeColor = Color.FromArgb(33, 95, 175);
                    card.State.BackColor = Color.FromArgb(228, 239, 253);
                }
                else
                {
                    card.State.Text = "●  YAYINDA";
                    card.State.ForeColor = Color.FromArgb(184, 46, 64);
                    card.State.BackColor = Color.FromArgb(253, 236, 239);
                }
            }
            tmrTransition.Enabled = pending;
        }

        private void Run(Action action)
        {
            if (_broadcaster == null) { Ui.Info("Yayın bağlantısı hazır değil."); return; }
            Cursor = Cursors.WaitCursor;
            try { action(); }
            catch (Exception ex) { Ui.Error(ex); }
            finally { Cursor = Cursors.Default; }
            RefreshStates(false);
        }
    }
}
