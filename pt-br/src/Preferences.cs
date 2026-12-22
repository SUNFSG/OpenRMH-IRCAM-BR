using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using System.Windows.Forms;
public static partial class IRCAMBrasil {
    static Dictionary<string,int> saved;
    static string settingsDir;
    static void LoadButtons(){
        if(saved!=null)return;
        saved=new Dictionary<string,int>();
        try {
            string folder=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if(String.IsNullOrEmpty(folder))return;
            settingsDir=Path.Combine(folder,"IRCAM Thermal Viewer");
            LoadFile(settingsDir);
        }catch(Exception){saved.Clear();}
    }
    internal static void LoadFile(string folder){
        var file=Path.Combine(folder,"preferencias.txt");
        if(!File.Exists(file)||new FileInfo(file).Length>8192)return;
        foreach(string line in File.ReadAllLines(file)){
            string[] kv=line.Split('=');
            int v;
            if(kv.Length==2 && Int32.TryParse(kv[1],NumberStyles.None,CultureInfo.InvariantCulture,out v)
              && v>=0 && v<=(kv[0]=="palette"?51:1))saved[kv[0]]=v;
        }
    }
    public static int ReadPref(string key,int fallback){
        LoadButtons();
        int v;
        return saved.TryGetValue(key,out v)?v:fallback;
    }
    public static void WritePref(string name,int value){
        if(value<0||value>(name=="palette"?51:1)||ReadPref(name,-1)==value)return;
        saved[name]=value;
        if(String.IsNullOrEmpty(settingsDir))return;
        try{
            var lines=new List<string>();
            foreach(var kv in saved)lines.Add(kv.Key+"="+kv.Value.ToString(CultureInfo.InvariantCulture));
            Store(settingsDir,"preferencias.txt",String.Join("\r\n",lines.ToArray())+"\r\n");
        } catch(Exception){if(logBox!=null)Write(logBox,"Não foi possível salvar as opções de visualização.",3);}
    }
    public static void CaptureChoice(object sender){
        var b=sender as Button;
        if(b!=null)WritePref("capture",b.Name=="UseWin11ScreenRecordToolButton"?1:0);
    }
    public static void RemoveScale(Panel bar,ToolStripMenuItem toggle){
        bar.Visible=false;
        toggle.Available=false;
        toggle.Enabled=false;
    }
}
