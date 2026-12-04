using System;
using System.Linq;
using System.Collections;
using System.IO;
class Day4{

	int pt1;
	int pt2;
	
	static void Main(String [] args){
		var t = new Day4("test");
		Console.WriteLine("Test 1 : "+t.pt1);
		t=new Day4("test2");
		Console.WriteLine("Test 2 : "+t.pt2);
		var i = new Day4("input");
		Console.WriteLine("answer 1 : "+i.pt1);
		Console.WriteLine("answer 2 : "+i.pt2);

	}

	public Day4(string s){
		ReadFile(s);
	}

    
	void ReadFile(string f){
		pt1=0;
		string concat="";
		using (StreamReader sr=File.OpenText(f)){
			string s;
			while ((s=sr.ReadLine())!=null){				
				//Console.WriteLine("string:"+s);
				concat=concat+s;
				//Console.WriteLine(concat);

				var r=GetMinRepeat(s);
				//Console.WriteLine("min repeat:"+r);
				pt1=pt1+r;
			}
		}
		pt2=GetMinRepeat(concat);
	}

	int GetMinRepeat(string s){
		string cols="";
		for (int x=1;x<=s.Length;x++){
			var rep=GetRepeat(s,x);
			if(rep>0) return rep;
		}
		throw new Exception("Couldn't get repeat for "+s);
		return -1;
	}


	int GetRepeat(string s, int len){
		char [] pattern = new char[len];
		for(int x=0;x<len;x++){
			pattern[x]=s[x];
		}
		for(int x=len;x<s.Length;x+=len){
			for(int y=0;y<pattern.Length;y++){
				if((x+y)>=s.Length){
					break;
				}
				if(pattern[y]=='?') {
					pattern[y]=s[x+y];
					//Console.WriteLine("Try pattern:"+new string(pattern));
				}
				if(s[x+y]!='?' && pattern[y]!=s[x+y]){
					//Console.WriteLine("Pattern fail:"+new string(pattern)+" - "+pattern[y]+"!="+s[x+y]);
					return 0;
				}
			}
		}
		//Console.WriteLine("Repeat:"+new string(pattern));
		return len;															
		
	}

}
