#!/bin/sh
# Builds with Mono on Linux. On Windows, use build.bat. "./build.sh test" also runs the tests.
cd "$(dirname "$0")" && mkdir -p bin
mcs -langversion:5 -target:winexe -main:PebbleQuiz.Program -out:bin/PebbleQuizGarden.exe @files.rsp || exit 1
if [ "$1" = test ]; then mcs -langversion:5 -target:exe -main:PebbleQuiz.Tests -out:bin/Tests.exe @files.rsp tests/Tests.cs && mono bin/Tests.exe $2; fi
