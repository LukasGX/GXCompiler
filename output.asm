section .data
    a db 1
	b db 0

section .rodata
    

section .text
global _start
extern PrintInt
extern PrintDec
extern PrintBool
extern PrintPrefix
extern CompareStrings

_start:
    movzx rdi, byte [rel b]
	call PrintBool
	mov rax, [rel a]
	mov qword [rel b], rax
	movzx rdi, byte [rel b]
	call PrintBool
	mov eax, 60
	xor edi, edi
	syscall

