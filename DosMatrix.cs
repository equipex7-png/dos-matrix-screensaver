using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace DosMatrixSaver
{
    public class SaverConfig
    {
        public int MonitorCount = 1;          // 1, 2 ou 3
        public bool RealScreensOnly = true;   // true = só telas físicas reais
        public int SpeedMode = 0;             // 0 = Lento, 1 = Normal, 2 = Dinâmico
        public int MatrixMode = 1;            // 0 = Desligada, 1 = Discreta, 2 = Mínima
        public int FontSizeMode = 1;          // 0 = Pequena (10), 1 = Média (12), 2 = Grande (15)
        public bool HighMouseTolerance = true;// true = 25px + 2s carência

        // Opções CRT e Scanlines
        public int ScanlineIntensity = 1;     // 0 = Desligada, 1 = Suave, 2 = Média, 3 = Forte
        public int ScanlineSpacing = 2;       // 0 = A cada 2 px, 1 = A cada 3 px, 2 = A cada 4 px
        public bool CrtSimulation = true;     // true = vinheta e brilho de tubo CRT
        public int ColorTheme = 0;            // 0 = Verde, 1 = Âmbar, 2 = Branco

        private static string ConfigPath
        {
            get
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string dir = Path.Combine(appData, "DosMatrix");
                if (!Directory.Exists(dir))
                {
                    try { Directory.CreateDirectory(dir); } catch { }
                }
                return Path.Combine(dir, "DosMatrix.cfg");
            }
        }

        public static SaverConfig Load()
        {
            SaverConfig cfg = new SaverConfig();
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string[] lines = File.ReadAllLines(ConfigPath);
                    foreach (string line in lines)
                    {
                        string[] parts = line.Split('=');
                        if (parts.Length != 2) continue;
                        string key = parts[0].Trim();
                        string val = parts[1].Trim();
                        int n;
                        bool b;

                        if (key == "MonitorCount" && int.TryParse(val, out n) && n >= 1 && n <= 3)
                            cfg.MonitorCount = n;
                        else if (key == "RealScreensOnly" && bool.TryParse(val, out b))
                            cfg.RealScreensOnly = b;
                        else if (key == "SpeedMode" && int.TryParse(val, out n) && n >= 0 && n <= 2)
                            cfg.SpeedMode = n;
                        else if (key == "MatrixMode" && int.TryParse(val, out n) && n >= 0 && n <= 2)
                            cfg.MatrixMode = n;
                        else if (key == "FontSizeMode" && int.TryParse(val, out n) && n >= 0 && n <= 2)
                            cfg.FontSizeMode = n;
                        else if (key == "HighMouseTolerance" && bool.TryParse(val, out b))
                            cfg.HighMouseTolerance = b;
                        else if (key == "ScanlineIntensity" && int.TryParse(val, out n) && n >= 0 && n <= 3)
                            cfg.ScanlineIntensity = n;
                        else if (key == "ScanlineSpacing" && int.TryParse(val, out n) && n >= 0 && n <= 2)
                            cfg.ScanlineSpacing = n;
                        else if (key == "CrtSimulation" && bool.TryParse(val, out b))
                            cfg.CrtSimulation = b;
                        else if (key == "ColorTheme" && int.TryParse(val, out n) && n >= 0 && n <= 2)
                            cfg.ColorTheme = n;
                    }
                }
            }
            catch { }
            return cfg;
        }

        public void Save()
        {
            try
            {
                string[] lines = new string[]
                {
                    "MonitorCount=" + MonitorCount,
                    "RealScreensOnly=" + RealScreensOnly,
                    "SpeedMode=" + SpeedMode,
                    "MatrixMode=" + MatrixMode,
                    "FontSizeMode=" + FontSizeMode,
                    "HighMouseTolerance=" + HighMouseTolerance,
                    "ScanlineIntensity=" + ScanlineIntensity,
                    "ScanlineSpacing=" + ScanlineSpacing,
                    "CrtSimulation=" + CrtSimulation,
                    "ColorTheme=" + ColorTheme
                };
                File.WriteAllLines(ConfigPath, lines);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível guardar a configuração: " + ex.Message, "DOS MATRIX", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    public struct CrtPalette
    {
        public Color OldLine;
        public Color RecentLine;
        public Color Prompt;
        public Color MatrixHead;
        public Color MatrixTail;
        public Color GlowTint;

        public static CrtPalette FromTheme(int theme)
        {
            CrtPalette p = new CrtPalette();
            if (theme == 1) // Âmbar clássico (P3)
            {
                p.OldLine = Color.FromArgb(185, 105, 0);
                p.RecentLine = Color.FromArgb(255, 165, 0);
                p.Prompt = Color.FromArgb(255, 215, 110);
                p.MatrixHead = Color.FromArgb(255, 195, 70);
                p.MatrixTail = Color.FromArgb(170, 95, 0);
                p.GlowTint = Color.FromArgb(24, 255, 150, 0);
            }
            else if (theme == 2) // Branco fósforo (P4)
            {
                p.OldLine = Color.FromArgb(165, 175, 180);
                p.RecentLine = Color.FromArgb(230, 238, 242);
                p.Prompt = Color.FromArgb(255, 255, 255);
                p.MatrixHead = Color.FromArgb(245, 250, 255);
                p.MatrixTail = Color.FromArgb(150, 160, 168);
                p.GlowTint = Color.FromArgb(20, 220, 235, 245);
            }
            else // Verde (P31 / Matrix)
            {
                p.OldLine = Color.FromArgb(0, 195, 50);
                p.RecentLine = Color.FromArgb(0, 255, 65);
                p.Prompt = Color.FromArgb(145, 255, 175);
                p.MatrixHead = Color.FromArgb(120, 255, 150);
                p.MatrixTail = Color.FromArgb(0, 180, 45);
                p.GlowTint = Color.FromArgb(22, 0, 255, 65);
            }
            return p;
        }
    }

    public class ConfigForm : Form
    {
        private ComboBox cbMonitors;
        private CheckBox chkRealScreens;
        private ComboBox cbSpeed;
        private ComboBox cbMatrix;
        private ComboBox cbFont;
        private ComboBox cbColorTheme;
        private ComboBox cbScanlineIntensity;
        private ComboBox cbScanlineSpacing;
        private CheckBox chkCrtSim;
        private CheckBox chkMouseTol;
        private Button btnTest;
        private Button btnSave;
        private Button btnCancel;
        private SaverConfig config;

        public ConfigForm(SaverConfig currentConfig)
        {
            config = currentConfig;

            this.Text = "DOS MATRIX - Configurações";
            this.Size = new Size(455, 560);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(16, 20, 16);
            this.ForeColor = Color.FromArgb(120, 255, 140);
            this.Font = new Font("Consolas", 9.5f, FontStyle.Regular);

            int y = 18;

            AddLabel("Quantidade de monitores:", 22, y);
            cbMonitors = AddCombo(new string[] { "1 Monitor", "2 Monitores", "3 Monitores" }, 245, y - 3, 175);
            cbMonitors.SelectedIndex = Math.Max(0, Math.Min(2, config.MonitorCount - 1));
            y += 30;

            chkRealScreens = new CheckBox();
            chkRealScreens.Text = "Usar apenas monitores físicos reais";
            chkRealScreens.Location = new Point(24, y);
            chkRealScreens.Size = new Size(395, 22);
            chkRealScreens.Checked = config.RealScreensOnly;
            this.Controls.Add(chkRealScreens);
            y += 34;

            AddLabel("Cor CRT da época:", 22, y);
            cbColorTheme = AddCombo(new string[] { "Verde (P31 / Matrix)", "Âmbar (P3 Clássico)", "Branco (P4 Fósforo)" }, 245, y - 3, 175);
            cbColorTheme.SelectedIndex = config.ColorTheme;
            y += 34;

            AddLabel("Scanlines (intensidade):", 22, y);
            cbScanlineIntensity = AddCombo(new string[] { "Desligada", "Suave", "Média", "Forte" }, 245, y - 3, 175);
            cbScanlineIntensity.SelectedIndex = config.ScanlineIntensity;
            y += 34;

            AddLabel("Quantidade / passo de linhas:", 22, y);
            cbScanlineSpacing = AddCombo(new string[] { "Alta (a cada 2 px)", "Média (a cada 3 px)", "Baixa (a cada 4 px)" }, 245, y - 3, 175);
            cbScanlineSpacing.SelectedIndex = config.ScanlineSpacing;
            y += 34;

            chkCrtSim = new CheckBox();
            chkCrtSim.Text = "Simular monitor CRT (vinheta e brilho de tubo)";
            chkCrtSim.Location = new Point(24, y);
            chkCrtSim.Size = new Size(395, 22);
            chkCrtSim.Checked = config.CrtSimulation;
            this.Controls.Add(chkCrtSim);
            y += 34;

            AddLabel("Velocidade dos comandos:", 22, y);
            cbSpeed = AddCombo(new string[] { "Lento (leitura)", "Normal", "Dinâmico (variável)" }, 245, y - 3, 175);
            cbSpeed.SelectedIndex = config.SpeedMode;
            y += 34;

            AddLabel("Chuva Matrix ao fundo:", 22, y);
            cbMatrix = AddCombo(new string[] { "Desligada", "Discreta", "Mínima" }, 245, y - 3, 175);
            cbMatrix.SelectedIndex = config.MatrixMode;
            y += 34;

            AddLabel("Tamanho da fonte DOS:", 22, y);
            cbFont = AddCombo(new string[] { "Pequena (10 pt)", "Média (12 pt)", "Grande (15 pt)" }, 245, y - 3, 175);
            cbFont.SelectedIndex = config.FontSizeMode;
            y += 34;

            chkMouseTol = new CheckBox();
            chkMouseTol.Text = "Tolerância alta ao mouse (evita fechamento acidental)";
            chkMouseTol.Location = new Point(24, y);
            chkMouseTol.Size = new Size(405, 22);
            chkMouseTol.Checked = config.HighMouseTolerance;
            this.Controls.Add(chkMouseTol);
            y += 34;

            // Linha separadora e créditos
            Panel divider = new Panel();
            divider.BackColor = Color.FromArgb(45, 95, 55);
            divider.Location = new Point(22, y);
            divider.Size = new Size(398, 1);
            this.Controls.Add(divider);
            y += 8;

            Label lblCredits = new Label();
            lblCredits.Text = "Development: Jonas Mateus via Google Gemini AI\nData: 13/12/2026  |  Contato: ex7design@gmail.com";
            lblCredits.Location = new Point(22, y);
            lblCredits.Size = new Size(398, 34);
            lblCredits.ForeColor = Color.FromArgb(115, 185, 130);
            lblCredits.Font = new Font("Consolas", 8.5f, FontStyle.Regular);
            this.Controls.Add(lblCredits);
            y += 44;

            btnTest = MakeButton("Testar Agora", 22, y, 125, Color.FromArgb(20, 50, 75), Color.FromArgb(140, 220, 255));
            btnTest.Click += BtnTest_Click;
            this.Controls.Add(btnTest);

            btnSave = MakeButton("Guardar", 235, y, 85, Color.FromArgb(25, 65, 30), Color.FromArgb(160, 255, 175));
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = MakeButton("Cancelar", 328, y, 92, Color.FromArgb(35, 35, 35), Color.Gainsboro);
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);
        }

        private void AddLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(215, 22);
            this.Controls.Add(lbl);
        }

        private ComboBox AddCombo(string[] items, int x, int y, int width)
        {
            ComboBox cb = new ComboBox();
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.BackColor = Color.FromArgb(26, 32, 26);
            cb.ForeColor = Color.FromArgb(150, 255, 165);
            cb.FlatStyle = FlatStyle.Flat;
            cb.Location = new Point(x, y);
            cb.Size = new Size(width, 24);
            cb.Items.AddRange(items);
            this.Controls.Add(cb);
            return cb;
        }

        private Button MakeButton(string text, int x, int y, int w, Color bg, Color fg)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, 32);
            btn.BackColor = bg;
            btn.ForeColor = fg;
            btn.FlatStyle = FlatStyle.Flat;
            return btn;
        }

        private void ApplyFormToConfig()
        {
            config.MonitorCount = cbMonitors.SelectedIndex + 1;
            config.RealScreensOnly = chkRealScreens.Checked;
            config.ColorTheme = cbColorTheme.SelectedIndex;
            config.ScanlineIntensity = cbScanlineIntensity.SelectedIndex;
            config.ScanlineSpacing = cbScanlineSpacing.SelectedIndex;
            config.CrtSimulation = chkCrtSim.Checked;
            config.SpeedMode = cbSpeed.SelectedIndex;
            config.MatrixMode = cbMatrix.SelectedIndex;
            config.FontSizeMode = cbFont.SelectedIndex;
            config.HighMouseTolerance = chkMouseTol.Checked;
            config.Save();
        }

        private void BtnTest_Click(object sender, EventArgs e)
        {
            ApplyFormToConfig();
            try
            {
                Process.Start(Application.ExecutablePath, "/s");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao iniciar teste: " + ex.Message, "DOS MATRIX", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            ApplyFormToConfig();
            this.Close();
        }
    }

    static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main(string[] args)
        {
            try { SetProcessDPIAware(); } catch { }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string mode = "/s";
            if (args.Length > 0)
            {
                string arg = args[0].ToLower().Trim();
                if (arg.Length >= 2) mode = arg.Substring(0, 2);
            }

            SaverConfig cfg = SaverConfig.Load();

            if (mode == "/c")
            {
                Application.Run(new ConfigForm(cfg));
            }
            else if (mode == "/p")
            {
                return;
            }
            else
            {
                Screen[] screens = Screen.AllScreens;
                int targetCount = cfg.RealScreensOnly
                    ? Math.Min(cfg.MonitorCount, screens.Length)
                    : cfg.MonitorCount;

                for (int i = 0; i < targetCount; i++)
                {
                    Rectangle bounds;
                    if (i < screens.Length)
                    {
                        bounds = screens[i].Bounds;
                    }
                    else
                    {
                        Screen primary = Screen.PrimaryScreen;
                        int w = primary.Bounds.Width / 2;
                        int h = primary.Bounds.Height / 2;
                        int offsetX = ((i - screens.Length) % 2) * 80 + 40;
                        int offsetY = ((i - screens.Length) * 60) + 40;
                        bounds = new Rectangle(
                            primary.Bounds.X + offsetX,
                            primary.Bounds.Y + offsetY,
                            Math.Max(640, w),
                            Math.Max(480, h)
                        );
                    }

                    int seed = Environment.TickCount ^ (i * 7919 * 101) ^ Guid.NewGuid().GetHashCode();
                    ScreenSaverForm form = new ScreenSaverForm(bounds, seed, i + 1, cfg);
                    form.Show();

                    Thread.Sleep(35);
                }

                Application.Run();
            }
        }
    }

    public class TerminalPane
    {
        public List<string> Lines = new List<string>();
        public Queue<string> OutputQueue = new Queue<string>();
        public string CurrentCommand = "";
        public int TypedChars = 0;
        public string CurrentPrompt = @"C:\>";
        public int WaitTicks = 0;
        public bool IsTypingCommand = true;
        private Random rng;
        private int lastCmdIndex = -1;
        private int speedMode;

        private static readonly string[] Paths = {
            @"C:\>", @"C:\Windows\System32>", @"C:\Users\Admin>", @"C:\Logs>",
            @"D:\Backup\Sys>", @"C:\Program Files\Common Files>", @"C:\Temp\NetDiag>",
            @"C:\Windows\System32\drivers\etc>", @"E:\Vault\Telemetry>", @"C:\ProgramData\Services>"
        };

        public TerminalPane(int seed, int speedMode)
        {
            this.speedMode = speedMode;
            rng = new Random(seed);
            CurrentPrompt = Paths[rng.Next(Paths.Length)];
            WaitTicks = rng.Next(2, 20);
            EnqueueNextCommand();
        }

        public void Update(int maxLines)
        {
            if (WaitTicks > 0)
            {
                WaitTicks--;
                return;
            }

            if (IsTypingCommand)
            {
                if (TypedChars < CurrentCommand.Length)
                {
                    TypedChars++;
                    if (speedMode == 0) WaitTicks = rng.Next(2, 6);
                    else if (speedMode == 1) WaitTicks = rng.Next(1, 3);
                    else WaitTicks = rng.Next(0, 5);
                }
                else
                {
                    Lines.Add(CurrentPrompt + CurrentCommand);
                    IsTypingCommand = false;
                    WaitTicks = (speedMode == 1) ? rng.Next(5, 12) : rng.Next(10, 22);
                }
            }
            else
            {
                if (OutputQueue.Count > 0)
                {
                    int burst = (speedMode == 2 && rng.Next(0, 100) < 35) ? rng.Next(2, 4) : 1;
                    for (int i = 0; i < burst && OutputQueue.Count > 0; i++)
                    {
                        Lines.Add(OutputQueue.Dequeue());
                    }

                    if (speedMode == 0) WaitTicks = rng.Next(4, 12);
                    else if (speedMode == 1) WaitTicks = rng.Next(2, 6);
                    else WaitTicks = rng.Next(1, 10);
                }
                else
                {
                    Lines.Add("");
                    WaitTicks = (speedMode == 1) ? rng.Next(12, 25) : rng.Next(25, 50);
                    EnqueueNextCommand();
                }
            }

            while (Lines.Count > maxLines)
            {
                Lines.RemoveAt(0);
            }
        }

        private void EnqueueNextCommand()
        {
            IsTypingCommand = true;
            TypedChars = 0;

            if (rng.Next(0, 100) < 60)
                CurrentPrompt = Paths[rng.Next(Paths.Length)];

            int totalCommands = 29;
            int cmdIndex;
            do
            {
                cmdIndex = rng.Next(totalCommands);
            } while (cmdIndex == lastCmdIndex);
            lastCmdIndex = cmdIndex;

            switch (cmdIndex)
            {
                case 0:
                    CurrentCommand = "dir /s /a";
                    OutputQueue.Enqueue(" O volume na unidade C é WINDOWS_SYS");
                    OutputQueue.Enqueue(" O Número de Série do Volume é " + rng.Next(1000, 9999).ToString("X") + "-" + rng.Next(1000, 9999).ToString("X"));
                    OutputQueue.Enqueue(" Pasta de " + CurrentPrompt.TrimEnd('>'));
                    string[] sysFiles = { "kernel32.dll", "ntdll.dll", "cmd.exe", "conhost.exe", "hal.dll", "win32k.sys", "tcpip.sys", "crypt32.dll", "ws2_32.dll", "volsnap.sys" };
                    for (int i = 0; i < rng.Next(5, 10); i++)
                    {
                        string f = sysFiles[rng.Next(sysFiles.Length)];
                        string size = rng.Next(12400, 985400).ToString("N0");
                        OutputQueue.Enqueue(string.Format("13/12/2026  17:{0:D2}    {1,12} {2}", rng.Next(10, 59), size, f));
                    }
                    OutputQueue.Enqueue(string.Format("               {0} arquivo(s)    {1:N0} bytes", rng.Next(12, 98), rng.Next(1500000, 9500000)));
                    break;

                case 1:
                    string ip = string.Format("{0}.{1}.{2}.{3}", rng.Next(1, 220), rng.Next(0, 255), rng.Next(0, 255), rng.Next(1, 254));
                    CurrentCommand = "ping " + ip + " -n 4";
                    OutputQueue.Enqueue("Disparando " + ip + " com 32 bytes de dados:");
                    for (int i = 0; i < 4; i++)
                    {
                        int ms = rng.Next(11, 68);
                        OutputQueue.Enqueue(string.Format("Resposta de {0}: bytes=32 tempo={1}ms TTL=118", ip, ms));
                    }
                    OutputQueue.Enqueue("Estatísticas do Ping para " + ip + ":");
                    OutputQueue.Enqueue("    Pacotes: Enviados = 4, Recebidos = 4, Perdidos = 0 (0% de perda)");
                    break;

                case 2:
                    CurrentCommand = "ipconfig /all";
                    OutputQueue.Enqueue("Configuração de IP do Windows");
                    OutputQueue.Enqueue("   Nome do host . . . . . . . . . . : NODE-MATRIX-" + rng.Next(10, 99));
                    OutputQueue.Enqueue("   Sufixo DNS primário. . . . . . . : local.lan");
                    OutputQueue.Enqueue("   Endereço IPv4. . . . . . . . . . : 192.168." + rng.Next(0, 10) + "." + rng.Next(10, 250) + "(Preferencial)");
                    OutputQueue.Enqueue("   Máscara de Sub-rede . . . . . . : 255.255.255.0");
                    OutputQueue.Enqueue("   Gateway Padrão. . . . . . . . . : 192.168.1.1");
                    OutputQueue.Enqueue("   Servidores DNS. . . . . . . . . : 1.1.1.1 / 8.8.8.8");
                    break;

                case 3:
                    CurrentCommand = "tracert -d 104.21." + rng.Next(1, 99) + "." + rng.Next(1, 250);
                    OutputQueue.Enqueue("Rastreando a rota com no máximo 30 saltos:");
                    for (int h = 1; h <= rng.Next(4, 7); h++)
                    {
                        OutputQueue.Enqueue(string.Format("  {0,2}    {1,2} ms    {2,2} ms    {3,2} ms  10.{4}.{5}.{6}",
                            h, rng.Next(2, 15) * h, rng.Next(2, 15) * h, rng.Next(2, 15) * h, rng.Next(10, 250), rng.Next(1, 254), rng.Next(1, 254)));
                    }
                    OutputQueue.Enqueue("Rastreamento concluído.");
                    break;

                case 4:
                    CurrentCommand = "netstat -ano | findstr ESTABLISHED";
                    for (int i = 0; i < rng.Next(4, 8); i++)
                    {
                        OutputQueue.Enqueue(string.Format("  TCP    192.168.1.105:{0}    172.217.{1}.{2}:443    ESTABLISHED     {3}",
                            rng.Next(49152, 65000), rng.Next(1, 250), rng.Next(1, 250), rng.Next(1024, 18400)));
                    }
                    break;

                case 5:
                    CurrentCommand = "tasklist /fi \"MEMUSAGE gt 20000\"";
                    OutputQueue.Enqueue("Nome da imagem                 PID Nome da sessão       Memória");
                    OutputQueue.Enqueue("========================= ======== ================ ===========");
                    string[] procs = { "svchost.exe", "explorer.exe", "csrss.exe", "lsass.exe", "dwm.exe", "Memory Compression", "MsMpEng.exe", "audiodg.exe" };
                    for (int i = 0; i < 5; i++)
                    {
                        OutputQueue.Enqueue(string.Format("{0,-25} {1,8} Services         {2,7:N0} K",
                            procs[rng.Next(procs.Length)], rng.Next(400, 9800), rng.Next(21000, 240000)));
                    }
                    break;

                case 6:
                    CurrentCommand = "chkdsk C: /scan";
                    OutputQueue.Enqueue("O tipo do sistema de arquivos é NTFS.");
                    OutputQueue.Enqueue("Estágio 1: examinando a estrutura básica do sistema de arquivos...");
                    OutputQueue.Enqueue("  458752 registros de arquivos processados. Verificação concluída.");
                    OutputQueue.Enqueue("Estágio 2: examinando a vinculação de nomes de arquivos...");
                    OutputQueue.Enqueue("  591204 entradas de índice processadas. Verificação concluída.");
                    OutputQueue.Enqueue("O Windows examinou o sistema de arquivos e não encontrou problemas.");
                    break;

                case 7:
                    CurrentCommand = "systeminfo | findstr /B /C:\"Nome\" /C:\"Memória\"";
                    OutputQueue.Enqueue("Nome do host:                DESKTOP-MATRIX");
                    OutputQueue.Enqueue("Nome do sistema operacional: Microsoft Windows 10 Pro");
                    OutputQueue.Enqueue("Memória física total:        16.384 MB");
                    OutputQueue.Enqueue("Memória física disponível:   " + rng.Next(6400, 11800).ToString("N0") + " MB");
                    break;

                case 8:
                    CurrentCommand = "tree C:\\Windows\\Boot /f";
                    OutputQueue.Enqueue("Listagem de caminhos de pasta");
                    OutputQueue.Enqueue("C:\\WINDOWS\\BOOT");
                    OutputQueue.Enqueue("├───DVD");
                    OutputQueue.Enqueue("│   └───EFI");
                    OutputQueue.Enqueue("│           bcd.efi");
                    OutputQueue.Enqueue("├───EFI");
                    OutputQueue.Enqueue("│       bootmgfw.efi");
                    OutputQueue.Enqueue("│       bootmgr.efi");
                    OutputQueue.Enqueue("└───PCAT");
                    OutputQueue.Enqueue("        memtest.exe");
                    break;

                case 9:
                    CurrentCommand = "sfc /verifyonly";
                    OutputQueue.Enqueue("Iniciando verificação de arquivos do sistema...");
                    OutputQueue.Enqueue("Verificação 25% concluída.");
                    OutputQueue.Enqueue("Verificação 68% concluída.");
                    OutputQueue.Enqueue("Verificação 100% concluída.");
                    OutputQueue.Enqueue("A Proteção de Recursos do Windows não encontrou nenhuma violação de integridade.");
                    break;

                case 10:
                    CurrentCommand = "arp -a";
                    OutputQueue.Enqueue("Interface: 192.168.1.105 --- 0x7");
                    OutputQueue.Enqueue("  Endereço da Internet  Endereço físico       Tipo");
                    for (int i = 1; i <= 4; i++)
                    {
                        OutputQueue.Enqueue(string.Format("  192.168.1.{0,-11} {1:X2}-{2:X2}-{3:X2}-{4:X2}-{5:X2}-{6:X2}     dinâmico",
                            i * 12, rng.Next(256), rng.Next(256), rng.Next(256), rng.Next(256), rng.Next(256), rng.Next(256)));
                    }
                    break;

                case 11:
                    CurrentCommand = "driverquery /fo table | more";
                    OutputQueue.Enqueue("Nome do módulo Nome de exibição       Tipo de driver");
                    OutputQueue.Enqueue("============== ====================== ==============");
                    OutputQueue.Enqueue("ACPI           Driver Microsoft ACPI  Kernel        ");
                    OutputQueue.Enqueue("nvlddmkm       NVIDIA Display Driver  Kernel        ");
                    OutputQueue.Enqueue("NTFS           Sistema de Arquivos    File System   ");
                    OutputQueue.Enqueue("Tcpip          Driver de Protocolo IP Kernel        ");
                    break;

                case 12:
                    CurrentCommand = @"rd /s /q C:\Temp\Cache && mkdir C:\Temp\Cache";
                    OutputQueue.Enqueue("Diretório temporário purgado com sucesso.");
                    OutputQueue.Enqueue(@"C:\>copy C:\Windows\System32\drivers\etc\hosts C:\Logs\hosts.bak");
                    OutputQueue.Enqueue("        1 arquivo(s) copiado(s).");
                    break;

                case 13:
                    CurrentCommand = @"robocopy C:\SysData D:\Mirror\SysData /MIR /R:1 /W:1 /NP";
                    OutputQueue.Enqueue("-------------------------------------------------------------------------------");
                    OutputQueue.Enqueue("   ROBOCOPY     ::     Robust File Copy for Windows");
                    OutputQueue.Enqueue("-------------------------------------------------------------------------------");
                    OutputQueue.Enqueue("      Origem : C:\\SysData\\");
                    OutputQueue.Enqueue("     Destino : D:\\Mirror\\SysData\\");
                    OutputQueue.Enqueue("     Opções : /MIR /COPY:DAT /R:1 /W:1");
                    OutputQueue.Enqueue("   Diretórios:    14   Copiados:     2   Ignorados:    12");
                    OutputQueue.Enqueue("     Arquivos:   128   Copiados:    19   Ignorados:   109");
                    break;

                case 14:
                    CurrentCommand = "bcdedit /enum {current}";
                    OutputQueue.Enqueue("Carregador de inicialização do Windows");
                    OutputQueue.Enqueue("----------------------------------");
                    OutputQueue.Enqueue("identificador             {current}");
                    OutputQueue.Enqueue("device                    partition=C:");
                    OutputQueue.Enqueue("path                      \\Windows\\system32\\winload.efi");
                    OutputQueue.Enqueue("description               Windows 10 Pro");
                    OutputQueue.Enqueue("nx                        OptIn");
                    break;

                case 15:
                    CurrentCommand = "fsutil fsinfo ntfsinfo C:";
                    OutputQueue.Enqueue("Número de Série do Volume NTFS : 0x" + rng.Next(10000000, 99999999).ToString("X"));
                    OutputQueue.Enqueue("Versão NTFS                    : 3.1");
                    OutputQueue.Enqueue("Versão do LFS                  : 2.0");
                    OutputQueue.Enqueue("Número de Setores               : 0x000000003a380000");
                    OutputQueue.Enqueue("Bytes por Setor                : 512");
                    OutputQueue.Enqueue("Bytes por Cluster              : 4096");
                    break;

                case 16:
                    CurrentCommand = "route print 0.0.0.0";
                    OutputQueue.Enqueue("Tabela de rotas IPv4");
                    OutputQueue.Enqueue("===========================================================================");
                    OutputQueue.Enqueue("Rotas ativas:");
                    OutputQueue.Enqueue("Destino de rede  Máscara de rede  Endereço do gateway   Interface   Métrica");
                    OutputQueue.Enqueue("          0.0.0.0          0.0.0.0      192.168.1.1    192.168.1.105     25");
                    OutputQueue.Enqueue("===========================================================================");
                    break;

                case 17:
                    CurrentCommand = "netsh wlan show interfaces";
                    OutputQueue.Enqueue("Há 1 interface no sistema:");
                    OutputQueue.Enqueue("    Nome                   : Wi-Fi");
                    OutputQueue.Enqueue("    Descrição              : Intel(R) Wi-Fi 6 AX201 160MHz");
                    OutputQueue.Enqueue("    Estado                 : conectado");
                    OutputQueue.Enqueue("    Canal                  : " + rng.Next(36, 165));
                    OutputQueue.Enqueue("    Sinal                  : " + rng.Next(78, 99) + "%");
                    break;

                case 18:
                    CurrentCommand = "wmic cpu get Name,NumberOfCores,LoadPercentage";
                    OutputQueue.Enqueue("LoadPercentage  Name                                      NumberOfCores");
                    OutputQueue.Enqueue(string.Format("      {0,-10}  AMD Ryzen 7 / Intel Core i7 Series        {1}", rng.Next(4, 38), rng.Next(6, 16)));
                    break;

                case 19:
                    CurrentCommand = "wevtutil qe System /c:3 /rd:true /f:text | findstr /C:\"Data:\" /C:\"ID do Evento:\"";
                    OutputQueue.Enqueue("  Data: 13/12/2026T17:0" + rng.Next(0, 9) + ":" + rng.Next(10, 59) + ".412Z");
                    OutputQueue.Enqueue("  ID do Evento: 7036");
                    OutputQueue.Enqueue("  Data: 13/12/2026T17:0" + rng.Next(0, 9) + ":" + rng.Next(10, 59) + ".108Z");
                    OutputQueue.Enqueue("  ID do Evento: 10016");
                    break;

                case 20:
                    string[] domains = { "dns.google", "cloudflare.com", "github.com", "microsoft.com" };
                    string dom = domains[rng.Next(domains.Length)];
                    CurrentCommand = "nslookup " + dom + " 1.1.1.1";
                    OutputQueue.Enqueue("Servidor:  one.one.one.one");
                    OutputQueue.Enqueue("Address:  1.1.1.1");
                    OutputQueue.Enqueue("Não é resposta autorizada:");
                    OutputQueue.Enqueue("Nome:    " + dom);
                    OutputQueue.Enqueue("Addresses:  " + rng.Next(1, 220) + "." + rng.Next(1, 250) + "." + rng.Next(1, 250) + "." + rng.Next(1, 250));
                    break;

                case 21:
                    CurrentCommand = "sc query state= all | findstr /C:\"SERVICE_NAME:\" /C:\"STATE\"";
                    OutputQueue.Enqueue("SERVICE_NAME: Dhcp");
                    OutputQueue.Enqueue("        STATE              : 4  RUNNING");
                    OutputQueue.Enqueue("SERVICE_NAME: Dnscache");
                    OutputQueue.Enqueue("        STATE              : 4  RUNNING");
                    OutputQueue.Enqueue("SERVICE_NAME: Winmgmt");
                    OutputQueue.Enqueue("        STATE              : 4  RUNNING");
                    break;

                case 22:
                    CurrentCommand = "powercfg /devicequery wake_armed";
                    OutputQueue.Enqueue("HID Keyboard Device");
                    OutputQueue.Enqueue("HID-compliant mouse");
                    OutputQueue.Enqueue("Intel(R) Ethernet Connection");
                    break;

                case 23:
                    CurrentCommand = @"forfiles /p C:\Logs /m *.log /c ""cmd /c echo @file @fsize bytes""";
                    OutputQueue.Enqueue("\"sys_audit_01.log\" 48120 bytes");
                    OutputQueue.Enqueue("\"net_trace_02.log\" 112904 bytes");
                    OutputQueue.Enqueue("\"kernel_dump.log\" 894120 bytes");
                    break;

                case 24:
                    CurrentCommand = "netsh advfirewall show allprofiles state";
                    OutputQueue.Enqueue("Configurações de Perfil de Domínio:");
                    OutputQueue.Enqueue("Estado                                ATIVADO");
                    OutputQueue.Enqueue("Configurações de Perfil Particular:");
                    OutputQueue.Enqueue("Estado                                ATIVADO");
                    OutputQueue.Enqueue("Configurações de Perfil Público:");
                    OutputQueue.Enqueue("Estado                                ATIVADO");
                    break;

                case 25:
                    CurrentCommand = "certutil -store Root | findstr /C:\"Requerente:\" | more";
                    OutputQueue.Enqueue("Requerente: CN=Microsoft Root Certificate Authority 2011");
                    OutputQueue.Enqueue("Requerente: CN=DigiCert Global Root G2");
                    OutputQueue.Enqueue("Requerente: CN=ISRG Root X1, O=Internet Security Research Group");
                    OutputQueue.Enqueue("CertUtil: -store comando concluído com êxito.");
                    break;

                case 26:
                    CurrentCommand = "wmic logicaldisk get DeviceID,FileSystem,FreeSpace,Size";
                    OutputQueue.Enqueue("DeviceID  FileSystem  FreeSpace     Size");
                    OutputQueue.Enqueue("C:        NTFS        248192040960  511482040320");
                    OutputQueue.Enqueue("D:        NTFS        612940120064  1000202043392");
                    break;

                case 27:
                    CurrentCommand = "diskpart /s C:\\Temp\\list_vols.txt";
                    OutputQueue.Enqueue("Microsoft DiskPart versão 10.0.19041.3636");
                    OutputQueue.Enqueue("  Volume ###  Ltr  Rótulo       Fs     Tipo        Tamanho     Status");
                    OutputQueue.Enqueue("  ----------  ---  -----------  -----  ----------  ----------  ---------");
                    OutputQueue.Enqueue("  Volume 0     C   WINDOWS_SYS  NTFS   Partição       476 GB  Íntegro");
                    OutputQueue.Enqueue("  Volume 1     D   DATA_VAULT   NTFS   Partição       931 GB  Íntegro");
                    break;

                case 28:
                    CurrentCommand = "cipher /c C:\\Logs\\audit_key.dat";
                    OutputQueue.Enqueue(" Listando C:\\Logs\\");
                    OutputQueue.Enqueue(" Novos arquivos adicionados a este diretório não serão criptografados.");
                    OutputQueue.Enqueue("U audit_key.dat");
                    break;
            }
        }
    }

    public class ScreenSaverForm : Form
    {
        private System.Windows.Forms.Timer mainTimer;
        private Point mouseLocation;
        private TerminalPane singlePane;
        private int monitorNumber;
        private SaverConfig config;
        private CrtPalette palette;
        private int startTick;

        private int[] matrixDrops;
        private Random matrixRng;
        private Font terminalFont;
        private Font matrixFont;
        private int lineHeight;

        public ScreenSaverForm(Rectangle bounds, int seed, int monitorNum, SaverConfig cfg)
        {
            this.monitorNumber = monitorNum;
            this.config = cfg;
            this.palette = CrtPalette.FromTheme(cfg.ColorTheme);
            this.matrixRng = new Random(seed ^ 0x5A5A5A);
            this.startTick = Environment.TickCount;

            this.StartPosition = FormStartPosition.Manual;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Bounds = bounds;
            this.Location = bounds.Location;
            this.Size = bounds.Size;
            this.BackColor = Color.Black;
            this.TopMost = true;
            this.DoubleBuffered = true;

            Cursor.Hide();

            float fontSize = 12f;
            lineHeight = 20;
            if (cfg.FontSizeMode == 0) { fontSize = 10f; lineHeight = 17; }
            else if (cfg.FontSizeMode == 2) { fontSize = 15f; lineHeight = 25; }

            terminalFont = new Font("Consolas", fontSize, FontStyle.Bold);
            matrixFont = new Font("Consolas", 10f, FontStyle.Regular);

            singlePane = new TerminalPane(seed, cfg.SpeedMode);

            int cols = Math.Max(10, bounds.Width / 18);
            matrixDrops = new int[cols];
            for (int i = 0; i < cols; i++)
                matrixDrops[i] = matrixRng.Next(-40, bounds.Height / 18);

            this.KeyDown += (s, e) => Application.Exit();
            this.MouseClick += (s, e) => Application.Exit();
            this.MouseMove += ScreenSaverForm_MouseMove;

            mainTimer = new System.Windows.Forms.Timer();
            mainTimer.Interval = (cfg.SpeedMode == 1) ? 45 : 60;
            mainTimer.Tick += MainTimer_Tick;
            mainTimer.Start();
        }

        private void ScreenSaverForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (config.HighMouseTolerance && (Environment.TickCount - startTick) < 2000)
            {
                mouseLocation = e.Location;
                return;
            }

            int threshold = config.HighMouseTolerance ? 25 : 8;
            if (!mouseLocation.IsEmpty)
            {
                if (Math.Abs(mouseLocation.X - e.X) > threshold || Math.Abs(mouseLocation.Y - e.Y) > threshold)
                {
                    Application.Exit();
                }
            }
            mouseLocation = e.Location;
        }

        private void MainTimer_Tick(object sender, EventArgs e)
        {
            int maxLines = (this.Height - 50) / lineHeight;
            singlePane.Update(maxLines);

            if (config.MatrixMode > 0)
            {
                int dropChance = (config.MatrixMode == 2) ? 14 : 30;
                for (int i = 0; i < matrixDrops.Length; i++)
                {
                    if (matrixRng.Next(0, 100) < dropChance)
                    {
                        matrixDrops[i]++;
                        if (matrixDrops[i] * 18 > this.Height && matrixRng.Next(0, 100) > 92)
                            matrixDrops[i] = 0;
                    }
                }
            }

            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            if (config.MatrixMode > 0)
            {
                int tailAlpha = (config.MatrixMode == 2) ? 18 : 32;
                int headAlpha = (config.MatrixMode == 2) ? 38 : 65;

                using (Brush dimMatrixBrush = new SolidBrush(Color.FromArgb(tailAlpha, palette.MatrixTail)))
                using (Brush headMatrixBrush = new SolidBrush(Color.FromArgb(headAlpha, palette.MatrixHead)))
                {
                    string glyphs = "0123456789ABCDEF@#$%&*<>[]{}";
                    for (int i = 0; i < matrixDrops.Length; i++)
                    {
                        int x = i * 18;
                        int y = matrixDrops[i] * 18;
                        if (y >= 0 && y < this.Height)
                        {
                            char c = glyphs[matrixRng.Next(glyphs.Length)];
                            g.DrawString(c.ToString(), matrixFont, headMatrixBrush, x, y);

                            for (int tail = 1; tail <= 5; tail++)
                            {
                                int ty = y - (tail * 18);
                                if (ty >= 0)
                                {
                                    char tc = glyphs[matrixRng.Next(glyphs.Length)];
                                    g.DrawString(tc.ToString(), matrixFont, dimMatrixBrush, x, ty);
                                }
                            }
                        }
                    }
                }
            }

            DrawPane(g, singlePane, 30, this.Width - 60);

            if (config.ScanlineIntensity > 0)
            {
                DrawScanlines(g);
            }

            if (config.CrtSimulation)
            {
                DrawCrtEffect(g);
            }
        }

        private void DrawPane(Graphics g, TerminalPane pane, int startX, int maxWidth)
        {
            using (Brush oldLineBrush = new SolidBrush(palette.OldLine))
            using (Brush recentLineBrush = new SolidBrush(palette.RecentLine))
            using (Brush promptBrush = new SolidBrush(palette.Prompt))
            using (Brush glowBrush = new SolidBrush(palette.GlowTint))
            {
                int y = 25;
                int total = pane.Lines.Count;
                for (int i = 0; i < total; i++)
                {
                    string line = pane.Lines[i];
                    bool isPrompt = line.StartsWith("C:\\") || line.StartsWith("D:\\") || line.StartsWith("E:\\");
                    Brush b;
                    if (isPrompt)
                        b = promptBrush;
                    else if (i < total - 12)
                        b = oldLineBrush;
                    else
                        b = recentLineBrush;

                    if (config.CrtSimulation && (isPrompt || i >= total - 4) && line.Length > 0)
                    {
                        g.DrawString(line, terminalFont, glowBrush, new RectangleF(startX + 1.5f, y + 0.5f, maxWidth, lineHeight + 2));
                    }

                    g.DrawString(line, terminalFont, b, new RectangleF(startX, y, maxWidth, lineHeight + 2));
                    y += lineHeight;
                }

                if (pane.IsTypingCommand)
                {
                    string typed = pane.CurrentPrompt + pane.CurrentCommand.Substring(0, pane.TypedChars);
                    bool cursorOn = (Environment.TickCount / 350) % 2 == 0;
                    if (cursorOn) typed += "█";

                    if (config.CrtSimulation)
                    {
                        g.DrawString(typed, terminalFont, glowBrush, new RectangleF(startX + 1.5f, y + 0.5f, maxWidth, lineHeight + 2));
                    }

                    g.DrawString(typed, terminalFont, promptBrush, new RectangleF(startX, y, maxWidth, lineHeight + 2));
                }
            }
        }

        private void DrawScanlines(Graphics g)
        {
            int alpha = 35;
            if (config.ScanlineIntensity == 2) alpha = 70;
            else if (config.ScanlineIntensity == 3) alpha = 115;

            int step = 2;
            if (config.ScanlineSpacing == 1) step = 3;
            else if (config.ScanlineSpacing == 2) step = 4;

            using (Pen linePen = new Pen(Color.FromArgb(alpha, 0, 0, 0), 1f))
            {
                for (int y = 0; y < this.Height; y += step)
                {
                    g.DrawLine(linePen, 0, y, this.Width, y);
                }
            }
        }

        private void DrawCrtEffect(Graphics g)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddRectangle(new Rectangle(0, 0, this.Width, this.Height));
                using (PathGradientBrush pgb = new PathGradientBrush(path))
                {
                    pgb.CenterPoint = new PointF(this.Width / 2f, this.Height / 2f);
                    pgb.CenterColor = Color.FromArgb(0, 0, 0, 0);
                    pgb.SurroundColors = new Color[] { Color.FromArgb(145, 0, 0, 0) };
                    pgb.FocusScales = new PointF(0.76f, 0.72f);
                    g.FillRectangle(pgb, 0, 0, this.Width, this.Height);
                }
            }

            using (Pen borderPen = new Pen(Color.FromArgb(90, 0, 0, 0), 12f))
            {
                g.DrawRectangle(borderPen, 0, 0, this.Width, this.Height);
            }
        }
    }
}