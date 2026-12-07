using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using MHub;
const string password="synthetic-test-password";
byte[] payload=Encoding.UTF8.GetBytes("synthetic VIN and SSH credential fixture");
byte[] Make(){using var s=new MemoryStream();VaultArchive.Export(s,payload,password);return s.ToArray();}
byte[] Read(byte[] zip,string pass){using var s=new MemoryStream(zip);return VaultArchive.Import(s,pass);}
void Reject(Action a){try{a();}catch(CryptographicException){return;}catch(InvalidDataException){return;}throw new Exception("Invalid archive accepted");}
var first=Make();var second=Make();
if(!Read(first,password).SequenceEqual(payload))throw new Exception("Roundtrip failed");
if(first.SequenceEqual(second))throw new Exception("Randomization failed");
Reject(()=>Read(first,"wrong-test-password"));
using var modified=new MemoryStream();
using(var source=new ZipArchive(new MemoryStream(first),ZipArchiveMode.Read))
using(var target=new ZipArchive(modified,ZipArchiveMode.Create,true)){
 using var raw=new MemoryStream();using(var input=source.Entries[0].Open())input.CopyTo(raw);
 var bytes=raw.ToArray();bytes[^1]^=1;using var output=target.CreateEntry("vault.bin").Open();output.Write(bytes);
}
Reject(()=>Read(modified.ToArray(),password));
Reject(()=>Read(new byte[]{1,2,3},password));
Console.WriteLine("PASS: roundtrip, randomization, wrong password, tampered ciphertext, invalid ZIP");
