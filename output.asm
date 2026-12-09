section .data
    bool_1 db 1

section .rodata
    shl_0 db "[!] "
	len_shl_0 equ $ - shl_0

section .text
global _start
extern PrintInt
extern PrintDec
extern PrintBool

_start:
    mov rax, 1
	mov rdi, 1
	mov rsi, shl_0
	mov rdx, len_shl_0
	syscall
	movzx rdi, byte [rel bool_1]
	call PrintBool

    mov eax, 60
    xor edi, edi
    syscall