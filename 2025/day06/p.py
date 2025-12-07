import fileinput
import pprint
pt1=0
pt2=0

arr=[]
lefts=[]

leftrow=[]
lastrow=[]
for line in fileinput.input():
	sp=True
	c=0
	for i in range(len(line)):
		if(sp and line[i]!=" ")	:
			if(lastrow==[]):
				leftrow.append(i)
				lefts.append(True)
			else:
				if(c<len(lastrow) and lastrow[c]!=i):
					lefts[c]=False
			c=c+1
			sp=False
			continue
		if(line[i]==" "):
			sp=True
	
	lastrow=leftrow				
				
	line=line.rstrip()
	row=[]
	a=line.split(" ")
	pprint.pp(a)
	for x in a:
		x=x.strip()
		if(len(x)!=0):
			row.append(x)
	arr.append(row)	
print(lefts)
n=len(arr)-1
for x in range(len(arr[0])):
	tot=0
	mult=(arr[n][x]=="*")
	if(mult):
		tot=1
	tot2=tot
	nod=0
	for y in range(n):
		l=len((arr[y][x]))
		if(l>nod):
			nod=l
		if(mult):
			tot=tot*int(arr[y][x])
		else:
			tot=tot+int(arr[y][x])
	pt1=pt1+tot

	#pt2
	#pad zeros
	for y in range(n):
		while(len(arr[y][x])<nod):
			if(lefts[x]):
				arr[y][x]=arr[y][x]+" "
			else:
				arr[y][x]=" "+arr[y][x]
	for c in range(nod):
		num=""
		for y in range(n):
			e=arr[y][x][c]
			if(e!=" "):
				num=num+e
		if(mult):
			tot2=tot2*int(num)
		else:
			tot2=tot2+int(num)
	print(f"{tot2} {mult}")
	pt2=pt2+tot2

print (f"Part 1: {pt1}")
print (f"Part 2: {pt2}")
