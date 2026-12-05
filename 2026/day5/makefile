PROG=day5
run: ${PROG}.exe
	mono ${PROG}.exe

${PROG}.exe: ${PROG}.cs
	-rm ${PROG}.exe
	mcs ${PROG}.cs 2>&1|sed s'/cs./cs:/;s/,/:/;s/.: /:/'
	test -e ${PROG}.exe
