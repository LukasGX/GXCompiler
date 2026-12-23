#!/bin/bash
set -e
nasm -f elf64 output.asm -o output.o
nasm -f elf64 runtime.asm -o runtime.o
ld output.o runtime.o -o program
./program