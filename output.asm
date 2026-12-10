section .data
    a db "abc", 10
	len_a equ $ - a

section .rodata
    lit_0 db "", 10
	len_lit_0 equ $ - lit_0
	lit_1 db "", 10
	len_lit_1 equ $ - lit_1
	lit_3 db "ISTRUE", 10
	len_lit_3 equ $ - lit_3
	lit_6 db "ISFALSE", 10
	len_lit_6 equ $ - lit_6

section .text
global _start
extern PrintInt
extern PrintDec
extern PrintBool
extern PrintPrefix
extern CompareStrings

_start:
    lea rsi, [rel lit_0]
	lea rdi, [rel lit_1]
	mov rcx, len_lit_0
	mov rdx, len_lit_1
	call CompareStrings
	cmp rax, 1
	je .if_2_o
	jmp .else_5_o
	jmp .cnt_4_o

.if_2_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_3
    mov rdx, len_lit_3
    syscall
    jmp .cnt_4_o
.else_5_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_6
    mov rdx, len_lit_6
    syscall
    jmp .cnt_4_o
.cnt_4_o:
    mov eax, 60
    xor edi, edi
    syscall