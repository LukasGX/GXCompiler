section .data
    a dq 10.0

section .rodata
    td_0 dq 3.5

section .text
global _start
extern PrintInt
extern PrintDec
extern PrintBool
extern PrintPrefix
extern CompareStrings

_start:
    movsd xmm0, [rel a]
	divsd xmm0, [rel td_0]
	movsd [rel a], xmm0
	movsd xmm0, [rel a]
	call PrintDec
	mov eax, 60
	xor edi, edi
	syscall

