using System;
namespace SayiTahmin {
  class Program {
    static void Main() {
      Random r=new Random();
      int h=r.Next(1,101),t=0,s=0;
      Console.WriteLine("1-100 arasi sayi tuttum.");
      while(t!=h){
        Console.Write("Tahmin: ");
        string g=Console.ReadLine();
        if(int.TryParse(g,out t)){
          s++;
          if(t<h)Console.WriteLine("Buyuk!");
          else if(t>h)Console.WriteLine("Kucuk!");
          else Console.WriteLine("Buldun!");
        }}}}}
