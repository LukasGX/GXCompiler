section .data
    i dq 0
	abc dq 1, 0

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
    call PrintPrefix
	mov rcx, [rel i]
	lea rbx, [rel abc]
	movzx rdi, byte [rbx + rcx*8]
	call PrintBool
	mov eax, 60
	xor edi, edi
	syscall

