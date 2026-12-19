section .data
    a dq 1, 0, 0

section .rodata
    

section .text
global _start
extern PrintInt
extern PrintDec
extern PrintBool
extern PrintPrefix
extern CompareStrings
extern PowInt
extern PowDec

_start:
    mov eax, 60
	xor edi, edi
	syscall

