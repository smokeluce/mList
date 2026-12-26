using System;
using System.IO;
namespace mList;
public static class Settings {
 static string PathFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"mList","settings.txt");
 public static bool NotesVisible { get { try{return !File.Exists(PathFile)||File.ReadAllText(PathFile).Contains("notes=1");}catch{return true;} }
  set { try{Directory.CreateDirectory(Path.GetDirectoryName(PathFile)!); File.WriteAllText(PathFile,value?"notes=1":"notes=0");}catch{} } }
}
