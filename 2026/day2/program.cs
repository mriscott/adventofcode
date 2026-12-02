using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;

class program{

	public char[] Program{get;set;}
	private int pos;
	private static string waypoints="roygbv";
	
	static void Main(String [] args){
		string input="roggyrgyoyvyyrvyrgovrrvrgorgvrrygroyyorvgryggvrygoryoyygovrorvrvgrorgygyrvryoroorryryrgrrorvrrgrgrrvrrvgvggryoyoyvyrvrrroyrrgvorvyrrvgyggroggrrrrgyrgvgvvgvrrvrgryoogrvrrryvvgyrryorrvygrrrrrrryrorrgvoyoyyygvrrrgoyyrrrgygvoogyrvrrrygrgrooovogrryrggrvvrygygvrgrggggryrrrorygvyyrrgrrrgvyyoryvorvrgryrrrryyvrorrggryyyvrrrgovyvoogvgyorroyrvyyyvgyygorryoygrogrrrvgrvgvygovyygrvrrrrvgyyvgooryrrrryyroyorrrooogyyrrgogyvgygvoogrrvoygvvyrgvoororrvgroooovgoogrroggvvroryyyoyoyvyvvyrrvyggvoygyygoygvryyyvgyvrrgyggrryovryvyrrrrrorvrgrggvgyygogyrovrvogrvorgryrrvvgvgrvygrgyrrrvroyvovoggrgvrvrrgryrryrrggggrgvrgvyyogoygrrrygoryrvyrrryorrrrovgvrrryrorvgyygrvvggyvvygyvyyyggrvryyoorrrgvryrrvgrgvgyoryoryrogvrvyorgoggryoryrryyvrggrygvygooryggogyyggygggrrrrrvyrrgrgorgyvoryrrgrorooogrgvyrgyorvvgyoogrorrryrovogoovoogyggrgvgyygvrrvgrooygrggoovvyvrrgorrgorgryrygrrgvryrvrvrrvvrgvyrrorrorvgroorgryrrrrgvgygrrgoyggooryyrgggyoorovrygrrovgrygyoyo";
		TestPart1("obbvb",16);
		TestPart1("vbgyor",30);
		TestPart1("vvvvvv",35);
		var part1=new program(input);
		Console.WriteLine("Part1:"+part1.Part1());

		TestPart2("rybryb",32);
		TestPart2("groovyyoyo",55);
		TestPart2("vrvbvg",33);
		TestPart2("roygbvroygbvroygbv",103);
		var part2=new program(input);
		Console.WriteLine("Part2:"+part2.Part2());
		
	}

	static void TestPart1(string prog, int exp){
		var test1=new program(prog);
		var got=test1.Part1();
		if(got!=exp){
			Console.WriteLine("Expected:"+exp);
			throw new Exception("Fail");
		}
		
	}

static void TestPart2(string prog, int exp){
		var test2=new program(prog);
		
		var got=test2.Part2();
		if(got!=exp){
			Console.WriteLine("Got:"+got);
			Console.WriteLine("Expected:"+exp);
			throw new Exception("Fail");
		}
		
	}
	

	public program(string prog){
		Program=prog.ToCharArray();
	}
	
	public int Part1(){
		pos=0;
		int travel=0;
		for(int p=0;p<Program.Length;p++){
			travel+=Goto(Program[p]);
		}
		return travel;
	}

	public int Part2(){
		pos=0;
		int travel=0;
		// need to do the right no of instructions
		for(int p=0;p<Program.Length;p++){
			char instruction=GetBest();
			travel+=Goto(instruction);
		}
		return travel;
	}

	char GetBest(){
		var bestscore=-1;
		var bestch='x';
		var savepos=pos;
		foreach(char c in waypoints){
			pos=savepos;
			var score=Goto(c);
			if(score<=bestscore){
				continue;
			}
			// now check this exists in Program
			var isok=false;
			foreach (char cc in Program){
				if(cc==c){
					isok=true;
					break;
				}
			}
			if(!isok){

				score=-1;
			}
			if(score>bestscore){
				bestch=c;
				bestscore=score;
			}			
		}
		pos=savepos;
		if(bestscore==-1) throw new Exception("No best found");
		var rep=false;
		for(int x=0;x<Program.Length;x++){
			if(Program[x]==bestch){
				Program[x]='x';
				rep=true;
				break;
			}
		}
		if(rep==false){
			throw new Exception("Couldnt find "+bestch+ " in program "+new string(Program));
		}
		return bestch;
	}
 

	int Goto(char wp){
		int inc=0;
		do{
			inc++;
			pos++;
			if(pos==6) pos=0;
		}while (waypoints[pos]!=wp);
		return inc;
	}
		

 

 
}
