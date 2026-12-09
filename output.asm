section .data
    

section .rodata
    lit_0 db "Hello World", 10
	len_lit_0 equ $ - lit_0
	num_1 dq 42
	num_2 dq 4.2
	bool_3 db 1

section .text
global _start
extern PrintInt
extern PrintDec
extern PrintBool
extern PrintPrefix

_start:
    call PrintPrefix
	mov rax, 1
	mov rdi, 1
	mov rsi, lit_0
	mov rdx, len_lit_0
	syscall
	call PrintPrefix
	mov rdi, [rel num_1]
	call PrintInt
	call PrintPrefix
	movsd xmm0, [rel num_2]
	call PrintDec
	call PrintPrefix
	movzx rdi, byte [rel bool_3]
	call PrintBool

    mov eax, 60
    xor edi, edi
    syscall