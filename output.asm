section .data
    a dq 1.0
	dec_1 dq 0.0
	dec_4 dq 0.5
	dec_7 dq 1.0

section .rodata
    lit_3 db "a", 10
	len_lit_3 equ $ - lit_3
	lit_6 db "b", 10
	len_lit_6 equ $ - lit_6
	lit_9 db "c", 10
	len_lit_9 equ $ - lit_9
	lit_11 db "zzz", 10
	len_lit_11 equ $ - lit_11

section .text
global _start
extern PrintInt
extern PrintDec
extern PrintBool
extern PrintPrefix
extern CompareStrings

_start:
    movsd xmm0, [rel a]
	movsd xmm1, [rel dec_1]
	ucomisd xmm0, xmm1
	je .cs_2_o
	movsd xmm0, [rel a]
	movsd xmm1, [rel dec_4]
	ucomisd xmm0, xmm1
	je .cs_5_o
	movsd xmm0, [rel a]
	movsd xmm1, [rel dec_7]
	ucomisd xmm0, xmm1
	je .cs_8_o
	jmp .df_10_o

.cs_2_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_3
    mov rdx, len_lit_3
    syscall
    jmp .cnt_0_o
.cs_5_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_6
    mov rdx, len_lit_6
    syscall
    jmp .cnt_0_o
.cs_8_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_9
    mov rdx, len_lit_9
    syscall
    jmp .cnt_0_o
.df_10_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_11
    mov rdx, len_lit_11
    syscall
    jmp .cnt_0_o
.cnt_0_o:
    mov eax, 60
    xor edi, edi
    syscall