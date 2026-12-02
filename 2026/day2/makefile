run: program.exe
	mono program.exe

program.exe: program.cs
	mcs program.cs 2>&1|sed s'/cs./cs:/;s/,/:/'
