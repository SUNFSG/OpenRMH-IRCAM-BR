using System;
using System.IO;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Drawing;

public static partial class IRCAMBrasil {
    // Match the DirectShow list used by the camera library. Read descriptors only.
    [ComImport, Guid("29840822-5B84-11D0-BD3B-00A0C911CE86"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface ICreateDevEnum {
        [PreserveSig] int CreateClassEnumerator(ref Guid category, out IEnumMoniker entries, int flags);
    }
    [ComImport, Guid("55272A00-42CB-11CE-8135-00AA004BB851"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IPropertyBag {
        [PreserveSig] int Read([MarshalAs(UnmanagedType.LPWStr)]string key,[In,Out,MarshalAs(UnmanagedType.Struct)]ref object value,IntPtr errorLog);
        [PreserveSig] int Write([MarshalAs(UnmanagedType.LPWStr)]string key,[MarshalAs(UnmanagedType.Struct)]ref object value);
    }
    internal sealed class Device {
        internal string Name,Hardware;
        internal Device(string name,string path) {
            Name=name;
            Hardware=Regex.Match(path??"","VID_[0-9A-F]{4}&PID_[0-9A-F]{4}",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant).Value.ToUpperInvariant();
        }
        internal bool Generic {get{return Name=="Camera"||Name=="USB Camera";}}
    }
    static void Release(object o) {if(o!=null && Marshal.IsComObject(o))Marshal.ReleaseComObject(o);}
    static List<Device> ReadDevices(){
        var list=new List<Device>();
        object factory=null;
        IEnumMoniker entries=null;
        try {
            factory=Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("62BE5D10-60EB-11D0-BD3B-00A0C911CE86")));
            Guid video=new Guid("860BB310-5D01-11D0-BD3B-00A0C911CE86");
            int hr=((ICreateDevEnum)factory).CreateClassEnumerator(ref video,out entries,0);
            if(hr<0)Marshal.ThrowExceptionForHR(hr);
            if(hr!=0 || entries==null)return list;
            IMoniker[] next=new IMoniker[1];
            while(entries.Next(1,next,IntPtr.Zero)==0){
                object bag=null;
                try {
                    Guid iid=typeof(IPropertyBag).GUID;
                    next[0].BindToStorage(null,null,ref iid,out bag);
                    object name=null,path=null;
                    var props=(IPropertyBag)bag;
                    props.Read("FriendlyName",ref name,IntPtr.Zero);
                    props.Read("DevicePath",ref path,IntPtr.Zero);
                    list.Add(new Device(name as string,path as string));
                } finally {Release(bag);Release(next[0]);}
            }
        } finally {Release(entries);Release(factory);}
        return list;
    }

    static int current=-1, wantedIndex=-1, openedIndex=-1;
    static bool started,automatic,reported;
    static RichTextBox logBox;
    static string directory;
    internal static int ModelId(string text){
        for(int i=2;i<models.Length;i++)if(Translate(models[i])==text)return i;
        return -1;
    }
    internal static int Legacy(string[] lines){
        int id;
        if(lines.Length!=81 || lines[0].Trim()!="- IRCAM Thermal Viewer: Application Configuration Data -" ||
           lines[80].Trim()!="- End Of Session Configuration -" ||
           !Int32.TryParse(lines[1],NumberStyles.None,CultureInfo.InvariantCulture,out id))return -1;
        return id>=2 && id<models.Length?id:-1;
    }
    internal static int Restore(string dir,string legacy){
        string file=Path.Combine(dir,"camera.txt");
        if(File.Exists(file)){
            string name=File.ReadAllText(file).Trim();
            int id=Array.IndexOf(models,name);
            return id>=2?id:-1;
        }
        if(!File.Exists(legacy)||new FileInfo(legacy).Length>131072)return -1;
        return Legacy(File.ReadAllLines(legacy));
    }
    internal static void Store(string dir,string file,string value){
        Directory.CreateDirectory(dir);
        string dst=Path.Combine(dir,file);
        if(File.Exists(dst)&&File.ReadAllText(dst)==value)return;
        string tmp=dst+"."+Guid.NewGuid().ToString("N")+".tmp";
        try {
            File.WriteAllText(tmp,value);
            if(File.Exists(dst)) File.Replace(tmp,dst,null); else File.Move(tmp,dst);
        } finally {if(File.Exists(tmp))File.Delete(tmp);}
    }
    static void Save(string file,string value){
        try {if(!String.IsNullOrEmpty(directory))Store(directory,file,value);}
        catch(Exception) {
            if(!reported)Write(logBox,"Não foi possível salvar a preferência da câmera neste perfil do Windows.",3);
            reported=true;
        }
    }
    static void Remember(ComboBox box){
        current=box.SelectedIndex>=2?ModelId(box.SelectedItem as string):-1;
        if(current>=2)Save("camera.txt",models[current]);
    }
    internal static int Find(int model,List<Device> devices,string trusted){
        if(model<2||model>=models.Length)return -1;
        int known=-1;
        for(int i=0;i<devices.Count;i++){
            Device device=devices[i];
            if(Array.IndexOf(aliases[model],device.Name)<0)continue;
            if(!device.Generic)return i;
            if(known<0 && device.Hardware.Length>0 && device.Hardware==trusted)known=i;
        }
        return known;
    }
    static string HardwareFile(int model){return "usb-"+model.ToString(CultureInfo.InvariantCulture)+".txt";}
    static string Known(int model){
        if(String.IsNullOrEmpty(directory))return "";
        string file=Path.Combine(directory,HardwareFile(model));
        return File.Exists(file)?File.ReadAllText(file).Trim():"";
    }
    public static bool Prepare(ComboBox box,RichTextBox output){
        if(started||box==null||box.IsDisposed)return false;
        started=true;
        logBox=output;
        int id=-1;
        try {
            string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if(!String.IsNullOrEmpty(local)){
                directory=Path.Combine(local,"IRCAM Thermal Viewer");
                string docs=Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                id=Restore(directory,String.IsNullOrEmpty(docs)?"":Path.Combine(docs,"IRCAMApplicationPreset.txt"));
            }
        } catch(Exception){ Write(output,"Não foi possível recuperar a última câmera. Selecione o modelo na lista.",3); }
        int position=id<2?-1:box.Items.IndexOf(Translate(models[id]));
        if(position>=2)box.SelectedIndex=position;
        box.SelectedIndexChanged+=delegate {Remember(box);};
        box.SelectionChangeCommitted+=delegate {Remember(box);};
        current=box.SelectedIndex>=2?ModelId(box.SelectedItem as string):-1;
        if(position<2||current!=id){
            Write(output,"Selecione a câmera e clique em Conectar. O modelo ficará salvo para a próxima abertura.",1);
            return false;
        }
        Remember(box);
        wantedIndex=-1;
        // P3 uses the viewer's native WinUSB check instead of DirectShow.
        if(id!=25){
            try{
                var devices=ReadDevices();
                bool generic=Array.IndexOf(aliases[id],"USB Camera")>=0 || Array.IndexOf(aliases[id],"Camera")>=0;
                wantedIndex=Find(id,devices,generic?Known(id):"");
                if(wantedIndex<0){
                    bool ambiguous=devices.Exists(d=>d.Generic && Array.IndexOf(aliases[id],d.Name)>=0);
                    Write(output,ambiguous?"Identificação USB genérica. Confira o modelo e clique em Conectar para associar a câmera.":Translate(models[id])+" não detectada. Conecte a câmera ao USB e clique em Conectar.",ambiguous?3u:1u);
                    return false;
                }
            } catch(Exception){
                if(Array.IndexOf(aliases[id],"USB Camera")>=0 || Array.IndexOf(aliases[id],"Camera")>=0){
                    Write(output,"Não foi possível confirmar a identificação USB. Verifique o modelo e clique em Conectar.",3);
                    return false;
                }
                // The original driver can still match models with specific names.
                wantedIndex=-1;
            }
        }
        automatic=true;
        Write(output,"Conexão automática com "+Translate(models[id])+"…",1);
        return true;
    }
    public static bool AllowDevice(int index){
        if(automatic && wantedIndex>=0 && index!=wantedIndex)return false;
        openedIndex=index;
        return true;
    }
    public static void Manual(ComboBox box,RichTextBox output){
        if(!started){
            // User may connect before the deferred startup timer fires.
            started=true;
            logBox=output;
            string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if(!String.IsNullOrEmpty(local))directory=Path.Combine(local,"IRCAM Thermal Viewer");
            box.SelectedIndexChanged+=delegate {Remember(box);};
            box.SelectionChangeCommitted+=delegate {Remember(box);};
        }
        automatic=false;
        wantedIndex=openedIndex=-1;
        Remember(box);
    }
    public static void Confirm(){
        if(current<2 || current>=models.Length)return;
        Save("camera.txt",models[current]);
        if(automatic || openedIndex<0)return;
        if(Array.IndexOf(aliases[current],"USB Camera")<0 && Array.IndexOf(aliases[current],"Camera")<0)return;
        try {
            var devices=ReadDevices();
            if(openedIndex>=devices.Count)return;
            Device d=devices[openedIndex];
            if(d.Generic && d.Hardware.Length>0 && Array.IndexOf(aliases[current],d.Name)>=0)
                Save(HardwareFile(current),d.Hardware);
        }catch(Exception){Write(logBox,"A câmera funciona, mas não foi possível guardar sua identificação USB.",3);}
    }
    public static void EndAutomatic(Button button,bool streaming){
        automatic=false;
        wantedIndex=openedIndex=-1;
        if(!streaming && button!=null && !button.IsDisposed){
            button.Text="Conectar";
            button.FlatAppearance.BorderColor=Color.FromArgb(45,45,45);
            Write(logBox,"Conexão automática indisponível. Confira o modelo e clique em Conectar para tentar de novo.",3);
        }
    }
}
