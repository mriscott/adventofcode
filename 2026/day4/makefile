PROG=day4
run: ${PROG}.exe
	mono ${PROG}.exe

${PROG}.exe: ${PROG}.cs
	-rm ${PROG}.exe
	mcs ${PROG}.cs 2>&1|sed s'/cs./cs:/;s/,/:/'
	test -e ${PROG}.exe
