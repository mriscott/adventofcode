using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
class Day1{
	static void Main(String [] args){
		Console.WriteLine("Test");
		Doit("test");
		Console.WriteLine("Test");
		Doit("input");
	}

	static void Doit(string f){
		Dictionary<long,long> dict=new Dictionary<long,long>();
		using (StreamReader sr=File.OpenText(f)){
			string s;
			while ((s=sr.ReadLine())!=null){
				long i = Int64.Parse(s);
				long v=0;
				
				if(dict.ContainsKey(i)){
					v=dict[i];
				}		
				v++;
				dict[i]=v;
			}
		}
		var sorted = from entry in dict orderby entry.Value select entry;
		long x=0;
		long pt1=1;
		foreach(KeyValuePair<long,long> pair in sorted.Reverse()){
			pt1=pt1*pair.Key;
			x++;
			if(x==3) break;
		}
		long pt2=1;
		x=0;
		foreach(KeyValuePair<long,long> pair in sorted){
			pt2=pt2*pair.Key;
			x++;
			if(x==3) break;
		}
		Console.WriteLine("Part1:"+pt1);
		Console.WriteLine("Part2:"+pt2);
	}
}
