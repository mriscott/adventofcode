import fileinput

pt1=0
pt2=0
beams=[]
lastline=[]
grid=[]

for line in fileinput.input():
	line=line.rstrip()
	col=0
	for x in line:
		if(col>=len(beams)):
			beams.append(x)
		if(x=="S"):
			beams[col]="|"
			continue

		if(len(lastline)>0):
			if (lastline[col]=="|"):
				if(x=="^"):
					pt1=pt1+1
					if(col>0):
						beams[col-1]="|"
					if(col<(len(beams)-1)):
						beams[col+1]="|"
					beams[col]="^"
				else:
					beams[col]="|"
		col=col+1
	lastline=beams
	#print (beams)



print (f"Part 1: {pt1}")
print (f"Part 2: {pt2}")
