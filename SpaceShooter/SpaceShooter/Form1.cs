using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace SpaceShooter
{
    public partial class Form1 : Form
    {
        WindowsMediaPlayer gameMedia;
        WindowsMediaPlayer shootMedia;
        WindowsMediaPlayer explosion;

        PictureBox[] stars;
        int backgroundspeed;
        int playerSpeed;

        PictureBox[] munitions;
        int MunitionSpeed;

        PictureBox[] enemies;
        int enemiSpeed;


        Random rnd;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            backgroundspeed = 4;
            playerSpeed = 4;
            enemiSpeed = 4;
            MunitionSpeed = 6;

            munitions = new PictureBox[2];

            //Load Images
            Image munition = Image.FromFile(@"C:\Users\gramani.huvashen\OneDrive - Hirt & Carter SA (Pty) Ltd\Desktop\Coding\SpaceShooter\laser_red-removebg-preview.png");

            Image enemy1 = Image.FromFile(@"C:\Users\gramani.huvashen\OneDrive - Hirt & Carter SA (Pty) Ltd\Desktop\Coding\SpaceShooter\enemyShip1.png");
            Image enemy2 = Image.FromFile(@"C:\Users\gramani.huvashen\OneDrive - Hirt & Carter SA (Pty) Ltd\Desktop\Coding\SpaceShooter\enemyShip2.png");
            Image enemy3 = Image.FromFile(@"C:\Users\gramani.huvashen\OneDrive - Hirt & Carter SA (Pty) Ltd\Desktop\Coding\SpaceShooter\enemyShip3.png");
            Image boss1 = Image.FromFile(@"C:\Users\gramani.huvashen\OneDrive - Hirt & Carter SA (Pty) Ltd\Desktop\Coding\SpaceShooter\boss1New.png");
            Image boss2 = Image.FromFile(@"C:\Users\gramani.huvashen\OneDrive - Hirt & Carter SA (Pty) Ltd\Desktop\Coding\SpaceShooter\boss2New.png");

            enemies = new PictureBox[10];

            //initialise EnemiesPictureBoxes
            for (int i = 0; i < enemies.Length; i++)
            {
                enemies[i] = new PictureBox();
                enemies[i].Size = new Size(60, 60);
                enemies[i].SizeMode = PictureBoxSizeMode.Zoom;
                enemies[i].BorderStyle = BorderStyle.None;
                enemies[i].Visible = false;
                this.Controls.Add(enemies[i]);
                enemies[i].Location = new Point((i + 1) * 50, -50);
            }

            enemies[0].Image = boss1;
            enemies[1].Image = enemy2;
            enemies[2].Image = enemy3;
            enemies[3].Image = enemy3;
            enemies[4].Image = enemy1;
            enemies[5].Image = enemy3;
            enemies[6].Image = enemy2;
            enemies[7].Image = enemy3;
            enemies[8].Image = enemy2;
            enemies[9].Image = boss2;



            for (int i = 0; i < munitions.Length; i++)
            {
                munitions[i] = new PictureBox();
                munitions[i].Size = new Size(20, 20);
                munitions[i].Image = munition;
                munitions[i].SizeMode = PictureBoxSizeMode.Zoom;
                munitions[i].BorderStyle = BorderStyle.None;
                this.Controls.Add(munitions[i]);
            }

            //Create WMP
            gameMedia = new WindowsMediaPlayer();
            shootMedia = new WindowsMediaPlayer();
            explosion = new WindowsMediaPlayer();


            //Load all songs
            gameMedia.URL = "C:\\Users\\gramani.huvashen\\OneDrive - Hirt & Carter SA (Pty) Ltd\\Desktop\\Coding\\SpaceShooter\\Game Audio Retro.mp3";
            shootMedia.URL = "C:\\Users\\gramani.huvashen\\OneDrive - Hirt & Carter SA (Pty) Ltd\\Desktop\\Coding\\SpaceShooter\\Laser Sounds.wav";
            explosion.URL = "C:\\Users\\gramani.huvashen\\OneDrive - Hirt & Carter SA (Pty) Ltd\\Desktop\\Coding\\SpaceShooter\\explosion.wav";

            //Setup Songs settings
            gameMedia.settings.setMode("loop", true);
            gameMedia.settings.volume = 10;
            shootMedia.settings.volume = 30;
            explosion.settings.volume = 35;

            stars = new PictureBox[15];
            rnd = new Random();

            for (int i = 0; i < stars.Length; i++)
            {
                stars[i] = new PictureBox();
                stars[i].BorderStyle = BorderStyle.None;
                stars[i].Location = new Point(rnd.Next(20, 580), rnd.Next(-10, 400));
                if (i % 2 == 1)
                {
                    stars[i].Size = new Size(2, 2);
                    stars[i].BackColor = Color.Wheat;
                }
                else
                {
                    stars[i].Size = new Size(3, 3);
                    stars[i].BackColor = Color.DarkGray;
                }
                this.Controls.Add(stars[i]);
            }

            gameMedia.controls.play();
        }

        private void MoveBGTimer_Tick_1(object sender, EventArgs e)
        {
            for (int i = 0; i < stars.Length / 2; i++)
            {
                stars[i].Top += backgroundspeed;

                if (stars[i].Top >= this.Height)
                {
                    stars[i].Top = -stars[i].Height;
                }
            }

            for (int i = stars.Length / 2; i < stars.Length; i++)
            {
                stars[i].Top += backgroundspeed - 2;

                if (stars[i].Top >= this.Height)
                {
                    stars[i].Top = stars[i].Height;
                }
            }

        }

        private void LeftMoveTimer_Tick(object sender, EventArgs e)
        {
            if (Player1.Left > 10)
            {
                Player1.Left -= playerSpeed;
            }
        }

        private void RightMoveTimer_Tick(object sender, EventArgs e)
        {
            if (Player1.Right < 580)
            {
                Player1.Left += playerSpeed;
            }
        }

        private void DownMoveTimer_Tick(object sender, EventArgs e)
        {
            if (Player1.Top < 400)
            {
                Player1.Top += playerSpeed;
            }
        }

        private void UpMoveTimer_Tick(object sender, EventArgs e)
        {
            if (Player1.Top > 10)
            {
                Player1.Top -= playerSpeed;
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right)
            {
                RightMoveTimer.Start();
            }
            if (e.KeyCode == Keys.Left)
            {
                LeftMoveTimer.Start();
            }
            if (e.KeyCode == Keys.Down)
            {
                DownMoveTimer.Start();
            }
            if (e.KeyCode == Keys.Up)
            {
                UpMoveTimer.Start();
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            RightMoveTimer.Stop();
            LeftMoveTimer.Stop();
            DownMoveTimer.Stop();
            UpMoveTimer.Stop();
        }

        private void MoveMunitionTimer_Tick(object sender, EventArgs e)
        {
            shootMedia.controls.play();
            for (int i = 0; i < munitions.Length; i++)
            {
                if (munitions[i].Top > 0)
                {
                    munitions[i].Visible = true;
                    munitions[i].Top -= MunitionSpeed;

                    Collision();
                }
                else
                {
                    munitions[i].Visible = false;
                    munitions[i].Location = new Point(Player1.Location.X + 20, Player1.Location.Y - i * 30);
                }
            }
        }

        private void MoveEnemiesTimer_Tick(object sender, EventArgs e)
        {
            MoveEnemies(enemies, enemiSpeed);
        }

        private void MoveEnemies(PictureBox[] array, int speed)
        {
            for (int i = 0; i < array.Length; i++)
            {
                {
                    array[i].Visible = true;
                    array[i].Top += speed;

                    if (array[i].Top > this.Height)
                    {
                        array[i].Location = new Point((i + 1) * 50, -200);
                    }
                }
            }
        }

        //collison sounds and controls
        private void Collision()
        {
            for (int i = 0; i < enemies.Length; i++)
            {
                if (munitions[0].Bounds.IntersectsWith(enemies[i].Bounds)
                    || munitions[1].Bounds.IntersectsWith(enemies[i].Bounds) || munitions[2].Bounds.IntersectsWith(enemies[i].Bounds))
                {
                    explosion.controls.play();
                    enemies[i].Location = new Point((i + 1) * 50, -100);
                }

                if (Player1.Bounds.IntersectsWith(enemies[i].Bounds))
                {
                    explosion.settings.volume = 30;
                    explosion.controls.play();
                    Player1.Visible = false;
                }
            }
        }
    
    }
}
        
