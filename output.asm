section .data
    a db 1

section .rodata
    lit_1 db "ISTRUE", 10
	len_lit_1 equ $ - lit_1
	lit_4 db "ISFALSE", 10
	len_lit_4 equ $ - lit_4

section .text
global _start
extern PrintInt
extern PrintDec
extern PrintBool
extern PrintPrefix
extern CompareStrings

_start:
    movzx eax, byte [rel a]
	cmp eax, 0
	je .if_0_o
	jmp .else_3_o
	jmp .cnt_2_o

.if_0_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_1
    mov rdx, len_lit_1
    syscall
    jmp .cnt_2_o
.else_3_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_4
    mov rdx, len_lit_4
    syscall
    jmp .cnt_2_o
.cnt_2_o:
    mov eax, 60
    xor edi, edi
    syscall