section .data
    rp_i_0 dq 0
	i dq 0

section .rodata
    rp_c_0 dq 3
	lit_2 db "Hello", 10
	len_lit_2 equ $ - lit_2
	lit_3 db "WORLD", 10
	len_lit_3 equ $ - lit_3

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
    cmp qword [rel rp_c_0], 0
	jg .rp_0_o
	jmp .cnt_1_o

.rp_0_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_2
    mov rdx, len_lit_2
    syscall
    inc qword [rel rp_i_0]
    mov rax, [rel rp_i_0]
    mov [rel i], rax
    mov rax, [rel rp_c_0]
    cmp rax, [rel rp_i_0]
    jg .rp_0_o
    jmp .cnt_1_o
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_3
    mov rdx, len_lit_3
    syscall
    inc qword [rel rp_i_0]
    mov rax, [rel rp_i_0]
    mov [rel i], rax
    mov rax, [rel rp_c_0]
    cmp rax, [rel rp_i_0]
    jg .rp_0_o
    jmp .cnt_1_o
.cnt_1_o:
    mov eax, 60
    xor edi, edi
    syscall