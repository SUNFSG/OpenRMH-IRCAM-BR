using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
public static partial class IRCAMBrasil {
    static Panel bottom;
    static readonly string[] parameters={"TempCorr","AmbientTemp","ReflectedTemp","Humidity","Emissivity","Distance"};
    static readonly string[] parameterText={"Correção (°C)","Ambiente (°C)","Refletida (°C)","Umidade (%)","Emissividade","Distância (m)"};
    static readonly string[] commands={"SetCameraConfigButton","ReadCameraConfigButton","RecoverDefaultCameraSettingsButton"};
    static readonly string[] commandText={"Aplicar","Ler da câmera","Restaurar"};
    static readonly string[] optionButtons={"UseWinSnippingToolButton","UseWin11ScreenRecordToolButton","SaveRawAnalysisRecordingButton"};
    static readonly string[] optionText={"Ferramenta de Captura","Gravador do Windows 11","Salvar também vídeo RAW"};
    static readonly string[] sections={"ConnectTCAMMenuButton","CameraConfigMenuButton","VideoRecordingMenuButton"};
    static readonly string[] titles={"Conexão","Parâmetros da câmera","Captura e gravação"};
    static readonly Color card=Color.FromArgb(40,40,40);
    static readonly Color dark=Color.FromArgb(31,31,31);
    static readonly Color field=Color.FromArgb(52,52,52);
    static Image Small(Image original,int size){
        if(original==null)return null;
        var img=new Bitmap(size,size);
        using(var g=Graphics.FromImage(img)){
            g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            g.DrawImage(original,0,0,size,size);
        }
        return img;
    }
    // Shared by the view and the layout tests. The first row spans both columns.
    internal static Dictionary<string,Rectangle> BoundsFor(int width,int height){
        var b=new Dictionary<string,Rectangle>();
        int u=Math.Max(10,Math.Min(26,Math.Min(width/64,height/26)));
        int gap=u/2,margin=u,mid=width/2,top=Math.Min(height/4,u*6+gap);
        int low=top+u,baseY=height-gap;
        int left=margin+gap,right=mid+margin;
        int span=mid-3*u;
        int head=2*u+gap;
        b["connection"]=new Rectangle(gap,gap,width-u,top-gap);
        b["camera"]=new Rectangle(gap,low,mid-u,baseY-low);
        b["capture"]=new Rectangle(mid+gap,low,width-mid-u,baseY-low);
        b["title0"]=new Rectangle(left,gap,width-3*u,head);
        b["title1"]=new Rectangle(left,low,span,head);
        b["title2"]=new Rectangle(right+gap,low,span,head);
        int rowY=gap+head,rh=top-rowY-gap;
        int combo=width*32/100,bw=width*17/100;
        b["CameraSourceDropList"]=new Rectangle(left,rowY,combo,rh);
        b["ConnectButton"]=new Rectangle(left+combo+u,rowY,bw,rh);
        b["DisconnectButton"]=new Rectangle(left+combo+u+bw+gap,rowY,bw,rh);
        int hint=left+combo+2*u+2*bw+gap;
        b["hint"]=new Rectangle(hint,rowY,width-left-hint,rh);
        int y0=low+head+gap,y1=baseY-u,space=y1-y0;
        int bh=Math.Min(4*u,space/5),rows=space-bh-gap;
        for(int i=0;i<6;i++){
            int y=y0+i*rows/6,h=y0+(i+1)*rows/6-y;
            b[parameters[i]+"Label"]=new Rectangle(left,y,span*59/100,h);
            b[parameters[i]+"UpDown"]=new Rectangle(left+span*60/100,y,span*40/100,h);
        }
        for(int i=0;i<3;i++){
            int w=(span-2*gap)/3;
            b[commands[i]]=new Rectangle(left+i*(w+gap),y1-bh,w,bh);
        }
        right+=gap;
        int rowW=(span-gap)/2;
        int unit8=space/8;
        b["DefaultRecordingSavePathString"]=new Rectangle(right,y0,span,unit8);
        b["ChangeRecordingDefaultPathButton"]=new Rectangle(right,y0+unit8,span,unit8+gap);
        b[optionButtons[2]]=new Rectangle(right,y0+3*unit8,span,unit8+gap);
        b["fps"]=new Rectangle(right,y0+4*unit8+gap,span*60/100,unit8);
        b["RecordingFrameRateNumericUpDown"]=new Rectangle(right+span*62/100,y0+4*unit8+gap,span*38/100,unit8);
        b["source"]=new Rectangle(right,y0+5*unit8+gap,span,unit8);
        for(int i=0;i<2;i++)b[optionButtons[i]]=new Rectangle(right+(rowW+gap)*i,y0+6*unit8+gap,rowW,2*unit8-gap);
        return b;
    }
    sealed class SettingsPage:Panel {
        readonly Dictionary<string,Control> controls=new Dictionary<string,Control>();
        readonly Dictionary<string,string> centeredText=new Dictionary<string,string>();
        readonly Dictionary<string,Image> images=new Dictionary<string,Image>();
        readonly Panel old;
        int lastSize;
        Font labelFont,actionFont,titleFont;
        readonly ToolTip tips=new ToolTip();
        public SettingsPage(Panel original){
            old=original;Name="CompactSettings";DoubleBuffered=true;
            Dock=DockStyle.Fill;AutoScroll=false;BackColor=dark;
            SuspendLayout();
            for(int i=0;i<3;i++){
                var lb=Caption("title"+i,titles[i]);
                lb.ForeColor=Color.White;
                lb.ImageAlign=ContentAlignment.MiddleLeft;
                images[lb.Name]=((Button)FindOriginal(sections[i])).Image;
            }
            Take("CameraSourceDropList");
            ButtonFor("ConnectButton",null);ButtonFor("DisconnectButton",null);
            Caption("hint","A última câmera selecionada será conectada ao abrir o aplicativo.").ForeColor=Color.Silver;
            for(int i=0;i<6;i++){
                var lbl=(Label)Take(parameters[i]+"Label");
                lbl.Text=parameterText[i];lbl.TextAlign=ContentAlignment.MiddleLeft;
                Take(parameters[i]+"UpDown");
            }
            for(int i=0;i<3;i++)ButtonFor(commands[i],commandText[i]);
            var folder=(Label)Take("DefaultRecordingSavePathString");
            folder.ForeColor=Color.FromArgb(146,216,225);
            folder.TextAlign=ContentAlignment.MiddleLeft;folder.AutoEllipsis=true;folder.UseMnemonic=false;
            tips.SetToolTip(folder,folder.Text);
            folder.TextChanged+=delegate {tips.SetToolTip(folder,folder.Text);};
            ButtonFor("ChangeRecordingDefaultPathButton","Escolher pasta de gravação");
            ButtonFor(optionButtons[2],optionText[2]);
            Caption("fps","Quadros por segundo");
            Take("RecordingFrameRateNumericUpDown");
            Caption("source","Captura de tela  •  atalho V").ForeColor=Color.Silver;
            for(int i=0;i<2;i++)ButtonFor(optionButtons[i],optionText[i]);
            ResumeLayout(false);
            Resize+=delegate {Arrange();};
            Arrange();
        }
        Control FindOriginal(string key){return old.Controls.Find(key,true)[0];}
        Control AddItem(Control c){
            c.Dock=DockStyle.None;c.Anchor=AnchorStyles.Left|AnchorStyles.Top;
            c.TabIndex=controls.Count;c.Visible=true;
            if(c is Label || c is Button)c.AutoSize=false;
            c.Margin=Padding.Empty;c.Padding=Padding.Empty;
            c.BackColor=c is Label?card:field;
            controls.Add(c.Name,c);Controls.Add(c);
            return c;
        }
        Label Caption(string key,string text){
            return (Label)AddItem(new Label {Name=key,Text=text,ForeColor=ink,TextAlign=ContentAlignment.MiddleLeft});
        }
        Control Take(string name){return AddItem(FindOriginal(name));}
        void ButtonFor(string key,string text){
            var b=(Button)Take(key);
            if(text!=null)b.Text=text;
            b.Cursor=Cursors.Hand;b.ForeColor=ink;
            b.FlatAppearance.MouseOverBackColor=Color.FromArgb(65,65,65);
            b.FlatAppearance.MouseDownBackColor=Color.FromArgb(75,75,75);
            if(b.FlatAppearance.BorderColor.ToArgb()!=Color.Lime.ToArgb())b.FlatAppearance.BorderColor=field;
            images[key]=b.Image;
            b.TextImageRelation=TextImageRelation.ImageBeforeText;
            b.TextAlign=ContentAlignment.MiddleCenter;b.ImageAlign=ContentAlignment.MiddleCenter;
            b.UseMnemonic=false;
            if(key=="ChangeRecordingDefaultPathButton" || key=="SaveRawAnalysisRecordingButton"){
                centeredText[key]=b.Text;
                b.AccessibleName=b.Text;
                tips.SetToolTip(b,b.Text);
                b.Text="";
                b.TextImageRelation=TextImageRelation.Overlay;
            }
        }
        static Image CenteredLabel(Image icon,string text,Font font,int size,int maxWidth){
            using(var measure=new Bitmap(1,1))
            using(var g=Graphics.FromImage(measure)){
                int gap=Math.Max(4,size/5);
                SizeF label=g.MeasureString(text,font);
                int width=size+gap+(int)Math.Ceiling(label.Width)+4;
                int height=Math.Max(size,(int)Math.Ceiling(label.Height))+2;
                var bitmap=new Bitmap(Math.Max(1,width),Math.Max(1,height));
                using(var draw=Graphics.FromImage(bitmap)){
                    draw.InterpolationMode=InterpolationMode.HighQualityBicubic;
                    draw.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    if(icon!=null)draw.DrawImage(icon,0,(height-size)/2,size,size);
                    using(var brush=new SolidBrush(ink))
                        draw.DrawString(text,font,brush,size+gap,(height-label.Height)/2);
                }
                if(width<=maxWidth)return bitmap;
                int scaledHeight=Math.Max(1,(int)(height*(double)maxWidth/width));
                var scaled=new Bitmap(maxWidth,scaledHeight);
                using(var draw=Graphics.FromImage(scaled)){
                    draw.InterpolationMode=InterpolationMode.HighQualityBicubic;
                    draw.DrawImage(bitmap,0,0,maxWidth,scaledHeight);
                }
                bitmap.Dispose();return scaled;
            }
        }
        void Arrange(){
            int w=ClientSize.Width,h=ClientSize.Height;
            if(w<320||h<200)return;
            var bounds=BoundsFor(w,h);
            int u=Math.Max(10,Math.Min(26,Math.Min(w/64,h/26)));
            bool update=lastSize!=u;
            Font oldLabel=labelFont,oldAction=actionFont,oldTitle=titleFont;
            if(update){
                lastSize=u;
                labelFont=new Font("Segoe UI",Math.Max(11,u*.77f),FontStyle.Regular,GraphicsUnit.Pixel);
                actionFont=new Font("Segoe UI",Math.Max(11,u*.71f),FontStyle.Bold,GraphicsUnit.Pixel);
                titleFont=new Font("Segoe UI",Math.Max(13,u*.92f),FontStyle.Bold,GraphicsUnit.Pixel);
            }
            SuspendLayout();
            foreach(var pair in controls){
                var key=pair.Key;Control c=pair.Value;Rectangle rect=bounds[key];
                if(update){
                    bool title=key.StartsWith("title",StringComparison.Ordinal);
                    c.Font=title?titleFont:c is Button?actionFont:labelFont;
                    if(title){
                        var l=(Label)c;
                        Image previous=l.Image;
                        l.Image=Small(images[key],u*5/4);
                        l.Text="       "+titles[key[5]-'0'];
                        if(previous!=null)previous.Dispose();
                    }
                    if(c is Button){
                        var b=(Button)c;
                        Image previous=b.Image;
                        bool compact=key.StartsWith("UseWin",StringComparison.Ordinal) || (rect.Width<9*u);
                        int iconSize=Math.Max(1,Math.Min(u*5/4,rect.Height-6));
                        b.Image=centeredText.ContainsKey(key)
                            ?CenteredLabel(images[key],centeredText[key],b.Font,iconSize,Math.Max(1,rect.Width-12))
                            :compact?null:Small(images[key],iconSize);
                        if(previous!=null && previous!=images[key])previous.Dispose();
                    }
                }
                if(c is ComboBox || c is NumericUpDown){
                    int size=c.PreferredSize.Height;
                    rect.Y+=(rect.Height-size)/2;rect.Height=size;
                }
                c.Bounds=rect;
            }
            ResumeLayout(true);
            if(update && oldTitle!=null){oldTitle.Dispose();oldAction.Dispose();oldLabel.Dispose();}
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e){
            base.OnPaint(e);
            if(Width<320||Height<200)return;
            var b=BoundsFor(Width,Height);
            using(var brush=new SolidBrush(card))foreach(string k in new[]{"connection","camera","capture"})e.Graphics.FillRectangle(brush,b[k]);
        }
        protected override void Dispose(bool disposing){
            if(disposing){tips.Dispose();if(titleFont!=null){titleFont.Dispose();labelFont.Dispose();actionFont.Dispose();}}
            base.Dispose(disposing);
        }
    }
    public static void Compact(Form form){
        Panel original=(Panel)form.Controls["MainThermalCameraPanel"];
        form.SuspendLayout();
        form.AutoScaleMode=AutoScaleMode.None;form.AutoScroll=false;form.AutoScrollMinSize=Size.Empty;
        original.Visible=false;original.AutoScroll=false;
        form.Controls.Add(bottom);
        bottom.SendToBack();
        var page=new SettingsPage(original);
        form.Controls.Add(page);
        page.BringToFront();
        form.ResumeLayout(true);
    }
}
