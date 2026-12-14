section .data
    rp_i_0 dq 0
	j dq 0

section .rodata
    rp_c_0 dq 3

section .text
global _start
extern PrintInt
extern PrintDec
extern PrintBool
extern PrintPrefix
extern CompareStrings

_start:
    cmp qword [rel rp_c_0], 0
	jg .rp_0_o
	jmp .cnt_1_o

.rp_0_o:
    mov rdi, [rel j]
    call PrintInt
    inc qword [rel rp_i_0]
    mov rax, [rel rp_i_0]
    mov [rel j], rax
    mov rax, [rel rp_c_0]
    cmp rax, [rel rp_i_0]
    jg .rp_0_o
    jmp .cnt_1_o
.cnt_1_o:
    mov eax, 60
    xor edi, edi
    syscall