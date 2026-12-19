using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;

public static class ViviDelta {
    public static string Hash(Stream input) {
        using (var h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(input)).Replace("-", "").ToLowerInvariant();
    }
    static void Require(bool value) { if (!value) throw new InvalidDataException("Invalid or incompatible data."); }
    static int Big(byte[] data,int i) {
        return (data[i]<<24)|(data[i+1]<<16)|(data[i+2]<<8)|data[i+3];
    }
    static byte[] Read(BinaryReader input,int n) {
        byte[] b=input.ReadBytes(n); Require(b.Length==n); return b;
    }
    static int Length(byte[] b,ref int i,int n) {
        if(n==15) { int extra; do {extra=b[i++]; n=checked(n+extra);} while(extra==255); }
        return n;
    }
    static void Expand(byte[] b,byte[] dest,int start,int count,int mode) {
        if(mode==0){ Require(b.Length==count); Buffer.BlockCopy(b,0,dest,start,count); return; }
        Require(mode==2 || mode==3);
        int i=0,p=start,end=start+count;
        while(i<b.Length){
            int token=b[i++], n=Length(b,ref i,token>>4);
            Require(n<=end-p);
            Buffer.BlockCopy(b,i,dest,p,n); i+=n; p+=n;
            if(i==b.Length) break;
            int offset=b[i]|(b[i+1]<<8); i+=2;
            n=checked(Length(b,ref i,token&15)+4);
            Require(offset>0 && offset<=p-start && n<=end-p);
            while(n>0) {
                int step=Math.Min(offset,n);
                Buffer.BlockCopy(dest,p-offset,dest,p,step);
                p+=step; n-=step; offset+=step;
            }
        }
        Require(p==end);
    }
    public static byte[] Table(BinaryReader input){
        byte[] header=Read(input,64);
        Require(Big(header,0)==0x556e6974 && Big(header,45)==0x43);
        byte[] table=new byte[Big(header,41)];
        Expand(Read(input,Big(header,37)),table,0,table.Length,3);
        return table;
    }
    // The original bundle uses a 64-byte UnityFS header and inline block table.
    public static byte[] Source(Stream stream,bool bundle,Stream map) {
        var input=new BinaryReader(stream);
        if(!bundle) return Read(input,checked((int)stream.Length));
        byte[] table=Table(input);
        int blocks=Big(table,16), total=0;
        Require(blocks==19516);
        byte[] modes=Read(new BinaryReader(map),blocks);
        for(int k=0;k<blocks;k++){
            Require(modes[k]<=1);
            total=checked(total+Big(table,20+k*10+4*modes[k]));
        }
        byte[] result=new byte[total]; int p=0;
        for(int k=0;k<blocks;k++){
            int j=20+k*10,n=Big(table,j+4*modes[k]);
            Expand(Read(input,Big(table,j+4)),result,p,n,modes[k]==1?0:table[j+9]&63);
            p+=n;
        }
        Require(stream.Position==stream.Length);
        return result;
    }
    // VIV1 gzip stream. Positive length copies from source, negative inserts literal bytes.
    public static void Apply(byte[] source,Stream patch,Stream output,int expected) {
        using(var r=new BinaryReader(new GZipStream(patch,CompressionMode.Decompress,true))) {
            Require(r.ReadInt32()==0x31564956 && r.ReadInt32()==expected);
            int remaining=expected;
            while(remaining>0) {
                int len=r.ReadInt32();
                Require(len!=0 && len>=-remaining && len<=remaining);
                if(len>0){
                    int pos=r.ReadInt32();
                    Require(pos>=0 && pos<=source.Length-len);
                    output.Write(source,pos,len);
                } else {
                    len=-len; Require(len<=1048576);
                    output.Write(Read(r,len),0,len);
                }
                remaining-=len;
            }
            Require(r.BaseStream.ReadByte()==-1);
        }
    }
}


