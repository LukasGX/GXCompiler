section .data
    bool_0 db 0

section .rodata
    

section .text
global _start
extern PrintInt
extern PrintDec
extern PrintBool

_start:
    movzx rdi, byte [rel bool_0]
	call PrintBool

    mov eax, 60
    xor edi, edi
    syscall