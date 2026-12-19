using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Collections.Generic;

public static class InstallEngine {
    internal static readonly string Root=Environment.GetEnvironmentVariable("VIVI_HOME");
    const string Game="\u30f4\u30a3\u30f4\u30a3\u3068\u9b54\u6cd5\u306e\u5cf6";
    static readonly string Data=Path.Combine(Root,Game+"_Data");
    static readonly string Backup=Path.Combine(Root,"Vivi_EN_Backup");
    static readonly string[] Names={"data.unity3d",@"Managed\Assembly-CSharp.dll"};
    static readonly string[] Original={"c8d171b1fb7a5535a77b7fc7af4e8ac2e1cc78734ba50577da77cff887f82430","1c07848f436776a0d15f78288f1933ae296f000f326f80d548ba6123024934fc"};
    static readonly string[] English={"b1eaf1222e47ae1bc8c2f2b0a5a591ed85eda51f52b701bf4cecb0c6b1e14001","6155b877f8a8573f588f7207f9656b78ab50db87aa45da44e2b62fcf5c365d06"};
    static readonly string[] Delta={"634e5166d0d507203e92af17f84b0ea1f7f058c2b13ac4446dd1eea2e349aa58","b7024227590ef50cb2fddecd03e8afbc635d3ebd9f4ff6cbcd84e8a140305e93"};
    static readonly int[] Sizes={1126849423,4455424};
    static string Live(int i){return Path.Combine(Data,Names[i]);}
    static string Saved(int i){return Path.Combine(Backup,Path.GetFileName(Names[i]));}
    static void Check(bool ok,string why){if(!ok)throw new InvalidDataException(why);}
    static void Plain(string path){
        Check((File.GetAttributes(path)&FileAttributes.ReparsePoint)==0,"Links are not supported. Use a local game folder.");
    }
    static string Hash(string path){
        Plain(path);
        using(var f=File.OpenRead(path))return ViviDelta.Hash(f);
    }
    static void CopyVerified(string src,string dest,string hash){
        using(var a=File.OpenRead(src))
        using(var b=new FileStream(dest,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
            a.CopyTo(b); b.Flush(true);
        }
        Check(Hash(dest)==hash,"Copy verification failed.");
    }
        static readonly string Package=Path.Combine(Root,"Vivi_EN_Package_v1.0.0");
    static readonly string[] Files={"Manifest.json","data.unity3d.vdelta","Assembly-CSharp.dll.vdelta"};
    static readonly int[] Bytes={844,2229721,44};
    static string Pin(int i){
        return i==0?"5870937571bed86723d9a4e53754eb0983ddd83e2590d000381bd4a13e2b3129":Delta[i-1];
    }
    static void Download(string dest,int i){
        Uri url=new Uri("https://github.com/"+Environment.GetEnvironmentVariable("VIVI_REPO")+"/releases/download/v1.0.0/"+Files[i]);
        for(int hops=0;hops<6;hops++){
            Check(url.Scheme=="https" && url.IsDefaultPort && (url.Host=="github.com" || url.Host.EndsWith(".githubusercontent.com",StringComparison.OrdinalIgnoreCase)),"Unexpected download address.");
            var request=(System.Net.HttpWebRequest)System.Net.WebRequest.Create(url);
            request.AllowAutoRedirect=false;
            request.Timeout=30000; request.ReadWriteTimeout=30000;
            request.UserAgent="Vivi-Translation/1.1";
            using(var response=(System.Net.HttpWebResponse)request.GetResponse()){
                int code=(int)response.StatusCode;
                if(code==301||code==302||code==303||code==307||code==308){
                    url=new Uri(url,response.Headers["Location"]);continue;
                }
                Check(code==200 && (response.ContentLength==-1 || response.ContentLength==Bytes[i]),"Unexpected download size.");
                using(var input=response.GetResponseStream())
                using(var output=new FileStream(dest,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                    var buffer=new byte[32768];int left=Bytes[i];
                    while(left>0){
                        int n=input.Read(buffer,0,Math.Min(left,buffer.Length));
                        Check(n>0,"Incomplete download.");
                        output.Write(buffer,0,n);left-=n;
                    }
                    Check(input.ReadByte()==-1,"Oversized download.");
                    output.Flush(true);
                }
                return;
            }
        }
        throw new IOException("Too many redirects.");
    }
    static void PackageReady(Action<string> progress){
        bool cached=Directory.Exists(Package);
        string folder=cached?Package:Path.Combine(Root,"Vivi_Download_"+Guid.NewGuid().ToString("N"));
        if(!cached)Directory.CreateDirectory(folder);
        Plain(folder);
        try{
            for(int i=0;i<3;i++){
                string path=Path.Combine(folder,Files[i]);
                progress((cached?"Checking ":"Downloading ")+Files[i]+"...");
                if(!cached)Download(path,i);
                Check(File.Exists(path) && new FileInfo(path).Length==Bytes[i] && Hash(path)==Pin(i),
                    "Invalid package. Move Vivi_EN_Package_v1.0.0 aside and retry.");
            }
            if(!cached)Directory.Move(folder,Package);
        } finally {
            if(!cached && Directory.Exists(folder)){
                Plain(folder);
                foreach(string f in Files)File.Delete(Path.Combine(folder,f));
                Directory.Delete(folder,false);
            }
        }
        Plain(Package);
    }

    static void Generate(int i,string dest){
        Plain(Package); Plain(Saved(i)); Plain(Path.Combine(Package,Files[i+1]));
        using(var patch=File.OpenRead(Path.Combine(Package,Files[i+1])))
        using(var input=File.OpenRead(Saved(i))){
            Check(patch.Length==Bytes[i+1] && ViviDelta.Hash(patch)==Delta[i],"Damaged patch. Download a fresh installer.");
            patch.Position=0;
            Check(ViviDelta.Hash(input)==Original[i],"Backup verification failed.");
            input.Position=0;
            var source=ViviDelta.Source(input,i==0,patch);
            using(var output=new FileStream(dest,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                ViviDelta.Apply(source,patch,output,Sizes[i]); output.Flush(true);
            }
        }
        Check(Hash(dest)==English[i],"Translation verification failed.");
    }
    public static string Run(bool install,Action<string> progress){
        progress("Checking game files...");
        Check(File.Exists(Path.Combine(Root,Game+".exe")) && File.Exists(Path.Combine(Root,"UnityPlayer.dll")) && Directory.Exists(Data),
            "Place this installer next to the original game executable.");
        Plain(Root); Plain(Data); Plain(Path.Combine(Data,"Managed"));
        foreach(var process in Process.GetProcessesByName(Game)){
            using(process) Check(process.HasExited,"Close the game before continuing.");
        }
        string player=Path.Combine(Root,"UnityPlayer.dll");
        Plain(player);
        Plain(Path.Combine(Root,Game+".exe"));
        using(var gameLock=File.Open(Path.Combine(Root,Game+".exe"),FileMode.Open,FileAccess.Read,FileShare.None))
        using(var gate=File.Open(player,FileMode.Open,FileAccess.Read,FileShare.None)){
            return Locked(install,progress);
        }
    }
    static string Locked(bool install,Action<string> progress){
        var target=install?English:Original;
        var before=new string[2];
        var todo=new List<int>();
        long needed=64L*1024*1024;
        for(int i=0;i<2;i++){
            before[i]=Hash(Live(i));
            Check(before[i]==Original[i] || before[i]==English[i],"Incompatible game files. No changes made.");
            if(before[i]!=target[i])todo.Add(i);
        }
        if(!install && todo.Count==0)return "Original files are already in place.";
        if(Directory.Exists(Backup))Plain(Backup);
        for(int i=0;i<2;i++){
            if(!install && !todo.Contains(i))continue;
            if(File.Exists(Saved(i)))Check(Hash(Saved(i))==Original[i],"Invalid backup. No changes made.");
            else {
                Check(install && before[i]==Original[i],"Original backup missing. No changes made.");
                needed+=new FileInfo(Live(i)).Length;
            }
            if(todo.Contains(i)) needed+=install ? Sizes[i]:new FileInfo(Saved(i)).Length;
        }
        if(todo.Count==0)return "English is already installed.";
        Check(new DriveInfo(Path.GetPathRoot(Root)).AvailableFreeSpace>=needed,
            "Free at least "+Math.Ceiling(needed/1048576.0)+" MB on this drive.");
        if(install)PackageReady(progress);
        Directory.CreateDirectory(Backup); Plain(Backup);
        string id=Guid.NewGuid().ToString("N");
        string[] stage=new string[2],undo=new string[2];
        bool keep=false;
        try {
            foreach(int i in todo){
                stage[i]=Path.Combine(Backup,id+"."+i+".new");
                undo[i]=Path.Combine(Backup,id+"."+i+".old");
                if(!File.Exists(Saved(i))){
                    progress("Backing up original files...");
                    CopyVerified(Live(i),stage[i],Original[i]);
                    File.Move(stage[i],Saved(i));
                }
                progress((install?"Preparing ":"Restoring ")+Path.GetFileName(Names[i])+"...");
                if(install)Generate(i,stage[i]);
                else CopyVerified(Saved(i),stage[i],Original[i]);
            }
            for(int i=0;i<2;i++)Check(Hash(Live(i))==before[i],"Game files changed during setup. Please retry.");
            progress("Applying changes...");
            try {
                foreach(int i in todo){
                    Plain(Backup); Plain(Data); Plain(Path.Combine(Data,"Managed"));
                    Check(Hash(stage[i])==target[i] && Hash(Saved(i))==Original[i] && Hash(Live(i))==before[i],"Files changed during setup.");
                    File.Replace(stage[i],Live(i),undo[i]);
#if TEST_FAILURE
                    if(i==0)throw new IOException("Simulated failure");
#endif
                }
                for(int i=0;i<2;i++)Check(Hash(Live(i))==target[i],"Final verification failed.");
            } catch(Exception failure){
                try {
                    for(int k=todo.Count-1;k>=0;k--){
                        int i=todo[k];
                        if(File.Exists(undo[i])){
                            Check(Hash(undo[i])==before[i],"Unexpected rollback file.");
                            if(File.Exists(Live(i))){
                                Check(Hash(Live(i))==target[i],"Unexpected file during rollback.");
                                File.Replace(undo[i],Live(i),null);
                            }
                            else File.Move(undo[i],Live(i));
                        }
                        Check(Hash(Live(i))==before[i],"Rollback check failed.");
                    }
                } catch {
                    keep=true;
                    throw new IOException("Recovery incomplete. Keep Vivi_EN_Backup and close the game before retrying.");
                }
                throw new IOException("Previous files restored. "+failure.Message);
            }
            return install?"English installed. Keep Vivi_EN_Backup to restore the original.":"Original game restored. Your saves are unchanged.";
        } finally {
            if(!keep)foreach(string path in new[]{stage[0],stage[1],undo[0],undo[1]})
                if(path!=null && File.Exists(path))try{File.Delete(path);}catch(IOException){}catch(UnauthorizedAccessException){}
        }
    }
}


