section .data
    a dq -2

section .rodata
    num_0 dq 1.5
	num_1 dq 10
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
    movsd xmm0, [rel num_0]
	mov rax, [rel num_1]
	cvtsi2sd xmm1, rax
	ucomisd xmm0, xmm1
	jb .if_2_o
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