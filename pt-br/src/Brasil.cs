using System;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;
using System.Runtime.InteropServices;
public static partial class IRCAMBrasil {
    static readonly Color bg = Color.FromArgb(35,35,35);
    static readonly Color ink = Color.FromArgb(239,239,239);
    static readonly Color muted = Color.FromArgb(177,177,177);
    static readonly Color[] levelColor = {ink, Color.FromArgb(192,192,192),Color.FromArgb(130,212,146),Color.FromArgb(244,198,115),Color.FromArgb(255,139,133)};
    static readonly string[] tag = {"","Info","OK","Aviso","Erro"};
    public static string Translate(string s) {
        string pt;
        return s!=null && messages.TryGetValue(s, out pt) ? pt : s;
    }
    public static string LocalMessage(string raw) {
        string s=(raw??"").Trim();
        string t=Translate(s);
        if(t!=s) return t;
        foreach(var pair in messages){
            if((pair.Key.EndsWith(" ",StringComparison.Ordinal) || pair.Key.EndsWith("(",StringComparison.Ordinal) || pair.Key.EndsWith("Camera!",StringComparison.Ordinal)) && s.StartsWith(pair.Key,StringComparison.Ordinal)){
                string suffix=s.Substring(pair.Key.Length);
                if(suffix.EndsWith(" Pixels",StringComparison.Ordinal)) suffix=suffix.Substring(0,suffix.Length-7)+" px";
                if(suffix.EndsWith(" Frames",StringComparison.Ordinal)) suffix=suffix.Substring(0,suffix.Length-7);
                if(suffix.EndsWith(" Sec",StringComparison.Ordinal)) suffix=suffix.Substring(0,suffix.Length-4)+" s";
                return pair.Value+suffix;
            }
        }
        return s;
    }
    public static int Level(string raw, uint type) {
        if(raw.StartsWith("Error:",StringComparison.OrdinalIgnoreCase)||raw.Contains(" failed:")) return 4;
        if(raw=="Thermal Camera Is Connected And Ready." || raw=="Non-Uniformity Correction & Calibrating Finished." || raw=="The Camera Is Now Streaming Live Video.")return 2;
        return (int)(type>0 && type<=4?type:1);
    }
    static Button ActionButton(string title,int width){
        Button b=new Button();
        b.Text=title;
        b.AutoSize=false;
        b.Width=width;
        b.Dock=DockStyle.Right;
        b.FlatStyle=FlatStyle.Flat;
        b.ForeColor=ink;
        b.BackColor=Color.FromArgb(40,40,40);
        b.FlatAppearance.BorderSize=0;
        b.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,55,55);
        b.FlatAppearance.MouseDownBackColor=Color.FromArgb(65,65,65);
        b.Cursor=Cursors.Hand;
        return b;
    }
    public static void Configure(RichTextBox box,SplitContainer split,Button settings,Button live) {
        settings.Text="Configurações";
        live.Text="Ao vivo";
        settings.UseMnemonic=false;
        settings.Font=new Font("Segoe UI",8.5f,FontStyle.Bold);
        live.Font=settings.Font;
        box.ReadOnly=true;
        box.BackColor=bg;
        box.ForeColor=ink;
        box.BorderStyle=BorderStyle.None;
        box.Font=new Font("Segoe UI",10f,FontStyle.Regular);
        box.ScrollBars=RichTextBoxScrollBars.Vertical;
        box.WordWrap=true;
        box.ShortcutsEnabled=true;
        box.AccessibleName="Registro de atividades";
        box.DetectUrls=false;
        box.HideSelection=false;
        int line=box.Font.Height;
        int timeWidth=TextRenderer.MeasureText("00:00:00",box.Font).Width+line;
        int statusWidth=TextRenderer.MeasureText("Aviso",box.Font).Width+line;
        box.SelectionTabs=new int[]{timeWidth,timeWidth+statusWidth};
        box.SelectionIndent=line/2;
        bottom=new Panel { Name="FixedActivityLog", Dock=DockStyle.Bottom, Height=line*6+8 };
        split.Panel2Collapsed=true;
        split.IsSplitterFixed=true;
        bottom.Controls.Add(box);
        box.Dock=DockStyle.Fill;
        split.SuspendLayout();
        bottom.SuspendLayout();
        bottom.BackColor=bg;
        bottom.Padding=new Padding(line/2,0,line/2,line/3);
        Panel tools=new Panel();
        tools.Height=line*2+6;
        tools.Font=new Font("Segoe UI",9.5f,FontStyle.Regular);
        tools.Dock=DockStyle.Top;
        tools.BackColor=Color.FromArgb(40,40,40);
        tools.Padding=new Padding(line/2,0,line/3,0);
        Label head=new Label();
        head.Text="Registro de atividades";
        head.Font=new Font("Segoe UI",10f,FontStyle.Bold);
        head.ForeColor=ink;
        head.TextAlign=ContentAlignment.MiddleLeft;
        head.Dock=DockStyle.Fill;
        Button copy=ActionButton("Copiar tudo",line*7);
        Button clear=ActionButton("Limpar",line*5);
        copy.Click+=delegate {
            if(box.TextLength==0)return;
            try { Clipboard.SetText(box.Text,TextDataFormat.UnicodeText); }
            catch (ExternalException) { MessageBox.Show(box,"A área de transferência está em uso. Tente novamente.","Copiar registro",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
            catch (System.Threading.ThreadStateException) { MessageBox.Show(box,"Selecione o texto e pressione Ctrl+C.","Copiar registro"); }
        };
        clear.Click+=delegate {box.Clear();};
        tools.Controls.Add(head);
        tools.Controls.Add(copy);
        tools.Controls.Add(clear);
        bottom.Controls.Add(tools);
        tools.SendToBack();
        bottom.ResumeLayout(true);
        split.ResumeLayout(true);
    }
    static void Part(RichTextBox box,Color color,string text){
        box.SelectionColor=color;
        box.SelectedText=text;
    }
    public static void Write(RichTextBox box,string raw,uint type){
        if(box==null || box.IsDisposed || box.Disposing || String.IsNullOrWhiteSpace(raw))return;
        if(box.InvokeRequired) {
            if(box.IsHandleCreated)try {box.BeginInvoke(new Action<RichTextBox,string,uint>(Write),box,raw,type);} catch(InvalidOperationException){}
            return;
        }
        int level=Level(raw,type);
        string msg=LocalMessage(raw);
        int a=box.SelectionStart,len=box.SelectionLength;
        if(box.TextLength>0 && box.GetLineFromCharIndex(box.TextLength)>=500){
            int cut=box.GetFirstCharIndexFromLine(50);
            if(cut>0){
                box.Select(0,cut);
                box.SelectedText="";
                len=Math.Max(0,Math.Min(len,a+len-cut));
                a=Math.Max(0,a-cut);
            }
        }
        box.Select(box.TextLength,0);
        if(box.TextLength>0)box.SelectedText="\n";
        int line=box.Font.Height;
        if(box.TextLength==0) {
            int timeWidth=TextRenderer.MeasureText("00:00:00",box.Font).Width+line;
            box.SelectionTabs=new int[]{timeWidth,timeWidth+TextRenderer.MeasureText("Aviso",box.Font).Width+line};
        }
        if(box.SelectionIndent!=line/2)box.SelectionIndent=line/2;
        Part(box,muted,DateTime.Now.ToString("HH:mm:ss",CultureInfo.InvariantCulture)+"\t");
        Part(box,levelColor[level],tag[level]+"\t");
        Part(box,level==4?levelColor[level]:ink,msg);
        if(len>0)box.Select(a,len);
        else {box.Select(box.TextLength,0);box.ScrollToCaret();}
        box.Update();
        PaintPending();
    }
}
