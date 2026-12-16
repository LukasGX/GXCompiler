section .data
    a dq 2.0

section .rodata
    td_0 dq 9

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
    movsd xmm0, [rel a]
	mov rdi, [rel td_0]
	call PowDec
	movsd [rel a], xmm0
	movsd xmm0, [rel a]
	call PrintDec
	mov eax, 60
	xor edi, edi
	syscall

