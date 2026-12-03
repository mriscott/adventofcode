using System;
using System.Linq;
using System.Collections;
using System.IO;
class Day3{
	ArrayList field;
	int maxX=0;
	int maxY=0;
	int pt2;
    
	static void Main(String [] args){
		Console.WriteLine("Part 1:");
		test1("test",5);
		test1("test1",30);
		test1("test2",2);
		var i = new Day3("input");
		Console.WriteLine("test1 : "+i.CountSquares());

		test2("test21",1);
		test2("test22",5);
		test2("test23",196);
		Console.WriteLine("Part 2:"+i.pt2);
	}

	public Day3(string s){
		ReadFile(s);
	}

	static void test2(string filename, int count){
		var d = new Day3(filename);
		d.CountSquares();
		if(d.pt2!=count){
	    throw new Exception ("Expected "+count+", got "+d.pt2);
		}
	}
	static void test1(string filename, int count){
		var got=new Day3(filename).CountSquares();
		if(got!=count){
	    throw new Exception ("Expected "+count+", got "+got);
		}
	}
    
	void ReadFile(string f){
		field=new ArrayList();
		using (StreamReader sr=File.OpenText(f)){
			string s;
			while ((s=sr.ReadLine())!=null){
				field.Add(s);
				if(maxX==0) maxX=s.Length;
			}
		}
		maxY=field.Count;
	}



	int CountSquares(){
		int sq=0;
		pt2=0;
		for (int y=0;y<maxY;y++){
	    for (int x=0;x<maxX;x++){
				if(GetChar(x,y)=='#'){
					var squares=CountSquaresAt(x,y);
					var offsetsquares=CountOffsetSquaresAt(x,y);
					sq=sq+squares;
					pt2=pt2+squares;
					pt2=pt2+offsetsquares;
					
				}
	    }
		}
		return sq;
	}
	
	int CountSquaresAt(int x, int y){
		int sq=0;
		for(int xx=x+1;xx<maxX;xx++){
	    var yy=y+xx-x;
	    if(GetChar(xx,y)=='#' && GetChar(xx,yy)=='#' && GetChar(x,yy)=='#'){
				sq++;
	    }
	    
		}
		return sq;
	}
	
	int CountOffsetSquaresAt(int x, int y){
		int sq=0;
		for(int xx=x+1;xx<maxX;xx++){
			for(int yy=y+1;yy<maxY;yy++){
				var yoff=yy-y;
				var xoff=xx-x;
				if(GetChar(xx,yy)=='#' && GetChar(xx-yoff,yy+xoff)=='#' && GetChar(x-yoff,y+xoff)=='#'){
					sq++;
				}
			}
	    
		}
		return sq;
	}
	

    
    
	
	char GetChar(int x, int y){
		if(x>=maxX || y>=maxY) return ' ';
		if(x<0 || y<0) return ' ';
		string str=(string)field[y];
		
		return str[x];
	}
}
