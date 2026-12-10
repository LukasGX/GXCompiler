section .data
    

section .rodata
    lit_0 db "Hello World", 10
	len_lit_0 equ $ - lit_0
	num_1 dq 42
	num_2 dq 4.2
	bool_3 db 0
	lit_5 db "ISTRUE", 10
	len_lit_5 equ $ - lit_5
	bool_7 db 1
	lit_9 db "ISTTRUE", 10
	len_lit_9 equ $ - lit_9
	bool_10 db 1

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
	movzx eax, byte [rel bool_3]
	cmp eax, 0
	jg .if_4_o
	movzx eax, byte [rel bool_7]
	cmp eax, 0
	jg .eif_8_o
	jmp .cnt_6_o

.if_4_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_5
    mov rdx, len_lit_5
    syscall
    jmp .cnt_6_o
.eif_8_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_9
    mov rdx, len_lit_9
    syscall
    jmp .cnt_6_o
.cnt_6_o:
    call PrintPrefix
    movzx rdi, byte [rel bool_10]
    call PrintBool
    mov eax, 60
    xor edi, edi
    syscall