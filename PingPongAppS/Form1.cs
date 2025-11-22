using System;
using System.Drawing;
using System.Drawing.Drawing2D; // Necesario para la línea punteada
using System.Windows.Forms;
using UITimer = System.Windows.Forms.Timer;

namespace PingPongApp
{
    public class Form1 : Form
    {
        private Panel p1, p2;
        private PictureBox ball;
        private UITimer t;
        private int vx = 6, vy = 6; // Un poquito más rápido
        private bool p1Up, p1Down, p2Up, p2Down;

        // Variables para el marcador
        private int score1 = 0;
        private int score2 = 0;
        private Label lblScore1, lblScore2;

        public Form1()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            // 1. Configuración de la Ventana (Estilo Retro)
            Text = "Pong Clásico";
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Black; // Fondo Negro Clásico
            DoubleBuffered = true;   // IMPORTANTE: Evita que la pantalla parpadee al moverse

            // 2. Marcadores (Score)
            Font retroFont = new Font("Courier New", 50, FontStyle.Bold);

            lblScore1 = new Label
            {
                Text = "0",
                ForeColor = Color.Gray, // Gris para no distraer
                BackColor = Color.Transparent,
                Font = retroFont,
                AutoSize = true,
                Location = new Point(350, 20)
            };

            lblScore2 = new Label
            {
                Text = "0",
                ForeColor = Color.Gray,
                BackColor = Color.Transparent,
                Font = retroFont,
                AutoSize = true,
                Location = new Point(500, 20)
            };

            // 3. Paletas y Bola (Color Blanco)
            p1 = new Panel { Size = new Size(15, 100), Location = new Point(20, 220), BackColor = Color.White };
            p2 = new Panel { Size = new Size(15, 100), Location = new Point(850, 220), BackColor = Color.White };

            // Bola cuadrada (clásica)
            ball = new PictureBox { Size = new Size(15, 15), BackColor = Color.White, Location = new Point(440, 280) };

            Controls.AddRange(new Control[] { p1, p2, ball, lblScore1, lblScore2 });

            // 4. Temporizador
            t = new UITimer { Interval = 16 }; // ~60 FPS
            t.Tick += T_Tick;
            t.Start();

            // 5. Eventos
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            KeyPreview = true;

            // Evento para dibujar la línea del centro
            this.Paint += Form1_Paint;
        }

        // Dibujar la línea punteada central
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Pen pen = new Pen(Color.FromArgb(50, 50, 50), 4); // Gris oscuro
            pen.DashStyle = DashStyle.Dash; // Línea punteada
            e.Graphics.DrawLine(pen, ClientSize.Width / 2, 0, ClientSize.Width / 2, ClientSize.Height);
        }

        private void Form1_KeyDown(object s, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) p1Up = true;
            if (e.KeyCode == Keys.S) p1Down = true;
            if (e.KeyCode == Keys.Up) p2Up = true;
            if (e.KeyCode == Keys.Down) p2Down = true;
        }

        private void Form1_KeyUp(object s, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) p1Up = false;
            if (e.KeyCode == Keys.S) p1Down = false;
            if (e.KeyCode == Keys.Up) p2Up = false;
            if (e.KeyCode == Keys.Down) p2Down = false;
        }

        private void T_Tick(object s, EventArgs e)
        {
            // Movimiento de Paletas
            if (p1Up) p1.Top -= 8;
            if (p1Down) p1.Top += 8;
            if (p2Up) p2.Top -= 8;
            if (p2Down) p2.Top += 8;

            // Límites de las paletas
            p1.Top = Math.Clamp(p1.Top, 0, ClientSize.Height - p1.Height);
            p2.Top = Math.Clamp(p2.Top, 0, ClientSize.Height - p2.Height);

            // Movimiento de la Bola
            ball.Left += vx;
            ball.Top += vy;

            // Rebote arriba/abajo
            if (ball.Top <= 0 || ball.Bottom >= ClientSize.Height) vy = -vy;

            // Rebote con paletas
            if (ball.Bounds.IntersectsWith(p1.Bounds) || ball.Bounds.IntersectsWith(p2.Bounds))
            {
                vx = -vx;
                // Pequeño truco: aumentar velocidad ligeramente tras cada golpe para hacerlo divertido
                if (vx > 0) vx++; else vx--;
            }

            // --- Sistema de Puntuación ---

            // Punto para Jugador 2 (Bola salió por la izquierda)
            if (ball.Left < 0)
            {
                score2++;
                lblScore2.Text = score2.ToString();
                ResetBall();
            }
            // Punto para Jugador 1 (Bola salió por la derecha)
            else if (ball.Right > ClientSize.Width)
            {
                score1++;
                lblScore1.Text = score1.ToString();
                ResetBall();
            }
        }

        private void ResetBall()
        {
            ball.Location = new Point(ClientSize.Width / 2 - ball.Width / 2, ClientSize.Height / 2 - ball.Height / 2);
            vx = (vx > 0) ? -6 : 6; // Resetear velocidad y cambiar dirección
            vy = 6;
        }
    }
}
