using System;
using System.Linq;
using System.Collections.Generic;
using dnlib.DotNet;
using dnlib.DotNet.Emit;
class Verify{
 static void Check(bool pass,string msg){if(!pass)throw new Exception(msg);}
 static void Main(string[] args){
 var a=ModuleDefMD.Load(args[0]);
 var b=ModuleDefMD.Load(args[1]);
 int types=0,fields=0,methods=0,changes=0,refs=0;
 Check(a.Machine==b.Machine && a.EntryPoint.MDToken==b.EntryPoint.MDToken && a.EntryPoint.FullName==b.EntryPoint.FullName,"startup");
 foreach(var r in a.Resources.OfType<EmbeddedResource>()){
 var x=b.Resources.OfType<EmbeddedResource>().Single(z=>z.Name==r.Name);
 Check(r.CreateReader().ToArray().SequenceEqual(x.CreateReader().ToArray()),"Resource "+r.Name);}
 foreach(var t in a.GetTypes()){
 var to=(TypeDef)b.ResolveToken(t.MDToken);
 Check(t.FullName==to.FullName,t.FullName); types++;
 foreach(var f in t.Fields){
 var g=(FieldDef)b.ResolveToken(f.MDToken);
 Check(g.FullName==f.FullName && f.RVA==g.RVA,f.FullName);fields++;}
 foreach(var m in t.Methods){
 methods++;
 var n=(MethodDef)b.ResolveToken(m.MDToken);
 Check(m.FullName==n.FullName && m.HasBody==n.HasBody,m.FullName);
 if(!m.HasBody){Check(m.RVA==n.RVA,m.FullName);continue;}
 var old=m.Body.Instructions;var cur=n.Body.Instructions;
 if(!old.Select(x=>x.ToString()).SequenceEqual(cur.Select(x=>x.ToString()))){
 Console.WriteLine("Changed "+t.Name+"."+m.Name+" "+old.Count+" -> "+cur.Count);
 changes++;}
 foreach(var i in cur){
 if(i.Operand is IField && ((IField)i.Operand).DeclaringType!=null){
 var f=(IField)i.Operand; string field=f.Name;
 if(field.Contains("UndockButton") || field=="TempMeasMenuButton"||field=="SurfacePlotMenuButton"||field=="ShowLiveViewStatisticsButton"||field=="GlobalTempMeasMenuButton"||field=="GlobalSurfacePlotMenuButton")Console.WriteLine(t.Name+"."+m.Name+" uses "+field+" "+i.OpCode);
 }
 if(i.Operand is Instruction) Check(cur.Contains((Instruction)i.Operand),"jump");
 if(i.Operand is IMemberRef && ((IMemberRef)i.Operand).FullName.Contains("Forms, Version=")) refs++;
 }
 }
 }
 Console.WriteLine("Types "+types+", fields "+fields+", methods "+methods+", resources "+a.Resources.Count+", changed "+changes+" unresolved "+refs);
 Check(changes==72 && a.Resources.Count==b.Resources.Count && b.GetAssemblyRefs().All(z=>a.GetAssemblyRefs().Any(y=>y.FullName==z.FullName)||z.Name=="IRCAM.Brasil"),"unexpected changes");
 }
}
