namespace Bai6
{
    partial class Client
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btn_send = new Button();
            btn_connect = new Button();
            tb_name = new TextBox();
            tb_mess = new TextBox();
            listViewChat = new ListView();
            label1 = new Label();
            SuspendLayout();
            // 
            // btn_send
            // 
            btn_send.Location = new Point(541, 306);
            btn_send.Name = "btn_send";
            btn_send.Size = new Size(112, 34);
            btn_send.TabIndex = 10;
            btn_send.Text = "Send";
            btn_send.UseVisualStyleBackColor = true;
            btn_send.Click += btn_send_Click;
            // 
            // btn_connect
            // 
            btn_connect.Location = new Point(541, 125);
            btn_connect.Name = "btn_connect";
            btn_connect.Size = new Size(112, 34);
            btn_connect.TabIndex = 9;
            btn_connect.Text = "Connect";
            btn_connect.UseVisualStyleBackColor = true;
            btn_connect.Click += btn_connect_Click;
            // 
            // tb_name
            // 
            tb_name.Location = new Point(541, 62);
            tb_name.Name = "tb_name";
            tb_name.Size = new Size(159, 31);
            tb_name.TabIndex = 8;
            // 
            // tb_mess
            // 
            tb_mess.Location = new Point(12, 309);
            tb_mess.Name = "tb_mess";
            tb_mess.Size = new Size(497, 31);
            tb_mess.TabIndex = 7;
            // 
            // listViewChat
            // 
            listViewChat.Location = new Point(12, 12);
            listViewChat.Name = "listViewChat";
            listViewChat.Size = new Size(497, 267);
            listViewChat.TabIndex = 6;
            listViewChat.UseCompatibleStateImageBehavior = false;
            listViewChat.View = View.List;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(541, 12);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 11;
            label1.Text = "Name";
            // 
            // Client
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(btn_send);
            Controls.Add(btn_connect);
            Controls.Add(tb_name);
            Controls.Add(tb_mess);
            Controls.Add(listViewChat);
            Name = "Client";
            Text = "Client";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_send;
        private Button btn_connect;
        private TextBox tb_name;
        private TextBox tb_mess;
        private ListView listViewChat;
        private Label label1;
    }
}