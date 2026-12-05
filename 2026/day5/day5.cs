using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;

class Day5{

	int pt1;
	int pt2;
	ArrayList buttons;
	bool [] allvals;
	
	static void Main(String [] args){
		Console.WriteLine("test");
		var t = new Day5("[9] [*9] [/2] [1->9] [oct] [bksp]");
		t.CalcPart1();
		t.CalcPart2();

		Console.WriteLine("Part1:"+t.pt1);
		Console.WriteLine("Part2:"+t.pt2);

		Console.WriteLine("real");
		var i = new Day5("[*5] [6] [0->9] [/3] [1->9] [bksp] [oct] [*6] [7]");
		i.CalcPart1();
		i.CalcPart2();
		Console.WriteLine("Part1:"+i.pt1);
		Console.WriteLine("Part2:"+i.pt2);


	}

	public Day5(string inp){
		buttons=new ArrayList();
		for(int x=0;x<inp.Length;x++){
			if(inp[x]=='['){
				string but=inp.Substring(x+1,inp.Substring(x).IndexOf(']')-1);
				buttons.Add(new Button(but));
			}
		}
	}

	public void CalcPart1(){
		pt1=0;
		Dictionary <string,int> vals=new Dictionary<string,int>();
		for(int x=0;x<buttons.Count;x++){
			for(int y=0;y<buttons.Count;y++){
				for(int z=0;z<buttons.Count;z++){
					int val=0;
					val=GetButton(x).DoConvert(val);
					val=GetButton(y).DoConvert(val);
					val=GetButton(z).DoConvert(val);
					string s=""+val;
					vals[s]=val;
					
				}
			}
		}
		int sum=0;
		foreach (int val in vals.Values){
			sum=sum+val;
		}
		pt1=sum;
	}

	void CalcPart2(){
		allvals=new bool[10000];
		Recurse(0);
		pt2=0;
		for(int x=0;x<10000;x++){
			if(allvals[x]){
				pt2+=x;
			}
		}
	}

	void Recurse(int inp){
		for(int z=0;z<buttons.Count;z++){
			var val=GetButton(z).DoConvert(inp);
			if(val>9999) continue;
			if(!allvals[val]){
				allvals[val]=true;
				Recurse(val);
			}
		}

	}


	Button GetButton(int x){
		return (Button)buttons[x];
	}
}

class Button
{
	enum Operation{
		Set,
		Mult,
		Div,
		Rep,
		Oct,
		Bksp
	}
	Operation op;
	int num;
	string name;
	string search;
	string rep;

	public Button(string n){
		name=n;
		switch(name[0]){
		case '*':
			op=Operation.Mult;
			num=Int32.Parse(name.Substring(1));
			break;
		case '/':
			op=Operation.Div;
			num=Int32.Parse(name.Substring(1));
			break;
		case 'o':
			op=Operation.Oct;
			break;
		case 'b':
			op=Operation.Bksp;
			num=num/10;
			break;
		default:
			int split=name.IndexOf("->");
			if(split!=-1){
				op=Operation.Rep;
				search=name.Substring(0,split);
				rep=name.Substring(split+2);
			}else{
				op=Operation.Set;
				num=Int32.Parse(name);
			}
			break;
			
		}
	}
	public override string ToString(){
		return "Button:"+name+":"+op.ToString();
	}


	public int DoConvert(int inp){
		
		switch(op){
		case Operation.Mult:
			return inp*num;
		case Operation.Div:
			return inp/num;
		case Operation.Set:
			return inp*10+num;
		case Operation.Rep:
			string str=""+inp;;
			str=str.Replace(search,rep);
			return Int32.Parse(str);
		case Operation.Oct:
			string answer="";
			while(true){
				int rem=inp%8;
				answer=""+rem+answer;
				inp=inp-rem;
				if(inp==0) break;
				inp=inp/8;
			}
		 
			
			
			return Int32.Parse(answer);
		case Operation.Bksp:
			return (inp/10);
		}
		throw new Exception("Unknown operation");
		return 0;
													 
	}

}
