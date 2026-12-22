using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using dnlib.DotNet;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Writer;
class Link {
 static ModuleDefMD app;
 static void Require(bool pass,string msg){ if(!pass) throw new Exception(msg); }
 static MethodDef Get(TypeDef t,string name){return t.Methods.Single(x=>x.Name==name);}
 static void CompileForm(TypeDef form){
   var target=app.Find(form.FullName,false);
   var src=Get(form,"InitializeComponent");
   var dst=Get(target,"InitializeComponent");
   var import=new Importer(app, ImporterOptions.TryToUseDefs);
   var body=src.Body;
   Require(body.ExceptionHandlers.Count==0,"unexpected handler");
   foreach(var local in body.Variables) local.Type=import.Import(local.Type);
   foreach(var instr in body.Instructions){
     object obj=instr.Operand;
     var field=obj as IField;
     var met=obj as IMethod;
     var type=obj as ITypeDefOrRef;
     if(field!=null && field.DeclaringType.FullName==form.FullName){
       var f=target.Fields.Single(x=>x.Name==field.Name);
       Require(f.FieldType.FullName==field.FieldSig.Type.FullName,f.Name);
       instr.Operand=f;
     }else if(met!=null && met.DeclaringType.FullName==form.FullName){
       var dest=Get(target,met.Name);
       Require(dest.MethodSig.ToString()==met.MethodSig.ToString(),met.Name);
       instr.Operand=dest;
     }else if(type!=null && type.FullName==form.FullName) instr.Operand=target;
     else if(field!=null)instr.Operand=import.Import(field);
     else if(met!=null)instr.Operand=import.Import(met);
     else if(type!=null)instr.Operand=import.Import(type);
     else if(obj is Parameter)instr.Operand=dst.Parameters[((Parameter)obj).Index];
     else Require(obj==null || obj is string || obj is int || obj is sbyte || obj is float || obj is Local || obj is Instruction,"unknown "+obj);
   }
   dst.Body=body;
   Console.WriteLine("Compiled "+form.FullName+" "+body.Instructions.Count);
 }
 static void Main(string[] args){
   app=ModuleDefMD.Load(args[0]);
   var ui=ModuleDefMD.Load("Forms.dll");
   var main=app.Find("IRCAMThermalViewer.MainGUI",false);
   var stream=app.Find("IRCAMThermalViewer.LiveViewStream",false);
   var globals=app.Find("GlobalVariables",false);
   foreach(var name in new[]{"MainGUI","LiveViewTools"})CompileForm(ui.Find("IRCAMThermalViewer."+name,false));
   var init=Get(main,"InitializeComponentArrays");
   var arr=init.Body.Instructions;
   var buttons=globals.Fields.Single(x=>x.Name=="MainGUILeftMenuButtons");
   var btnType=(ITypeDefOrRef)arr[1].Operand;
   var live=main.Fields.Single(x=>x.Name=="LiveViewMenuButton");
   init.Body=new CilBody();
   arr=init.Body.Instructions;
   arr.Add(Instruction.CreateLdcI4(1));
   arr.Add(OpCodes.Newarr.ToInstruction(btnType));
   arr.Add(OpCodes.Dup.ToInstruction());
   arr.Add(Instruction.CreateLdcI4(0));
   arr.Add(OpCodes.Ldarg_0.ToInstruction());
   arr.Add(OpCodes.Ldfld.ToInstruction(live));
   arr.Add(OpCodes.Stelem_Ref.ToInstruction());
   arr.Add(OpCodes.Stsfld.ToInstruction(buttons));
   arr.Add(OpCodes.Ret.ToInstruction());
   var importer=new Importer(app,ImporterOptions.TryToUseDefs);
   var ctor=Get(main,".ctor").Body.Instructions;
   int pos=ctor.IndexOf(ctor.Single(i=>i.Operand is IMethod && ((IMethod)i.Operand).Name=="RMH_Winforms_ChangeFormTitleBarText"))+1;
   ctor.Insert(pos++,OpCodes.Ldarg_0.ToInstruction());
   ctor.Insert(pos++,OpCodes.Ldstr.ToInstruction("IRCAM Thermal Viewer - Version 3.0.0"));
   ctor.Insert(pos++,OpCodes.Callvirt.ToInstruction(importer.Import(typeof(System.Windows.Forms.Form).GetProperty("Text").GetSetMethod())));
   var dock=Get(main,"HandleFormsOpeningDockingAndUndocking");
   var d=dock.Body.Instructions;
   Require(d.Last().OpCode==OpCodes.Ret && d.Count(i=>i.OpCode==OpCodes.Ret)==1,"dock return");
   d.RemoveAt(d.Count-1);
   d.Add(OpCodes.Ldarg_0.ToInstruction());
   d.Add(OpCodes.Ldfld.ToInstruction(main.Fields.Single(x=>x.Name=="splitContainer1")));
   d.Add(OpCodes.Ldsfld.ToInstruction(app.GlobalType.Fields.Single(x=>x.Name=="isLiveViewStreamFormDocked")));
   d.Add(OpCodes.Callvirt.ToInstruction(importer.Import(typeof(System.Windows.Forms.SplitContainer).GetProperty("Panel2Collapsed").GetSetMethod())));
   d.Add(OpCodes.Ret.ToInstruction());
   var panel=Get(stream,"InitializeComponent").Body.Instructions;
   var minimum=panel.Single(i=>i.IsLdcI4() && i.GetLdcI4Value()==835);
   Require(panel[panel.IndexOf(minimum)-1].GetLdcI4Value()==150,"scroll");
   minimum.Operand=501;
   // Keep only the right-click controls used by the PT-BR live view.
   // Keep the original fields/handlers allocated for native code references;
   // remove the unused items (and redundant separators) from the menu itself.
   var menuStart=panel.IndexOf(panel.Single(i=>i.OpCode==OpCodes.Ldfld &&
       i.Operand is IField && ((IField)i.Operand).Name=="liveViewStreamToolStripMenuItem" &&
       panel[panel.IndexOf(i)+1].OpCode==OpCodes.Stelem_Ref))-6;
   Require(panel[menuStart].GetLdcI4Value()==32 && panel[menuStart+1].OpCode==OpCodes.Newarr &&
       panel[menuStart+2].IsStloc(),"live menu array");
   var menuKeep=new HashSet<int>{0,1,10,11,12,13,14,15,16,22,23,28,29};
   for(int k=31;k>=0;k--){
       int at=menuStart+3+5*k;
       Require(panel[at].IsLdloc() && panel[at+1].GetLdcI4Value()==k &&
           panel[at+2].OpCode==OpCodes.Ldarg_0 && panel[at+3].OpCode==OpCodes.Ldfld &&
           panel[at+4].OpCode==OpCodes.Stelem_Ref,"live menu item "+k);
       if(!menuKeep.Contains(k)){
           for(int n=0;n<5;n++)panel.RemoveAt(at);
       }else{
           var ix=panel[at+1];
           ix.OpCode=OpCodes.Ldc_I4;
           ix.Operand=menuKeep.Count(n=>n<k);
       }
   }
   panel[menuStart].OpCode=OpCodes.Ldc_I4;
   panel[menuStart].Operand=menuKeep.Count;

   var session = new TypeDefUser("IRCAMThermalViewer","StreamSession",app.CorLibTypes.Object.TypeDefOrRef);
   session.Attributes=TypeAttributes.NotPublic|TypeAttributes.Abstract|TypeAttributes.Sealed|TypeAttributes.BeforeFieldInit;
   app.Types.Add(session);
   var pending=new FieldDefUser("StreamCalibrationPending",new FieldSig(app.CorLibTypes.Boolean),FieldAttributes.Assembly|FieldAttributes.Static);
   session.Fields.Add(pending);
   Func<string,FieldDef> global=name=>app.GlobalType.Fields.Single(x=>x.Name==name);
   pos=ctor.IndexOf(ctor.Single(i=>i.Operand is IMethod && ((IMethod)i.Operand).Name=="RMH_Application_SetSavedSessionConfigToApplication"))+1;
   Require(ctor[pos].OpCode==OpCodes.Newobj,"preset order");
   foreach(string line in File.ReadAllLines("startup.txt")){
      string[] pair=line.Split('=');
      ctor.Insert(pos++,Instruction.CreateLdcI4(int.Parse(pair[1])));
      ctor.Insert(pos++,OpCodes.Stsfld.ToInstruction(global(pair[0])));
   }
   var settings=Get(app.Find("IRCAMThermalViewer.ThermalCameraGUI",false),"InitializeComponent");
   var settingsIL=settings.Body.Instructions;
   var setVisible=importer.Import(typeof(System.Windows.Forms.Control).GetProperty("Visible").GetSetMethod());
   foreach(string name in File.ReadAllLines("hidden.txt")){
      var fld=settings.DeclaringType.Fields.Single(x=>x.Name==name);
      pos=settingsIL.IndexOf(settingsIL.Single(i=>i.OpCode==OpCodes.Ldstr && (string)i.Operand==name))+1;
      Require(settingsIL[pos].Operand.ToString().Contains("::set_Name("),"settings name");
      ++pos;
      settingsIL.Insert(pos++,OpCodes.Ldarg_0.ToInstruction());
      settingsIL.Insert(pos++,OpCodes.Ldfld.ToInstruction(fld));
      settingsIL.Insert(pos++,OpCodes.Ldc_I4_0.ToInstruction());
      settingsIL.Insert(pos++,OpCodes.Callvirt.ToInstruction(setVisible));
   }
   pos=settingsIL.IndexOf(settingsIL.Single(i=>i.Operand is IMethod && ((IMethod)i.Operand).Name=="set_AutoScrollMinSize"));
   Require(settingsIL[pos-3].GetLdcI4Value()==900,"height");
   settingsIL[pos-3].Operand=0;
   pos=settingsIL.IndexOf(settingsIL.Single(i=>i.OpCode==OpCodes.Ldstr && (string)i.Operand=="ScrollPaddingPanel"));
   Require(settingsIL[pos+6].GetLdcI4Value()==650,"padding");
   settingsIL[pos+6].Operand=12;
   var reset=Get(app.GlobalType,"RMH_ThermalViewer_HandleSellectedDeviceOrModeChange").Body.Instructions;
   reset.Insert(0,OpCodes.Ldc_I4_0.ToInstruction());
   reset.Insert(1,OpCodes.Stsfld.ToInstruction(pending));
   var tick=Get(main,"MainGUIUpdateTimer_Tick");
   var q=tick.Body.Instructions;
   var streamForm=main.NestedTypes.Single(x=>x.Name=="ManagedLocals").Fields.Single(x=>x.Name=="LiveViewStreamForm");
   var auto=Get(stream,"autoToolStripMenuItem_Click");
   auto.Access=MethodAttributes.Public;
   var calibrate=Get(app.GlobalType,"RMH_IRThermalCamera_CalibrateThermalCamera");
   var cal=calibrate.Body.Instructions;
   // Route pool 6 to the existing unsupported-camera notice in Settings.
   Require(cal[10].OpCode==OpCodes.Ldloc_0 && cal[11].GetLdcI4Value()==2 && cal[12].OpCode==OpCodes.Beq,"pool 2");
   cal.Insert(10,OpCodes.Ldloc_0.ToInstruction());
   cal.Insert(11,OpCodes.Ldc_I4_6.ToInstruction());
   cal.Insert(12,OpCodes.Beq.ToInstruction((Instruction)cal[14].Operand));
   // Use the same camera status field as the disconnect check in this timer.
   int status=q.IndexOf(q.Single(i=>i.OpCode==OpCodes.Ldsflda && i.Operand==global("IRCamera")));
   Require(q[status+3].OpCode==OpCodes.Ldind_U1 && q[status+1].GetLdcI4Value()==80,"camera status");
   var connected=q.Skip(status).Take(4).Select(i=>i.Clone()).ToArray();
   pos=q.IndexOf(q.Single(i=>i.Operand is IMethod && ((IMethod)i.Operand).Name=="RMH_ThermalViewer_UpdateLiveView"))+1;
   var next=q[pos];
   q.Insert(pos++,OpCodes.Ldsfld.ToInstruction(pending));
   q.Insert(pos++,OpCodes.Brfalse.ToInstruction(next));
   q.Insert(pos++,OpCodes.Ldsfld.ToInstruction(global("IsCapturedFrameNewFlag")));
   q.Insert(pos++,OpCodes.Brfalse.ToInstruction(next));
   foreach(var ins in connected)q.Insert(pos++,ins);
   q.Insert(pos++,OpCodes.Brfalse.ToInstruction(next));
   foreach(var fileMode in new[]{"InRecordingAnalysisModeFlag","InSnapShotAnalysisModeFlag"}){
      q.Insert(pos++,OpCodes.Ldsfld.ToInstruction(global(fileMode)));
      q.Insert(pos++,OpCodes.Brtrue.ToInstruction(next));
   }
   q.Insert(pos++,OpCodes.Ldc_I4_0.ToInstruction());
   q.Insert(pos++,OpCodes.Stsfld.ToInstruction(pending));
   q.Insert(pos++,OpCodes.Ldsfld.ToInstruction(streamForm));
   q.Insert(pos++,OpCodes.Ldnull.ToInstruction());
   q.Insert(pos++,OpCodes.Ldnull.ToInstruction());
   q.Insert(pos++,OpCodes.Callvirt.ToInstruction(auto));
   q.Insert(pos++,OpCodes.Call.ToInstruction(calibrate));
   tick.Body.SimplifyBranches();tick.Body.OptimizeBranches();
   var connect=Get(app.GlobalType,"RMH_IRThermalCamera_ConnectToThermalCameraOrAnalysisMode");
   var c=connect.Body.Instructions;
   pos=c.IndexOf(c.Single(i=>i.Operand is IMethod && ((IMethod)i.Operand).Name=="RMH_IRThermalCamera_StartCapturing"));
   c.Insert(pos++,OpCodes.Ldc_I4_0.ToInstruction());
   c.Insert(pos++,OpCodes.Stsfld.ToInstruction(global("IsCapturedFrameNewFlag")));
   var enables=c.Where(i=>i.Operand is IMethod && ((IMethod)i.Operand).Name=="RMH_Application_EnableApplicationFeatures").ToArray();
   Require(enables.Length==3,"expected camera, snapshot and video");
   pos=c.IndexOf(enables.Last())+1;
   Require(c[pos].OpCode==OpCodes.Br && c[pos+2].Operand.ToString().EndsWith("::CameraConnectErrorFlag"),"camera success branch");
   c.Insert(pos++,OpCodes.Ldc_I4_1.ToInstruction());
   c.Insert(pos++,OpCodes.Stsfld.ToInstruction(pending));
   c.Insert(pos++,OpCodes.Ldsfld.ToInstruction(buttons));
   c.Insert(pos++,OpCodes.Ldc_I4_0.ToInstruction());
   c.Insert(pos++,OpCodes.Ldelem_Ref.ToInstruction());
   c.Insert(pos++,OpCodes.Callvirt.ToInstruction(importer.Import(typeof(System.Windows.Forms.Button).GetMethod("PerformClick"))));
   connect.Body.SimplifyBranches();connect.Body.OptimizeBranches();
   var pt=ModuleDefMD.Load("IRCAM.Brasil.dll").Find("IRCAMBrasil",false);
   Func<string,IMethod> ptMethod=name=>importer.Import(Get(pt,name));
   Func<Instruction,string,bool> calls=(i,n)=>i.Operand is IMethod && ((IMethod)i.Operand).Name==n;
   Action<Instruction> skip=i=>{i.OpCode=OpCodes.Nop;i.Operand=null;};
   var uiMap=File.ReadAllLines("ui.tsv").Select(line=>line.Split('\t')).ToDictionary(pair=>pair[0].Replace("\\n","\n"),pair=>pair[1].Replace("\\n","\r\n"));
   var used=new HashSet<string>();
   foreach(var t in app.GetTypes()){
     foreach(var m in t.Methods.Where(x=>x.HasBody)){
       var code=m.Body.Instructions;
       for(int j=0;j<code.Count-1;j++){
         if(code[j].OpCode!=OpCodes.Ldstr)continue;
         string before=((string)code[j].Operand).Replace("\r","");
         if(!uiMap.ContainsKey(before) || calls(code[j+1],"set_Name") || calls(code[j+1],"set_Tag") || calls(code[j+1],"GetString") || calls(code[j+1],"GetObject"))continue;
         used.Add(before);
         code[j].Operand=uiMap[before];
       }
     }
   }
   Console.WriteLine("UI translated "+used.Count+" of "+uiMap.Count);
   foreach(var missing in uiMap.Keys.Except(used))Console.WriteLine("Skipped: "+missing);
   var help=settingsIL.Single(i=>i.OpCode==OpCodes.Ldstr && (string)i.Operand=="label35.Text");
   pos=settingsIL.IndexOf(help);
   Require(calls(settingsIL[pos+1],"GetString"),"help");
   help.OpCode=OpCodes.Pop;help.Operand=null;
   settingsIL[pos+1].OpCode=OpCodes.Ldstr;
   settingsIL[pos+1].Operand="Selecione o modelo na lista e clique em Conectar.\r\nAo trocar de modelo, a câmera atual será desconectada.\r\n\r\nA câmera não aparece?\r\n\r\nConfira a conexão USB e o modelo selecionado.\r\nNo Gerenciador de Dispositivos do Windows, verifique\r\nse o computador reconhece a câmera.";
   foreach(var name in new[]{"RMH_Winforms_ChangeFormTitleBarText","RMH_Winforms_CombiBox_AddArrayOfItemStrings"}){
     var met=Get(app.GlobalType,name);
     var code=met.Body.Instructions;
     pos=code.IndexOf(code.Single(i=>calls(i,"RMH_Conversion_StdStringToSystemString")))+1;
     code.Insert(pos,OpCodes.Call.ToInstruction(ptMethod("Translate")));
     met.Body.SimplifyBranches();met.Body.OptimizeBranches();
   }
   pos=ctor.IndexOf(ctor.Single(i=>calls(i,"InitializeGlobalFormsObjects")))+1;
   foreach(string field in new[]{"GUIInfoTextArea","splitContainer1","ThermalCAMMenuButton","LiveViewMenuButton"}){
      ctor.Insert(pos++,OpCodes.Ldarg_0.ToInstruction());
      ctor.Insert(pos++,OpCodes.Ldfld.ToInstruction(main.Fields.Single(x=>x.Name==field)));
   }
   ctor.Insert(pos++,OpCodes.Call.ToInstruction(ptMethod("Configure")));
   pos=ctor.IndexOf(ctor.Single(i=>calls(i,"HandleFormsOpeningDockingAndUndocking")));
   var show=Get(main,"ThermalCAMMenuButton_Click").Body.Instructions;
   int click=show.IndexOf(show.Single(i=>calls(i,"HandleFormsOpeningDockingAndUndocking")));
   foreach(int offset in new[]{-6,-4,-3,-2}){
      Require(ctor[pos+offset].Operand.ToString().Contains("WelcomeScreen") && show[click+offset].Operand.ToString().Contains("ThermalCamera"),"startup form");
      ctor[pos+offset].Operand=show[click+offset].Operand;
   }
   var welcome=ctor.Single(i=>i.OpCode==OpCodes.Newobj && i.Operand.ToString().Contains("WelcomeScreen::.ctor"));
   pos=ctor.IndexOf(welcome);
   Require(ctor[pos+1].OpCode==OpCodes.Stsfld,"welcome ctor");skip(welcome);skip(ctor[pos+1]);
   Get(main,".ctor").Body.SimplifyBranches();Get(main,".ctor").Body.OptimizeBranches();
   var log=Get(app.GlobalType,"RMH_Winforms_RichTextBox_WriteLine");
   var ops=log.Body.Instructions;
   // Keep both C++ cleanup handlers and the std::string copy/conversion intact.
   int first=ops.IndexOf(ops.First(i=>i.OpCode==OpCodes.Ldloca_S || i.OpCode==OpCodes.Ldloca));
   Require(first>0 && ops[first-1].Operand.ToString().Contains("Clear()"),"old clear");
   for(int j=0;j<first;j++)skip(ops[j]);
   pos=ops.IndexOf(ops.Single(i=>calls(i,"RMH_Conversion_StdStringToSystemString")))+1;
   Require(calls(ops[pos],"AppendText"),"log append");
   ops[pos].OpCode=OpCodes.Ldarg_2;ops[pos++].Operand=null;
   ops[pos].OpCode=OpCodes.Call;ops[pos++].Operand=ptMethod("Write");
   while(ops[pos].OpCode!=OpCodes.Leave_S && ops[pos].OpCode!=OpCodes.Leave)skip(ops[pos++]);
   log.Body.SimplifyBranches();log.Body.OptimizeBranches();
   Require(c[2].Operand.ToString().Contains("GlobalGUIInfoTextArea") && calls(c[3],"Clear"),"connect clear");
   skip(c[2]);skip(c[3]);
   // With no panel open, dock the settings form instead of the removed welcome screen.
   int lastDock=d.IndexOf(d.Last(i=>calls(i,"RMH_Winforms_OpenAndDockFormInParentPanel")));
   foreach(int offset in new[]{-5,-3,-2,-1}){
      Require(d[lastDock+offset].Operand.ToString().Contains("WelcomeScreen"),"fallback");
      d[lastDock+offset].Operand=show[click+offset-1].Operand;
   }
   var startup=Get(app.GlobalType,"main").Body.Instructions;
   pos=startup.IndexOf(startup.Single(i=>i.OpCode==OpCodes.Newobj && i.Operand.ToString().Contains("SplashScreen::.ctor")));
   Require(calls(startup[pos+1],"Run") && startup[pos+2].Operand.ToString().Contains("MainGUI::.ctor"),"splash");
   skip(startup[pos]);skip(startup[pos+1]);
   var sources=globals.Fields.Single(x=>x.Name=="GlobalCameraSourceDropList");
   var connectButton=globals.Fields.Single(x=>x.Name=="GlobalConnectButton");
   var output=globals.Fields.Single(x=>x.Name=="GlobalGUIInfoTextArea");
   // One check per launch. Use the connection routine directly; no modal pop-up on startup.
   var shown=Get(main,"MainGUI_Shown");
   // Post automatic initialization after the first complete paint.
   var launch=new MethodDefUser("StartRememberedCamera",MethodSig.CreateInstance(app.CorLibTypes.Void),
      MethodImplAttributes.IL|MethodImplAttributes.Managed,MethodAttributes.Private|MethodAttributes.HideBySig);
   launch.Body=new CilBody();main.Methods.Add(launch);
   shown.Body=new CilBody();
   var schedule=shown.Body.Instructions;
   schedule.Add(OpCodes.Ldarg_0.ToInstruction());
   schedule.Add(OpCodes.Ldarg_0.ToInstruction());
   schedule.Add(OpCodes.Ldftn.ToInstruction(launch));
   schedule.Add(OpCodes.Newobj.ToInstruction(importer.Import(typeof(Action).GetConstructor(new[]{typeof(object),typeof(IntPtr)}))));
   schedule.Add(OpCodes.Call.ToInstruction(ptMethod("ScheduleStartup")));
   schedule.Add(OpCodes.Ret.ToInstruction());
   var sh=launch.Body.Instructions;
   var done=OpCodes.Ret.ToInstruction();
   sh.Add(OpCodes.Ldsfld.ToInstruction(sources));
   sh.Add(OpCodes.Ldsfld.ToInstruction(output));
   sh.Add(OpCodes.Call.ToInstruction(ptMethod("Prepare")));
   sh.Add(OpCodes.Brfalse.ToInstruction(done));
   sh.Add(OpCodes.Call.ToInstruction(ptMethod("PaintPending")));
   sh.Add(OpCodes.Call.ToInstruction(connect));
   sh.Add(OpCodes.Ldsfld.ToInstruction(connectButton));
   sh.Add(OpCodes.Ldsfld.ToInstruction(pending));
   sh.Add(OpCodes.Call.ToInstruction(ptMethod("EndAutomatic")));
   sh.Add(done);
   var manual=Get(settings.DeclaringType,"ConnectButton_Click").Body.Instructions;
   manual.Insert(0,OpCodes.Ldsfld.ToInstruction(sources));
   manual.Insert(1,OpCodes.Ldsfld.ToInstruction(output));
   manual.Insert(2,OpCodes.Call.ToInstruction(ptMethod("Manual")));
   pos=c.IndexOf(c.Single(i=>i.Operand==pending && i.OpCode==OpCodes.Stsfld))+1;
   c.Insert(pos,OpCodes.Call.ToInstruction(ptMethod("Confirm")));
   connect.Body.SimplifyBranches();connect.Body.OptimizeBranches();
   // The original DirectShow friendly-name test stays required. In automatic mode
   // also require the index selected via the USB descriptor check.
   var probe=Get(app.GlobalType,"RMH_IRThermalCamera_ConnectToThermalCamera");
   var dev=probe.Body.Instructions;
   var match=dev.Single(i=>i.Offset==0x761 && (i.OpCode==OpCodes.Brtrue_S||i.OpCode==OpCodes.Brtrue));
   var success=(Instruction)match.Operand;
   pos=dev.IndexOf(match);
   var failed=dev[pos+1];
   var indexLoad=dev.Single(i=>i.Offset==0x7AA);
   Require(success.Offset==0x79F && failed.Offset==0x763 && indexLoad.OpCode==OpCodes.Ldloc_S && ((Local)indexLoad.Operand).Index==5,"device match branch");
   match.OpCode=OpCodes.Brfalse;match.Operand=failed;
   dev.Insert(++pos,indexLoad.Clone());
   dev.Insert(++pos,OpCodes.Call.ToInstruction(ptMethod("AllowDevice")));
   dev.Insert(++pos,OpCodes.Brtrue.ToInstruction(success));
   probe.Body.SimplifyBranches();probe.Body.OptimizeBranches();
   var photo=Get(app.GlobalType,"RMH_ThermalViewer_SaveLiveViewSnapshot");
   var px=photo.Body.Instructions;
   var checks=px.Where(i=>i.OpCode==OpCodes.Ldsfld && i.Operand==global("CaptureRawSensorSnapshotFlag")).ToArray();
   Require(checks.Length==2 && px.Count(i=>calls(i,"RMH_Winforms_SavePanelSnapShotPNG"))==2,"snapshot");
   foreach(var flag in checks){flag.OpCode=OpCodes.Ldc_I4_0;flag.Operand=null;}
   var raw=px.Single(i=>calls(i,"RMH_IRThermalCamera_ConvertCapturedRawImageDataToSnapshotPNG"));
   pos=px.IndexOf(raw);
   Require(px[pos+1].OpCode==OpCodes.Stloc_1,"snapshot raw flag");
   raw.OpCode=OpCodes.Pop;raw.Operand=null;
   skip(px[pos+1]);
   photo.Body.SimplifyBranches();photo.Body.OptimizeBranches();
   pos=ctor.IndexOf(ctor.Single(i=>calls(i,"RMH_Application_SetSavedSessionConfigToApplication")))+1;
   ctor.Insert(pos++,OpCodes.Ldc_I4_0.ToInstruction());
   ctor.Insert(pos++,OpCodes.Stsfld.ToInstruction(global("CaptureRawSensorSnapshotFlag")));
   ctor.Insert(pos++,OpCodes.Ldc_I4_S.ToInstruction((sbyte)25));
   ctor.Insert(pos++,OpCodes.Stsfld.ToInstruction(global("RecordingFrameRateSetValue")));
   // Keep Panel2 collapsed. The log now lives inside the settings page.
   var collapse=d.Single(i=>calls(i,"set_Panel2Collapsed"));
   pos=d.IndexOf(collapse)-1;
   Require(d[pos].Operand.ToString().EndsWith("::isLiveViewStreamFormDocked"),"splitter");
   d[pos].OpCode=OpCodes.Ldc_I4_1;d[pos].Operand=null;
   var cameraForm=main.NestedTypes.Single(x=>x.Name=="ManagedLocals").Fields.Single(x=>x.Name=="ThermalCameraGUIForm");
   pos=ctor.IndexOf(ctor.Single(i=>i.OpCode==OpCodes.Stsfld && i.Operand==cameraForm))+1;
   ctor.Insert(pos++,OpCodes.Ldsfld.ToInstruction(cameraForm));
   ctor.Insert(pos++,OpCodes.Call.ToInstruction(ptMethod("Compact")));
   pos=ctor.IndexOf(ctor.Single(i=>i.OpCode==OpCodes.Stsfld && i.Operand==global("SelectedColorPaletteIndex")));
   ctor.Insert(pos-1,OpCodes.Ldstr.ToInstruction("palette"));
   ctor.Insert(pos+1,OpCodes.Call.ToInstruction(ptMethod("ReadPref")));
   var st=Get(stream,".ctor").Body.Instructions;
   pos=st.IndexOf(st.Single(i=>calls(i,"InitializeComponentArraysAndGlobalObjects")))+1;
   foreach(string name in new[]{"ColorBarMainPanel","toggleColorBarVisibilityToolStripMenuItem"}){
       st.Insert(pos++,OpCodes.Ldarg_0.ToInstruction());
       st.Insert(pos++,OpCodes.Ldfld.ToInstruction(stream.Fields.Single(x=>x.Name==name)));
   }
   st.Insert(pos++,OpCodes.Call.ToInstruction(ptMethod("RemoveScale")));
   st.Insert(pos++,OpCodes.Ldc_I4_0.ToInstruction());
   st.Insert(pos++,OpCodes.Stsfld.ToInstruction(global("ColorBarPanelVisibilityFlag")));
   var toolbar=app.Find("IRCAMThermalViewer.LiveViewTools",false);
   var options=new Dictionary<string,string>{
     {"MaxTempTrackButton","MaxTempTrackingEnableFlag"},{"MinTempTrackButton","MinTempTrackingEnableFlag"},
     {"CenterTempTrackButton","CenterTempTrackingEnableFlag"},{"CursorTempTrackButton","CursorTempTrackEnableFlag"},
     {"ImageSharpButton","LiveViewImageSharpeningEnableFlag"},{"FixedAspectRatioButton","FixedLiveViewAspectRatio"},
     {"EnhancedResButton","EnhancedResEnableFlag"},{"UltraResolutionButton","UltraResolutionEnableFlag"},
     {"SaveRawAnalysisRecordingButton","SaveRAWDataRecordingFlag"},{"palette","SelectedColorPaletteIndex"}
   };
   foreach(var pair in options){
      var target=pair.Key=="SaveRawAnalysisRecordingButton"?settings.DeclaringType:toolbar;
      var handler=Get(target,pair.Key=="palette"?"ColorPaletteComboBox_SelectedIndexChanged":pair.Key+"_Click");
      var seq=handler.Body.Instructions;
      Require(seq.Last().OpCode==OpCodes.Ret && seq.Count(i=>i.OpCode==OpCodes.Ret)==1,"click return");
      var flag=global(pair.Value);
      pos=seq.Count-1;
      if(pair.Key!="SaveRawAnalysisRecordingButton"){
         seq.Insert(pos++,OpCodes.Ldstr.ToInstruction(pair.Key));
         seq.Insert(pos++,OpCodes.Ldsfld.ToInstruction(flag));
         seq.Insert(pos++,OpCodes.Call.ToInstruction(ptMethod("WritePref")));
      }
      if(pair.Key=="palette")continue;
      // Replay a toggle only when the persisted state differs from the R4 default,
      // so the OpenGL renderer, native flags and button border are synchronized.
      var initForm=Get(target,".ctor");
      var code=initForm.Body.Instructions;
      pos=code.IndexOf(code.Single(i=>calls(i,"KeepAlive")))-1;
      Require(code[pos].OpCode==OpCodes.Ldarg_0,"ctor end");
      var resume=OpCodes.Nop.ToInstruction();
      if(pair.Key=="SaveRawAnalysisRecordingButton"){
         code.Insert(pos++,OpCodes.Ldc_I4_0.ToInstruction());
      }else{
         code.Insert(pos++,OpCodes.Ldstr.ToInstruction(pair.Key));
         code.Insert(pos++,OpCodes.Ldsfld.ToInstruction(flag));
         code.Insert(pos++,OpCodes.Call.ToInstruction(ptMethod("ReadPref")));
      }
      code.Insert(pos++,OpCodes.Ldsfld.ToInstruction(flag));
      code.Insert(pos++,OpCodes.Beq.ToInstruction(resume));
      code.Insert(pos++,OpCodes.Ldarg_0.ToInstruction());
      code.Insert(pos++,OpCodes.Ldnull.ToInstruction());
      code.Insert(pos++,OpCodes.Ldnull.ToInstruction());
      code.Insert(pos++,OpCodes.Call.ToInstruction(handler));
      code.Insert(pos++,resume);
      initForm.Body.SimplifyBranches();initForm.Body.OptimizeBranches();
   }
   var capture=Get(settings.DeclaringType,"UseWinSnippingToolButton_Click");
   var cap=capture.Body.Instructions;
   cap.Insert(0,OpCodes.Ldarg_1.ToInstruction());
   cap.Insert(1,OpCodes.Call.ToInstruction(ptMethod("CaptureChoice")));
   var configCtor=Get(settings.DeclaringType,".ctor");
   var setup=configCtor.Body.Instructions;
   pos=setup.IndexOf(setup.Single(i=>calls(i,"KeepAlive")))-1;
   var endChoice=OpCodes.Nop.ToInstruction();
   setup.Insert(pos++,OpCodes.Ldstr.ToInstruction("capture"));
   setup.Insert(pos++,OpCodes.Ldc_I4_0.ToInstruction());
   setup.Insert(pos++,OpCodes.Call.ToInstruction(ptMethod("ReadPref")));
   setup.Insert(pos++,OpCodes.Brfalse.ToInstruction(endChoice));
   setup.Insert(pos++,OpCodes.Ldarg_0.ToInstruction());
   setup.Insert(pos++,OpCodes.Ldarg_0.ToInstruction());
   setup.Insert(pos++,OpCodes.Ldfld.ToInstruction(settings.DeclaringType.Fields.Single(f=>f.Name=="UseWin11ScreenRecordToolButton")));
   setup.Insert(pos++,OpCodes.Ldnull.ToInstruction());
   setup.Insert(pos++,OpCodes.Call.ToInstruction(capture));
   setup.Insert(pos++,endChoice);
   configCtor.Body.SimplifyBranches();configCtor.Body.OptimizeBranches();
   Get(main,".ctor").Body.SimplifyBranches();Get(main,".ctor").Body.OptimizeBranches();

   // All camera settling waits keep their original duration. Repaint only.
   int waits=0;
   foreach(var m in app.GlobalType.Methods.Where(m=>m.HasBody && m.Name.ToString().StartsWith("RMH_IRThermalCamera_"))){
      foreach(var i in m.Body.Instructions.Where(i=>calls(i,"Sleep") && ((IMethod)i.Operand).DeclaringType.FullName=="System.Threading.Thread")){
         Require(((IMethod)i.Operand).MethodSig.Params[0].ElementType==ElementType.I4,"camera wait signature");
         i.Operand=ptMethod("CameraWait");waits++;
      }
   }
   Require(waits>=6,"camera waits");
   Console.WriteLine("Camera settling waits: "+waits);
   var opt=new NativeModuleWriterOptions(app,true);
   opt.MetadataOptions.Flags |= MetadataFlags.PreserveAll;
   opt.KeepWin32Resources=true;
   app.NativeWrite(args[1],opt);
 }
}
