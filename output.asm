section .data
    

section .rodata
    lit_0 db "Hello World", 10
	len_lit_0 equ $ - lit_0
	num_1 dq 42
	num_2 dq 4.2
	bool_3 db 0
	lit_5 db "ISTTRUE", 10
	len_lit_5 equ $ - lit_5
	lit_7 db "NEITHER", 10
	len_lit_7 equ $ - lit_7
	bool_8 db 1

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
	movzx eax, byte [rel bool_3]
	cmp eax, 0
	jg .eif_4_o
	jmp .else_6_o
	jmp 

.eif_4_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_5
    mov rdx, len_lit_5
    syscall
    jmp 
.else_6_o:
    mov rax, 1
    mov rdi, 1
    mov rsi, lit_7
    mov rdx, len_lit_7
    syscall
    jmp 