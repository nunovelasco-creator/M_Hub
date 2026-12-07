using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
namespace MHub;
public partial class MainWindow : Window
{
 readonly string data=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"M_Hub");
 readonly HttpClient http=new(){Timeout=TimeSpan.FromSeconds(25)};
 record Vehicle(string Name,string Host,string User,string Platform,string Key);
 record Release(string Label,string Url);
 public MainWindow(){InitializeComponent();Directory.CreateDirectory(data);http.DefaultRequestHeaders.UserAgent.ParseAdd("M-Hub/0.1.0");try{var p=Path.Combine(data,"profile.json");if(File.Exists(p)&&JsonSerializer.Deserialize<Vehicle>(File.ReadAllText(p)) is {} v){Profile.Text=v.Name;Host.Text=v.Host;User.Text=v.User;Key.Text=v.Key;Platform.SelectedIndex=v.Platform=="ID7"?0:v.Platform=="ID8"?1:2;}}catch(Exception e){Write(e.Message);}}
 void Write(string s){Log.AppendText($"[{DateTime.Now:HH:mm:ss}] {s}\n");Log.ScrollToEnd();}
 static Process Start(string exe,params string[] args){var p=new ProcessStartInfo(exe){UseShellExecute=false};foreach(var a in args)p.ArgumentList.Add(a);return Process.Start(p)??throw new InvalidOperationException("Falha ao iniciar processo");}
 static string OpenSsh(string exe)=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"OpenSSH",exe);
 async void Generate(object sender,RoutedEventArgs e){try{var dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".ssh");Directory.CreateDirectory(dir);var key=Path.Combine(dir,"m_hub_"+Guid.NewGuid().ToString("N"));Write("Introduza uma frase-passe forte na consola ssh-keygen.");using var p=Start(OpenSsh("ssh-keygen.exe"),"-t","ed25519","-f",key,"-C","M_Hub");await p.WaitForExitAsync();if(p.ExitCode==0&&File.Exists(key)){Key.Text=key;Write("Chave criada. Pública: "+key+".pub");}else Write("Geração não concluída.");}catch(Exception ex){Write(ex.Message);}}
 void Import(object sender,RoutedEventArgs e){var d=new OpenFileDialog{Title="Selecionar chave privada OpenSSH",CheckFileExists=true};if(d.ShowDialog()==true){Key.Text=d.FileName;Write("Referência à chave selecionada; ficheiro não copiado.");}}
 Vehicle Current()=>new(Profile.Text.Trim(),Host.Text.Trim(),User.Text.Trim(),(Platform.SelectedItem as ComboBoxItem)?.Content?.ToString()??"Desconhecida",Key.Text);
 void Save(object sender,RoutedEventArgs e){try{File.WriteAllText(Path.Combine(data,"profile.json"),JsonSerializer.Serialize(Current(),new JsonSerializerOptions{WriteIndented=true}));Write("Perfil guardado (sem conteúdo da chave privada).");}catch(Exception ex){Write(ex.Message);}}
 void Connect(object sender,RoutedEventArgs e){try{var v=Current();if(!Regex.IsMatch(v.Host,@"^[A-Za-z0-9][A-Za-z0-9.:-]*$")||!Regex.IsMatch(v.User,@"^[A-Za-z0-9_][A-Za-z0-9_.-]*$")||!File.Exists(v.Key))throw new InvalidOperationException("Verifique endereço, utilizador e chave.");Start(OpenSsh("ssh.exe"),"-o","StrictHostKeyChecking=ask","-o","IdentitiesOnly=yes","-i",v.Key,"-l",v.User,"--",v.Host);Write("Sessão iniciada; confirme a fingerprint por um canal independente.");}catch(Exception ex){Write(ex.Message);}}
 async void Fetch(object sender,RoutedEventArgs e){try{var r=Repo.Text.Trim();if(!Regex.IsMatch(r,@"^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$"))throw new InvalidOperationException("Formato proprietário/nome inválido.");using var response=await http.GetAsync("https://api.github.com/repos/"+r+"/releases?per_page=30");response.EnsureSuccessStatusCode();using var doc=JsonDocument.Parse(await response.Content.ReadAsStringAsync());var list=new List<Release>();foreach(var x in doc.RootElement.EnumerateArray()){var tag=x.GetProperty("tag_name").GetString()??"?";var url=x.GetProperty("html_url").GetString()??"";if(Uri.TryCreate(url,UriKind.Absolute,out var u)&&u.Scheme=="https"&&u.Host=="github.com")list.Add(new(tag+(x.GetProperty("prerelease").GetBoolean()?" [pré-release]":""),url));}Releases.ItemsSource=list;Write($"{list.Count} releases encontradas.");}catch(Exception ex){Write(ex.Message);}}
 void OpenRelease(object sender,RoutedEventArgs e){try{if(Releases.SelectedItem is Release r)Process.Start(new ProcessStartInfo(r.Url){UseShellExecute=true});}catch(Exception ex){Write(ex.Message);}}

 record Backup(string Vin,Vehicle Profile,string Password,string KeyPassphrase,string PrivateKey,string PublicKey,string Repository);
 void ExportVault(object sender,RoutedEventArgs e){byte[]? payload=null;try{
 var vin=Vin.Text.Trim().ToUpperInvariant();if(!Regex.IsMatch(vin,@"^[A-HJ-NPR-Z0-9]{17}$"))throw new InvalidOperationException("VIN inválido.");
 var v=Current();var key=File.Exists(v.Key)?File.ReadAllText(v.Key):"";var pub=File.Exists(v.Key+".pub")?File.ReadAllText(v.Key+".pub"):"";
 var b=new Backup(vin,v with {Key=""},SshPassword.Password,KeyPassword.Password,key,pub,Repo.Text);
 var name=Regex.Replace(v.Name,@"[^A-Za-z0-9_-]","_");var d=new SaveFileDialog{Filter="Backup ZIP|*.zip",FileName=$"M_Hub_{vin}_{name}_{DateTime.Now:yyyyMMdd_HHmmss}.zip"};
 if(d.ShowDialog()!=true)return;payload=JsonSerializer.SerializeToUtf8Bytes(b);
 using var memory=new MemoryStream();VaultArchive.Export(memory,payload,MasterPassword.Password);File.WriteAllBytes(d.FileName,memory.ToArray());Write("Backup encriptado criado.");
 }catch(Exception ex){Write(ex.Message);}finally{if(payload!=null)System.Security.Cryptography.CryptographicOperations.ZeroMemory(payload);MasterPassword.Clear();}}
 void ImportVault(object sender,RoutedEventArgs e){byte[]? payload=null;try{
 var d=new OpenFileDialog{Filter="Backup ZIP|*.zip"};if(d.ShowDialog()!=true)return;
 using var stream=File.OpenRead(d.FileName);payload=VaultArchive.Import(stream,MasterPassword.Password);
 var b=JsonSerializer.Deserialize<Backup>(payload)??throw new InvalidDataException("Backup inválido.");
 if(!Regex.IsMatch(b.Vin,@"^[A-HJ-NPR-Z0-9]{17}$"))throw new InvalidDataException("VIN inválido.");
 Vin.Text=b.Vin;Profile.Text=b.Profile.Name;Host.Text=b.Profile.Host;User.Text=b.Profile.User;Platform.SelectedIndex=b.Profile.Platform=="ID7"?0:b.Profile.Platform=="ID8"?1:2;Key.Clear();SshPassword.Password=b.Password;KeyPassword.Password=b.KeyPassphrase;Repo.Text=b.Repository;
 Restored.Text="Perfil e credenciais recuperados. A exportação da chave privada ainda não está disponível.";Write("Backup autenticado e perfil recuperado.");
 }catch(Exception){Write("Não foi possível recuperar o backup: password, formato ou integridade inválidos.");}finally{if(payload!=null)System.Security.Cryptography.CryptographicOperations.ZeroMemory(payload);MasterPassword.Clear();}}

}